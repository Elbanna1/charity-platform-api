using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Community;
using System.Linq;

namespace API.Mappings
{
    public class CommunityMappingProfile : Profile
    {
        public CommunityMappingProfile()
        {
            CreateMap<CommunityPost, PostResponseDto>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : "Unknown"))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User != null ? src.User.ProfilePictureUrl : null))
                .ForMember(dest => dest.CampaignTitle, opt => opt.MapFrom(src => src.Campaign != null ? src.Campaign.Title : null))
                .ForMember(dest => dest.LikeCount, opt => opt.MapFrom(src => src.Reactions != null ? src.Reactions.Count(r => r.ReactionType == "Like") : 0))
                .ForMember(dest => dest.CommentCount, opt => opt.MapFrom(src => src.Comments != null ? src.Comments.Count : 0));

            CreateMap<CreatePostDto, CommunityPost>();

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : "Unknown"))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User != null ? src.User.ProfilePictureUrl : null));

            CreateMap<CreateCommentDto, Comment>();
        }
    }
}
