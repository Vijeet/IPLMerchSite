namespace IplMerchStore.Application.Dtos;

public record CartDto(
    Guid UserId,
    IEnumerable<CartItemDto> Items,
    decimal Total
);
