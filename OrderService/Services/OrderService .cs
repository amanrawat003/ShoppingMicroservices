using AutoMapper;
using OrderService.Clients;
using OrderService.DTOs;
using OrderService.Interfaces;
using OrderService.Models;
using OrderService.Services.Messaging;
using Shared.Common.Exceptions;
using Shared.Contracts.Events;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;
    private readonly IProductServiceClient _productClient;
    private readonly AzureServiceBusService _azureServiceBusService;
    public OrderService(IOrderRepository repository,
                        IMapper mapper, IProductServiceClient productClient, AzureServiceBusService azureServiceBusService)
    {
        _repository = repository;
        _mapper = mapper;
        _productClient = productClient;
        _azureServiceBusService = azureServiceBusService;
    }

    public async Task<List<OrderResponse>> GetAllAsync()
    {
        var orders = await _repository.GetAllAsync();

        return _mapper.Map<List<OrderResponse>>(orders);
    }

    public async Task<OrderResponse?> GetByIdAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id);

        if (order == null)
            throw new NotFoundException($"Order {id} not found.");

        return _mapper.Map<OrderResponse>(order);
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId
        };

        decimal total = 0;

        foreach (var item in request.Items)
        {

            var product = await _productClient.GetProductAsync(item.ProductId);


            if (product == null)
            {
                throw new NotFoundException($"Product {item.ProductId} not found.");
            }
            decimal unitPrice = product.Price;

            string productName = product.Name;
            // Temporary values
            //decimal unitPrice = 100;
            //string productName = $"Product {item.ProductId}";



            decimal lineTotal = unitPrice * item.Quantity;

            total += lineTotal;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = productName,
                UnitPrice = unitPrice,
                Quantity = item.Quantity,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = total;

        var created = await _repository.CreateAsync(order);
        // Publish Event to Azure Service Bus
        foreach (var item in created.OrderItems)
        {
            var orderCreatedEvent = new OrderCreatedEvent
            {
                OrderId = created.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            await _azureServiceBusService.PublishOrderCreatedEventAsync(orderCreatedEvent);
        }

        return _mapper.Map<OrderResponse>(created);
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id);

        if (order == null)
            throw new NotFoundException($"Order {id} not found.");

        await _repository.DeleteAsync(order);
    }
}