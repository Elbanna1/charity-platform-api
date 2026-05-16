using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Service.Abstraction;
using Shared.DTOs.User;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(UserManager<ApplicationUser> userManager, IFileService fileService, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _fileService = fileService;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserProfileDto?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            var roles = await _userManager.GetRolesAsync(user);
            var profileDto = _mapper.Map<UserProfileDto>(user);
            profileDto.Role = roles.FirstOrDefault() ?? string.Empty;

            var request = _httpContextAccessor.HttpContext?.Request;
            if (request != null && !string.IsNullOrEmpty(profileDto.ProfilePictureUrl) && !profileDto.ProfilePictureUrl.StartsWith("http"))
            {
                var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
                profileDto.ProfilePictureUrl = $"{baseUrl}/{profileDto.ProfilePictureUrl.TrimStart('/')}";
            }

            return profileDto;
        }

        public async Task<ProfileResponseDto> UpdateProfileAsync(string userId, UpdateProfileDto request)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            if (request.ProfileImage != null)
            {
                if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
                {
                    _fileService.DeleteFile(user.ProfilePictureUrl, "users");
                }
                user.ProfilePictureUrl = await _fileService.UploadFileAsync(request.ProfileImage, "users");
            }

            // Only overwrite the field if the client actually sent it — otherwise
            // an image-only update would clobber the user's name/phone.
            if (!string.IsNullOrWhiteSpace(request.FullName))
                user.FullName = request.FullName;
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                user.PhoneNumber = request.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"فشل تحديث البيانات: {errors}");
            }

            return new ProfileResponseDto { IsSuccess = true, Message = "تم تحديث الملف الشخصي بنجاح." };
        }

        public async Task<ProfileResponseDto> ChangePasswordAsync(string userId, ChangePasswordDto request)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"فشل تغيير كلمة المرور: {errors}");
            }

            return new ProfileResponseDto { IsSuccess = true, Message = "تم تغيير كلمة المرور بنجاح." };
        }
    }
}