using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Volunteering;
using System.Linq;

namespace API.Mappings
{
    public class VolunteeringMappingProfile : Profile
    {
        public VolunteeringMappingProfile()
        {
            CreateMap<VolunteeringOpportunity, OpportunityResponseDto>()
                .ForMember(dest => dest.GalleryImageUrls, opt => opt.MapFrom(src => src.GalleryImages.Select(gi => gi.ImageUrl).ToList()));

            CreateMap<CreateOpportunityDto, VolunteeringOpportunity>()
                .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.GalleryImages, opt => opt.Ignore());

            CreateMap<UpdateOpportunityDto, VolunteeringOpportunity>()
                .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.GalleryImages, opt => opt.Ignore());

            CreateMap<Certificate, CertificateDto>()
                .ForMember(dest => dest.OpportunityTitle, opt => opt.MapFrom(src => src.Opportunity != null ? src.Opportunity.Title : string.Empty));
        }
    }
}