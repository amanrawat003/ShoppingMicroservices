using CustomerService.DTOs;

namespace CustomerService.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync();

    Task<CustomerDto> GetByIdAsync(int id);

    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);

    Task UpdateAsync(int id, UpdateCustomerDto dto);

    Task DeleteAsync(int id);
}