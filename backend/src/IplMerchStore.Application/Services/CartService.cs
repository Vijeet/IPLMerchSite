using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using IplMerchStore.Domain.Entities;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IplMerchStore.Application.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;

    public CartService(AppDbContext db) => _db = db;

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        return ToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(Guid userId, CartItemRequest request)
    {
        if (request.Quantity <= 0) throw new ArgumentException("Quantity must be greater than 0");

        var product = await _db.Products.FindAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product not found");

        if (!product.IsActive)
            throw new InvalidOperationException("Product not available");

        if (product.InventoryCount < request.Quantity)
            throw new InvalidOperationException("Insufficient inventory");

        var cart = await GetOrCreateCartAsync(userId);
        var existingItem = cart.Items.SingleOrDefault(x => x.ProductId == request.ProductId);
        if (existingItem != null)
        {
            var newQty = existingItem.Quantity + request.Quantity;
            if (newQty > product.InventoryCount)
                throw new InvalidOperationException("Insufficient inventory");
            existingItem.Quantity = newQty;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ToDto(cart);
    }

    public async Task<CartDto> UpdateItemAsync(Guid userId, Guid productId, CartItemRequest request)
    {
        if (request.Quantity < 0) throw new ArgumentException("Quantity must be non-negative");

        var cart = await GetOrCreateCartAsync(userId);
        var item = cart.Items.SingleOrDefault(x => x.ProductId == productId) ?? throw new KeyNotFoundException("Item not found");
        if (request.Quantity == 0)
        {
            cart.Items.Remove(item);
        }
        else
        {
            var product = await _db.Products.FindAsync(productId) ?? throw new KeyNotFoundException("Product not found");
            if (request.Quantity > product.InventoryCount)
                throw new InvalidOperationException("Insufficient inventory");
            item.Quantity = request.Quantity;
            item.UpdatedAtUtc = DateTime.UtcNow;
        }
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ToDto(cart);
    }

    public async Task RemoveItemAsync(Guid userId, Guid productId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        var item = cart.Items.SingleOrDefault(x => x.ProductId == productId) ?? throw new KeyNotFoundException("Item not found");
        cart.Items.Remove(item);
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task ClearCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        cart.Items.Clear();
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync(Guid userId)
    {
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart != null) return cart;

        cart = new Cart
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();
        return cart;
    }

    private static CartDto ToDto(Cart cart)
    {
        var items = cart.Items.Select(item => new CartItemDto(
            item.ProductId,
            item.Product?.Name ?? string.Empty,
            item.UnitPrice,
            item.Quantity,
            item.UnitPrice * item.Quantity
        )).ToList();

        return new CartDto(cart.UserId, items, items.Sum(i => i.TotalAmount));
    }
}
