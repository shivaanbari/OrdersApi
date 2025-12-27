using Orders.Application.DTOs;
using Orders.Domain.Enums;

namespace Orders.Interfaces
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(CreateOrderDto dto);
        Task<List<OrderSummaryDto>> GetOrdersByCustomerAsync(int customerId);
        Task ChangeOrderStatusAsync(int orderId, OrderStatus status);
    }
}
