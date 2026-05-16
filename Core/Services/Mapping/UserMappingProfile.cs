using AutoMapper;
using Domain.Entities;
using Shared.DTOs.User;
using System.Linq;

namespace API.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<ApplicationUser, UserProfileDto>()
                .ForMember(dest => dest.Role, opt => opt.Ignore()); // الـ Role بنجيبها يدوي من UserManager
        }
    }
}