using ProductService.DTOs;

namespace ProductService.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();

    Task<ProductDto> GetByIdAsync(int id);

    Task<ProductDto> CreateAsync(CreateProductDto dto);

    Task UpdateAsync(int id, UpdateProductDto dto);

    Task DeleteAsync(int id);

    Task ReduceStockAsync(int productId, int quantity);
}