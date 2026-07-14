using CustomerService.Models;

namespace CustomerService.Interfaces;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();

    Task<Customer?> GetByIdAsync(int id);

    Task<Customer> AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);

    Task DeleteAsync(Customer customer);

    Task<bool> ExistsAsync(int id);

    Task<bool> EmailExistsAsync(string email);
}