using AutoMapper;
using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<OrderItem, OrderItemResponse>();
        CreateMap<Order, OrderResponse>()
    .ForMember(dest => dest.Items,
        opt => opt.MapFrom(src => src.OrderItems));
    }
}