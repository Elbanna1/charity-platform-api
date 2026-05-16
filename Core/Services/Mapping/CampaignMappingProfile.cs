using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Campaign;

namespace API.Mappings
{
    public class CampaignMappingProfile : Profile
    {
        public CampaignMappingProfile()
        {
            CreateMap<CreateCampaignDto, Campaign>()
                .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore());

            CreateMap<UpdateCampaignDto, Campaign>()
                .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore());

            CreateMap<Campaign, CampaignResponseDto>()
                .ForMember(dest => dest.Gallery, opt => opt.MapFrom(src => src.GalleryImages));

            CreateMap<CampaignImage, CampaignImageDto>();

            CreateMap<CampaignUpdate, CampaignUpdateDto>();
            CreateMap<CreateCampaignUpdateDto, CampaignUpdate>();

            CreateMap<CampaignComment, CampaignCommentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User.ProfilePictureUrl));

            CreateMap<CampaignInteraction, CampaignInteractionDto>();
        }
    }
}