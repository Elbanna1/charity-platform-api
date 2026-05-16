using AutoMapper;
using Domain.Entities;
using Shared.DTOs.CMS;
using Shared.DTOs.Admin;

namespace Services.Mapping
{
    public class CMSMappingProfile : Profile
    {
        public CMSMappingProfile()
        {
            CreateMap<CMSPage, CMSPageDto>().ReverseMap();
            CreateMap<Slider, SliderDto>().ReverseMap();
            CreateMap<Banner, BannerDto>().ReverseMap();
            CreateMap<Advertisement, AdDto>().ReverseMap();
            CreateMap<SystemSetting, SystemSettingDto>().ReverseMap();
            CreateMap<ThemeSetting, ThemeSettingDto>().ReverseMap();
            CreateMap<AuditLog, AuditLogDto>().ReverseMap();
            
            // Map donations for admin
            CreateMap<Donation, AdminDonationDto>()
                .ForMember(dest => dest.DonorName, opt => opt.MapFrom(src => src.Donor.FullName))
                .ForMember(dest => dest.CampaignTitle, opt => opt.MapFrom(src => src.Campaign.Title))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.DonationDate));
        }
    }
}
