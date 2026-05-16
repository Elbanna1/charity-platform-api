using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Gamification;
using System.Linq;

namespace API.Mappings
{
    public class GamificationMappingProfile : Profile
    {
        public GamificationMappingProfile()
        {
            // UserStatsDto is now built manually in GamificationService for richer data
            // We keep a basic map for simple projections if needed elsewhere
            CreateMap<ApplicationUser, UserStatsDto>()
                .ForMember(dest => dest.TotalXP, opt => opt.MapFrom(src => src.TotalXP))
                .ForMember(dest => dest.CurrentXP, opt => opt.MapFrom(src => src.CurrentXP))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level))
                .ForMember(dest => dest.DonationStreak, opt => opt.MapFrom(src => src.DonationStreakCount))
                .ForMember(dest => dest.VolunteeringStreak, opt => opt.MapFrom(src => src.VolunteeringStreakCount))
                .ForMember(dest => dest.BadgeCount, opt => opt.MapFrom(src =>
                    src.UserBadges != null ? src.UserBadges.Count : 0))
                .ForMember(dest => dest.BadgeIcons, opt => opt.MapFrom(src =>
                    src.UserBadges != null
                        ? src.UserBadges.Where(ub => ub.Badge != null && !string.IsNullOrEmpty(ub.Badge.IconUrl))
                                        .Select(ub => ub.Badge.IconUrl!).ToList()
                        : new System.Collections.Generic.List<string>()))
                .ForMember(dest => dest.BadgeNames, opt => opt.MapFrom(src =>
                    src.UserBadges != null
                        ? src.UserBadges.Where(ub => ub.Badge != null)
                                        .Select(ub => ub.Badge.Name).ToList()
                        : new System.Collections.Generic.List<string>()))
                .ForMember(dest => dest.GlobalRank, opt => opt.Ignore())
                .ForMember(dest => dest.TotalDonated, opt => opt.Ignore())
                .ForMember(dest => dest.TotalVolunteeringHours, opt => opt.Ignore());

            CreateMap<Badge, BadgeResponseDto>();
        }
    }
}