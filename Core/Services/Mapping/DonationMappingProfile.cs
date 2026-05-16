using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Donation;
using System;

namespace API.Mappings
{
    public class DonationMappingProfile : Profile
    {
        public DonationMappingProfile()
        {
            CreateMap<CreateDonationDto, Donation>()
                .ForMember(dest => dest.DonationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Pending"));

            CreateMap<Donation, DonationResponseDto>()
                .ForMember(dest => dest.CampaignTitle, opt => opt.MapFrom(src => src.Campaign != null ? src.Campaign.Title : ""))
                .ForMember(dest => dest.DonorName, opt => opt.MapFrom(src => src.IsAnonymous ? "Anonymous" : (!string.IsNullOrEmpty(src.DonorName) ? src.DonorName : (src.Donor != null ? src.Donor.FullName : "Guest"))));
        }
    }
}