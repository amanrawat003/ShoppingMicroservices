using OrderService.DTOs;

namespace OrderService.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderResponse>> GetAllAsync();

        Task<OrderResponse?> GetByIdAsync(int id);

        Task<OrderResponse> CreateAsync(CreateOrderRequest request);

        Task DeleteAsync(int id);

    }
}
