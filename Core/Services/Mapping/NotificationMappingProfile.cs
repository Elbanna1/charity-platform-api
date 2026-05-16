using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Notification;

namespace API.Mappings
{
    public class NotificationMappingProfile : Profile
    {
        public NotificationMappingProfile()
        {
            CreateMap<Notification, NotificationDto>();
        }
    }
}