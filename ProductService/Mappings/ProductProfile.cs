using AutoMapper;
using ProductService.DTOs;
using ProductService.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProductService.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>();

        CreateMap<CreateProductDto, Product>();

        CreateMap<UpdateProductDto, Product>();
    }
}