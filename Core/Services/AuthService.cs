using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Service.Abstraction;
using Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IBackgroundJobService _backgroundJobService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, IEmailService emailService, IBackgroundJobService backgroundJobService, IMapper mapper, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailService = emailService;
            _backgroundJobService = backgroundJobService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var email = request.Email.Trim();
            var userExists = await _userManager.FindByEmailAsync(email);

            if (userExists != null)
                throw new BadRequestException("البريد الإلكتروني مسجل بالفعل.");

            var user = _mapper.Map<ApplicationUser>(request);
            user.OtpCode = GenerateRandomOtp();
            user.OtpExpiryTime = DateTime.UtcNow.AddMinutes(15);

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                _logger.LogWarning("Registration failed for user {Email}. Errors: {Errors}", request.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                throw new BadRequestException($"فشل التسجيل: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            var roleName = request.Role.ToString();
            _logger.LogInformation("User {Email} registered successfully with role {Role}", request.Email, roleName);

            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));

            await _userManager.AddToRoleAsync(user, roleName);

            _backgroundJobService.Enqueue<Services.Jobs.EmailJobs>(x => x.SendOtpEmailAsync(user.Email!, user.OtpCode!));

            return new AuthResponseDto { IsSuccess = true, Message = "تم التسجيل بنجاح. يرجى التحقق من بريدك الإلكتروني." };
        }

        public async Task<AuthResponseDto> VerifyOtpAsync(VerifyOtpRequestDto request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            if (user.OtpCode != request.OtpCode || user.OtpExpiryTime < DateTime.UtcNow)
                throw new BadRequestException("رمز التحقق غير صحيح أو منتهي الصلاحية.");

            user.EmailConfirmed = true;
            user.Status = "Active";
            user.OtpCode = null;
            user.OtpExpiryTime = null;

            await _userManager.UpdateAsync(user);

            return new AuthResponseDto { IsSuccess = true, Message = "تم التحقق من البريد الإلكتروني بنجاح." };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                _logger.LogWarning("Failed login attempt for user {Email}", request.Email);
                throw new UnauthorizedException("البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            }

            _logger.LogInformation("User {Email} logged in successfully", request.Email);

            if (!user.EmailConfirmed)
                throw new UnauthorizedException("يرجى التحقق من بريدك الإلكتروني أولاً.");

            if (user.Status == "Blocked")
                throw new UnauthorizedException("تم حظر حسابك. يرجى التواصل مع الإدارة.");

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (!userRoles.Contains(user.Role.ToString()))
            {
                authClaims.Add(new Claim(ClaimTypes.Role, user.Role.ToString()));
            }

            var token = CreateJwtToken(authClaims);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            return new LoginResponseDto
            {
                IsSuccess = true,
                Message = "تم تسجيل الدخول بنجاح.",
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                TokenExpiration = token.ValidTo,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = user.RefreshTokenExpiryTime.Value
            };
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.Token);

            if (principal == null)
                throw new BadRequestException("Access Token غير صالح.");

            var email = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await _userManager.FindByEmailAsync(email!);

            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new UnauthorizedException("Refresh Token غير صالح أو منتهي الصلاحية.");

            if (user.Status == "Blocked")
                throw new UnauthorizedException("تم حظر حسابك. يرجى التواصل مع الإدارة.");

            var newJwtToken = CreateJwtToken(principal.Claims.ToList());
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _userManager.UpdateAsync(user);

            return new LoginResponseDto
            {
                IsSuccess = true,
                Message = "تم تجديد التوكن بنجاح.",
                Token = new JwtSecurityTokenHandler().WriteToken(newJwtToken),
                TokenExpiration = newJwtToken.ValidTo,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiration = user.RefreshTokenExpiryTime.Value
            };
        }

        public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.EmailConfirmed)
                throw new NotFoundException("المستخدم غير موجود أو البريد غير مفعل.");

            user.OtpCode = GenerateRandomOtp();
            user.OtpExpiryTime = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);

            _backgroundJobService.Enqueue<Services.Jobs.EmailJobs>(x => x.SendResetPasswordEmailAsync(user.Email!, user.FullName, user.OtpCode!));

            return new AuthResponseDto { IsSuccess = true, Message = "تم إرسال رمز استعادة كلمة المرور إلى بريدك الإلكتروني." };
        }

        public async Task<AuthResponseDto> VerifyPasswordOtpAsync(VerifyOtpRequestDto request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            if (user.OtpCode != request.OtpCode || user.OtpExpiryTime < DateTime.UtcNow)
                throw new BadRequestException("رمز التحقق غير صحيح أو منتهي الصلاحية.");

            return new AuthResponseDto { IsSuccess = true, Message = "تم التحقق من الرمز بنجاح. يمكنك الآن تعيين كلمة المرور الجديدة." };
        }

        public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            if (user.OtpCode != request.OtpCode || user.OtpExpiryTime < DateTime.UtcNow)
                throw new BadRequestException("رمز التحقق غير صحيح أو منتهي الصلاحية. يرجى طلب رمز جديد.");

            var removePassResult = await _userManager.RemovePasswordAsync(user);
            if (!removePassResult.Succeeded)
            {
                var errors = string.Join(", ", removePassResult.Errors.Select(e => e.Description));
                throw new BadRequestException($"فشل إزالة كلمة المرور القديمة: {errors}");
            }

            var addPassResult = await _userManager.AddPasswordAsync(user, request.NewPassword);
            if (!addPassResult.Succeeded)
            {
                var errors = string.Join(", ", addPassResult.Errors.Select(e => e.Description));
                throw new BadRequestException($"فشل تغيير كلمة المرور: {errors}");
            }

            user.OtpCode = null;
            user.OtpExpiryTime = null;
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto { IsSuccess = true, Message = "تم تغيير كلمة المرور بنجاح." };
        }

        public async Task<LoginResponseDto> LoginWithGoogleAsync(GoogleLoginRequestDto request)
        {
            var payload = await ValidateGoogleToken(request.IdToken);
            if (payload == null)
                throw new UnauthorizedException("Invalid Google Token");

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject || u.Email == payload.Email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = payload.Email,
                    Email = payload.Email,
                    FullName = payload.Name,
                    GoogleId = payload.Subject,
                    GoogleEmail = payload.Email,
                    GooglePicture = payload.Picture,
                    AuthProvider = "Google",
                    EmailConfirmed = true,
                    Status = "Active",
                    Role = UserRole.User
                };

                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                    throw new BadRequestException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");

                var roleName = user.Role.ToString();
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
                await _userManager.AddToRoleAsync(user, roleName);
            }
            else
            {
                if (user.Status == "Blocked")
                    throw new UnauthorizedException("تم حظر حسابك. يرجى التواصل مع الإدارة.");

                if (string.IsNullOrEmpty(user.GoogleId))
                {
                    user.GoogleId = payload.Subject;
                    user.GooglePicture = payload.Picture;
                    user.AuthProvider = "Google";
                    await _userManager.UpdateAsync(user);
                }
            }

            return await GenerateAuthResponse(user);
        }

        private async Task<Google.Apis.Auth.GoogleJsonWebSignature.Payload?> ValidateGoogleToken(string idToken)
        {
            try
            {
                var settings = new Google.Apis.Auth.GoogleJsonWebSignature.ValidationSettings();
                var clientId = _configuration["Google:ClientId"];

                if (!string.IsNullOrEmpty(clientId))
                {
                    settings.Audience = new List<string> { clientId };
                }

                return await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch (Exception ex)
            {
                // ✨ التعديل هنا: هنطبع سبب الرفض الحقيقي في الشاشة السوداء (Console)
                _logger.LogError(ex, "Google Token Validation Failed. Reason: {Message}", ex.Message);
                return null;
            }
        }

        private async Task<LoginResponseDto> GenerateAuthResponse(ApplicationUser user)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (!userRoles.Contains(user.Role.ToString()))
            {
                authClaims.Add(new Claim(ClaimTypes.Role, user.Role.ToString()));
            }

            var token = CreateJwtToken(authClaims);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            return new LoginResponseDto
            {
                IsSuccess = true,
                Message = "Authentication successful.",
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                TokenExpiration = token.ValidTo,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = user.RefreshTokenExpiryTime.Value
            };
        }

        private JwtSecurityToken CreateJwtToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));

            return new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string GenerateRandomOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }
    }
}