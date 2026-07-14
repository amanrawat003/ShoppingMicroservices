using AutoMapper;
using CustomerService.DTOs;
using CustomerService.Interfaces;
using CustomerService.Models;
using Shared.Common.Exceptions;

namespace CustomerService.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;
    public CustomerService(ICustomerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();

       // return customers.Select(MapToDto).ToList();
        return _mapper.Map<List<CustomerDto>>(customers);
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            throw new NotFoundException($"Customer with Id {id} not found.");

        //return MapToDto(customer);
        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        if (await _repository.EmailExistsAsync(dto.Email))
        {
            //throw new Exception("Customer with this email already exists.");
            throw new ConflictException("Customer with this email already exists.");
        }
        var customer = _mapper.Map<Customer>(dto);
        //var customer = new Customer
        //{
        //    FirstName = dto.FirstName,
        //    LastName = dto.LastName,
        //    Email = dto.Email,
        //    PhoneNumber = dto.PhoneNumber
        //};

        var createdCustomer = await _repository.AddAsync(customer);
        return _mapper.Map<CustomerDto>(customer);
       // return MapToDto(createdCustomer);
    }

    public async Task UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
        {
            throw new NotFoundException($"Customer with Id {id} not found.");
        }

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.PhoneNumber = dto.PhoneNumber;

        await _repository.UpdateAsync(customer);

       // return true;
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
        {
            throw new NotFoundException($"Customer with Id {id} not found.");
        }

        await _repository.DeleteAsync(customer);

       // return true;
    }

    //private static CustomerDto MapToDto(Customer customer)
    //{
    //    return new CustomerDto
    //    {
    //        Id = customer.Id,
    //        FirstName = customer.FirstName,
    //        LastName = customer.LastName,
    //        Email = customer.Email,
    //        PhoneNumber = customer.PhoneNumber
    //    };
    //}
}