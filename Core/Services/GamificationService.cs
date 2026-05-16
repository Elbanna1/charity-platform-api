using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Service.Abstraction;
using Shared.DTOs.Gamification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class GamificationService : IGamificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<GamificationService> _logger;

        public GamificationService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService, ILogger<GamificationService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task AwardXPAsync(string userId, int xp, string reason)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(userId);
            if (user == null) throw new NotFoundException("المستخدم غير موجود.");

            user.CurrentXP += xp;
            user.TotalXP += xp;

            // Level = floor(sqrt(TotalXP / 100)) + 1
            int newLevel = (int)Math.Floor(Math.Sqrt(user.TotalXP / 100.0)) + 1;

            if (newLevel > user.Level)
            {
                user.Level = newLevel;
                await _unitOfWork.Repository<Notification, int>().AddAsync(new Notification
                {
                    UserId = userId,
                    Title = "مبروك! رقيت مستواك",
                    Message = $"لقد وصلت إلى المستوى {newLevel}! استمر في العطاء.",
                    CreatedAt = DateTime.UtcNow
                });
                _logger.LogInformation("User {UserId} leveled up to {Level}", userId, newLevel);
            }

            _unitOfWork.Repository<ApplicationUser, string>().Update(user);
            await _unitOfWork.CompleteAsync();

            // Invalidate leaderboard cache
            await InvalidateLeaderboardCacheAsync();

            await CheckAndAwardAchievementsAsync(userId);
        }

        public async Task UpdateDonationStreakAsync(string userId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(userId);
            if (user == null) return;

            var today = DateTime.UtcNow.Date;
            if (user.LastDonationDate.HasValue)
            {
                var lastDate = user.LastDonationDate.Value.Date;
                if (lastDate == today.AddDays(-1))
                    user.DonationStreakCount++;
                else if (lastDate < today.AddDays(-1))
                    user.DonationStreakCount = 1;
                // Same day: no change
            }
            else
            {
                user.DonationStreakCount = 1;
            }

            user.LastDonationDate = today;
            _unitOfWork.Repository<ApplicationUser, string>().Update(user);
            await _unitOfWork.CompleteAsync();

            if (user.DonationStreakCount > 0 && user.DonationStreakCount % 7 == 0)
                await AwardXPAsync(userId, 500, "Donation Streak Milestone");
        }

        public async Task UpdateVolunteeringStreakAsync(string userId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(userId);
            if (user == null) return;

            var today = DateTime.UtcNow.Date;
            if (user.LastVolunteeringDate.HasValue)
            {
                var lastDate = user.LastVolunteeringDate.Value.Date;
                if (lastDate == today.AddDays(-1))
                    user.VolunteeringStreakCount++;
                else if (lastDate < today.AddDays(-1))
                    user.VolunteeringStreakCount = 1;
            }
            else
            {
                user.VolunteeringStreakCount = 1;
            }

            user.LastVolunteeringDate = today;
            _unitOfWork.Repository<ApplicationUser, string>().Update(user);
            await _unitOfWork.CompleteAsync();

            if (user.VolunteeringStreakCount > 0 && user.VolunteeringStreakCount % 5 == 0)
                await AwardXPAsync(userId, 300, "Volunteering Streak Milestone");
        }

        public async Task<UserStatsDto> GetUserStatsAsync(string userId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>()
                .GetTable()
                .Include(u => u.UserBadges)
                    .ThenInclude(ub => ub.Badge)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new NotFoundException("تعذر العثور على إحصائيات هذا المستخدم.");

            // Total donations
            var totalDonated = await _unitOfWork.Repository<Donation, int>()
                .GetTable()
                .Where(d => d.DonorId == userId && d.Status == "Success")
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            // Volunteering hours from accepted applications
            var acceptedApplications = await _unitOfWork.Repository<VolunteeringApplication, int>()
                .GetTable()
                .Include(a => a.Opportunity)
                .Where(a => a.VolunteerId == userId && a.Status == "Accepted")
                .ToListAsync();

            int totalHours = (int)acceptedApplications
                .Where(a => a.Opportunity != null)
                .Sum(a => (a.Opportunity.EndDate - a.Opportunity.StartDate).TotalHours);

            // Global rank (by TotalXP)
            int rank = await _unitOfWork.Repository<ApplicationUser, string>()
                .GetTable()
                .CountAsync(u => u.TotalXP > user.TotalXP) + 1;

            var badges = user.UserBadges
                .Where(ub => ub.Badge != null)
                .Select(ub => ub.Badge)
                .ToList();

            return new UserStatsDto
            {
                TotalXP = user.TotalXP,
                CurrentXP = user.CurrentXP,
                Level = user.Level,
                GlobalRank = rank,
                DonationStreak = user.DonationStreakCount,
                VolunteeringStreak = user.VolunteeringStreakCount,
                TotalDonated = totalDonated,
                TotalVolunteeringHours = Math.Max(0, totalHours),
                BadgeCount = badges.Count,
                BadgeIcons = badges.Where(b => !string.IsNullOrEmpty(b.IconUrl)).Select(b => b.IconUrl!).ToList(),
                BadgeNames = badges.Select(b => b.Name).ToList()
            };
        }

        public async Task<IEnumerable<LeaderboardDto>> GetLeaderboardAsync(int top = 10)
        {
            top = Math.Clamp(top, 1, 100);
            string cacheKey = $"Leaderboard_Top_{top}";

            try
            {
                var cached = await _cacheService.GetAsync<List<LeaderboardDto>>(cacheKey);
                if (cached != null && cached.Count > 0)
                    return cached;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache unavailable for leaderboard, querying DB directly.");
            }

            var topUsers = await _unitOfWork.Repository<ApplicationUser, string>()
                .GetTable()
                .Where(u => u.TotalXP > 0)
                .OrderByDescending(u => u.TotalXP)
                .Take(top)
                .ToListAsync();

            var leaderboard = topUsers
                .Select((u, index) => new LeaderboardDto
                {
                    FullName = string.IsNullOrWhiteSpace(u.FullName) ? "فاعل خير مجهول" : u.FullName,
                    ProfilePictureUrl = u.ProfilePictureUrl,
                    Points = u.TotalXP,
                    Level = u.Level,
                    Rank = index + 1
                })
                .ToList();

            try
            {
                await _cacheService.SetAsync(cacheKey, leaderboard, TimeSpan.FromMinutes(15));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to cache leaderboard.");
            }

            return leaderboard;
        }

        public async Task CheckAndAwardAchievementsAsync(string userId)
        {
            try
            {
                var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(userId);
                if (user == null) return;

                var allBadges = await _unitOfWork.Repository<Badge, int>().GetAllAsync();
                var userBadgeIds = await _unitOfWork.Repository<UserBadge, int>().GetTable()
                    .Where(ub => ub.UserId == userId)
                    .Select(ub => ub.BadgeId)
                    .ToListAsync();

                foreach (var badge in allBadges)
                {
                    if (!userBadgeIds.Contains(badge.Id) && user.TotalXP >= badge.RequiredXP)
                    {
                        await _unitOfWork.Repository<UserBadge, int>().AddAsync(new UserBadge
                        {
                            UserId = userId,
                            BadgeId = badge.Id,
                            UnlockedAt = DateTime.UtcNow
                        });

                        await _unitOfWork.Repository<Notification, int>().AddAsync(new Notification
                        {
                            UserId = userId,
                            Title = "وسام جديد!",
                            Message = $"لقد حصلت على وسام: {badge.Name}",
                            CreatedAt = DateTime.UtcNow
                        });

                        _logger.LogInformation("Badge '{Badge}' awarded to user {UserId}", badge.Name, userId);
                    }
                }
                await _unitOfWork.CompleteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking achievements for user {UserId}", userId);
            }
        }

        public async Task ProcessDailyChallengesAsync()
        {
            _logger.LogInformation("Processing daily challenges reset at {Time}", DateTime.UtcNow);
            // Logic to reset daily challenge progress would go here
        }

        public async Task<IEnumerable<BadgeWithStatusDto>> GetMyBadgesAsync(string userId)
        {
            // Threshold here is total successful donations in EGP — matches what
            // the user explicitly asked for in the badge unlocking spec.
            var totalDonated = await _unitOfWork.Repository<Donation, int>()
                .GetTable()
                .Where(d => d.DonorId == userId && d.Status == "Success")
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            var allBadges = (await _unitOfWork.Repository<Badge, int>().GetAllAsync())
                .OrderBy(b => b.RequiredXP)
                .ToList();

            var existingUserBadgeIds = await _unitOfWork.Repository<UserBadge, int>().GetTable()
                .Where(ub => ub.UserId == userId)
                .Select(ub => ub.BadgeId)
                .ToListAsync();

            // Persist any newly-eligible badges so the leaderboard / stats stay accurate.
            var newlyUnlocked = allBadges
                .Where(b => totalDonated >= b.RequiredXP && !existingUserBadgeIds.Contains(b.Id))
                .ToList();
            if (newlyUnlocked.Count > 0)
            {
                foreach (var b in newlyUnlocked)
                {
                    await _unitOfWork.Repository<UserBadge, int>().AddAsync(new UserBadge
                    {
                        UserId = userId,
                        BadgeId = b.Id,
                        UnlockedAt = DateTime.UtcNow
                    });
                }
                await _unitOfWork.CompleteAsync();
            }

            return allBadges.Select(b => new BadgeWithStatusDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                IconUrl = b.IconUrl,
                RequiredAmount = b.RequiredXP,
                IsUnlocked = totalDonated >= b.RequiredXP
            });
        }

        private async Task InvalidateLeaderboardCacheAsync()
        {
            foreach (var top in new[] { 10, 20, 50, 100 })
            {
                try { await _cacheService.RemoveAsync($"Leaderboard_Top_{top}"); }
                catch { /* best-effort */ }
            }
        }
    }
}