using AutoMapper;
using NotificationService.DTOs;
using NotificationService.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NotificationService.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Notification, NotificationDto>();

        CreateMap<NotificationDto, Notification>();
    }
}