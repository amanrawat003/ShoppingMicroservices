using OrderService.DTOs;

namespace OrderService.Clients;

public interface IProductServiceClient
{
    Task<ProductDto?> GetProductAsync(int productId);
  
}