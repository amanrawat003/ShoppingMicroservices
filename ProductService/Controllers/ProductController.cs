using Microsoft.AspNetCore.Mvc;
using ProductService.DTOs;
using ProductService.Interfaces;
using Shared.Common.Responses;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProductDto>>>> GetAll()
    {
        var products = await _productService.GetAllAsync();

        return Ok(ApiResponse<List<ProductDto>>
            .SuccessResponse(products, "Products retrieved successfully."));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        return Ok(ApiResponse<ProductDto>
            .SuccessResponse(product, "Product retrieved successfully."));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create(CreateProductDto dto)
    {
        var product = await _productService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            ApiResponse<ProductDto>
                .SuccessResponse(product, "Product created successfully."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdateProductDto dto)
    {
        await _productService.UpdateAsync(id, dto);

        return Ok(ApiResponse<string>
            .SuccessResponse(string.Empty, "Product updated successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _productService.DeleteAsync(id);

        return Ok(ApiResponse<string>
            .SuccessResponse(string.Empty, "Product deleted successfully."));
    }
}