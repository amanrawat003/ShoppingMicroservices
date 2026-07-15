using AutoMapper;
using ProductService.DTOs;
using ProductService.Interfaces;
using ProductService.Models;
using Shared.Common.Exceptions;

namespace ProductService.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException($"Product with Id {id} not found.");

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        if (await _repository.ProductNameExistsAsync(dto.Name))
            throw new ConflictException("Product already exists.");

        if (dto.Price < 0)
            throw new ValidationException("Price cannot be negative.");

        if (dto.AvailableQuantity < 0)
            throw new ValidationException("Available quantity cannot be negative.");

        var product = _mapper.Map<Product>(dto);

        var created = await _repository.AddAsync(product);

        return _mapper.Map<ProductDto>(created);
    }

    public async Task UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException($"Product with Id {id} not found.");

        if (dto.Price < 0)
            throw new ValidationException("Price cannot be negative.");

        if (dto.AvailableQuantity < 0)
            throw new ValidationException("Available quantity cannot be negative.");

        _mapper.Map(dto, product);

        await _repository.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException($"Product with Id {id} not found.");

        await _repository.DeleteAsync(product);
    }

    public async Task ReduceStockAsync(int productId, int quantity)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException($"Product {productId} not found.");

        if (product.AvailableQuantity < quantity)
            throw new ValidationException(
                $"Insufficient stock for Product {productId}.");

        product.AvailableQuantity -= quantity;

        await _repository.UpdateAsync(product);
    }
}