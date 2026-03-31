using IplMerchStore.Application.Dtos;

namespace IplMerchStore.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(CheckoutRequest request);
    Task<IEnumerable<OrderDto>> GetOrdersAsync(Guid userId);
    Task<OrderDto?> GetOrderAsync(Guid userId, Guid orderId);
}
