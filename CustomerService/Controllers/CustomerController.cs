using CustomerService.DTOs;
using CustomerService.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Responses;

namespace CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CustomerDto>>>> GetAll()
    {
        var customers = await _customerService.GetAllAsync();

        return Ok(ApiResponse<List<CustomerDto>>
            .SuccessResponse(customers, "Customers retrieved successfully."));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        //if (customer == null)
        //{
        //    return NotFound(ApiResponse<CustomerDto>
        //        .FailureResponse("Customer not found."));
        //}

        return Ok(ApiResponse<CustomerDto>
            .SuccessResponse(customer, "Customer retrieved successfully."));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create(CreateCustomerDto dto)
    {
        var customer = await _customerService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            ApiResponse<CustomerDto>.SuccessResponse(customer, "Customer created successfully."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdateCustomerDto dto)
    {
        //var updated = await _customerService.UpdateAsync(id, dto);

        //if (!updated)
        //{
        //    return NotFound(ApiResponse<string>.FailureResponse("Customer not found."));
        //}
        await _customerService.UpdateAsync(id, dto);

      

        return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Customer updated successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        //var deleted = await _customerService.DeleteAsync(id);

        //if (!deleted)
        //{
        //    return NotFound(ApiResponse<string>.FailureResponse("Customer not found."));
        //}
        await _customerService.DeleteAsync(id);        
        return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Customer deleted successfully."));
    }
}