using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Interfaces;
using OrderService.Models;
using Shared.Common.Responses;
namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OrderResponse>>>> GetAll()
    {
        var orders = await _service.GetAllAsync();

        return Ok(ApiResponse<List<OrderResponse>>
            .SuccessResponse(orders, "Orders retrieved successfully."));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Get(int id)
    {
        var order = await _service.GetByIdAsync(id);

        return Ok(ApiResponse<OrderResponse>
            .SuccessResponse(order, "Order retrieved successfully."));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Create(CreateOrderRequest request)
    {
        var order = await _service.CreateAsync(request);

        return Ok(ApiResponse<OrderResponse>
            .SuccessResponse(order, "Order created successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await _service.DeleteAsync(id);

        return Ok(ApiResponse<string>
            .SuccessResponse(string.Empty, "Order deleted successfully."));
    }
}