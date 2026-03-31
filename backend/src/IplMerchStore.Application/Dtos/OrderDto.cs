using IplMerchStore.Domain.Entities;

namespace IplMerchStore.Application.Dtos;

public record OrderDto(
    Guid OrderId,
    Guid UserId,
    DateTime CreatedAtUtc,
    OrderStatus Status,
    decimal Subtotal,
    decimal Total,
    IEnumerable<OrderItemDto> Items
);
