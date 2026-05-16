using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Beneficiary;

namespace Services.Mapping
{
    public class BeneficiaryMappingProfile : Profile
    {
        public BeneficiaryMappingProfile()
        {
            CreateMap<SupportRequest, SupportRequestResponseDto>()
                .ForMember(dest => dest.BeneficiaryName, opt => opt.MapFrom(src => src.Beneficiary != null ? src.Beneficiary.FullName : "N/A"));
            
            CreateMap<SupportRequestDocument, SupportRequestDocumentDto>();
            
            CreateMap<UpdateSupportRequestDto, SupportRequest>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}