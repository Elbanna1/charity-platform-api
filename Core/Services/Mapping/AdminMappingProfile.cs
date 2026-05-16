using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Admin;
using System;


namespace API.Mappings // أو النيم سبيس اللي إنت بتستخدمه للـ Profiles
{
    public class AdminMappingProfile : Profile
    {
        public AdminMappingProfile()
        {
            CreateMap<ApplicationUser, UserManageDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => (int)src.Role))
                .ForMember(dest => dest.IsLockedOut, opt => opt.MapFrom(src => src.LockoutEnd.HasValue && src.LockoutEnd.Value > DateTimeOffset.UtcNow))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName ?? string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty));

        }
    }
}