using AutoMapper;
using CustomerService.DTOs;
using CustomerService.Models;

namespace CustomerService.Mappings;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>();

        CreateMap<CreateCustomerDto, Customer>();

        CreateMap<UpdateCustomerDto, Customer>();
    }
}