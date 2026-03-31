namespace IplMerchStore.Application.Dtos;

public record CartItemRequest(Guid ProductId, int Quantity);
