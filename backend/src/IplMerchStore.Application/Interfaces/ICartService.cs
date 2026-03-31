using IplMerchStore.Application.Dtos;

namespace IplMerchStore.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartDto> AddItemAsync(Guid userId, CartItemRequest request);
    Task<CartDto> UpdateItemAsync(Guid userId, Guid productId, CartItemRequest request);
    Task RemoveItemAsync(Guid userId, Guid productId);
    Task ClearCartAsync(Guid userId);
}
