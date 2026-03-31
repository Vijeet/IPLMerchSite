using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using IplMerchStore.Domain.Entities;
using IplMerchStore.Domain.Enums;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IplMerchStore.Application.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderDto> CheckoutAsync(CheckoutRequest request)
    {
        var cart = await _db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId);

        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty");

        foreach (var item in cart.Items)
        {
            if (item.Product == null) throw new InvalidOperationException("Product removed from inventory");
            if (!item.Product.IsActive || item.Product.InventoryCount < item.Quantity)
                throw new InvalidOperationException($"Insufficient inventory for {item.Product.Name}");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Status = OrderStatus.Placed,
            Subtotal = cart.Items.Sum(i => i.UnitPrice * i.Quantity),
            Total = cart.Items.Sum(i => i.UnitPrice * i.Quantity)
        };

        foreach (var cartItem in cart.Items)
        {
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            order.Items.Add(orderItem);
            cartItem.Product!.InventoryCount -= cartItem.Quantity;
        }

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cart.Items);
        cart.Items.Clear();
        await _db.SaveChangesAsync();

        return ToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(Guid userId)
    {
        return await _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Select(o => ToDto(o))
            .ToListAsync();
    }

    public async Task<OrderDto?> GetOrderAsync(Guid userId, Guid orderId)
    {
        var order = await _db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.UserId == userId && o.Id == orderId);

        return order == null ? null : ToDto(order);
    }

    private static OrderDto ToDto(Order order)
    {
        var items = order.Items.Select(i => new OrderItemDto(
            i.ProductId,
            i.Product?.Name ?? string.Empty,
            i.UnitPrice,
            i.Quantity,
            i.UnitPrice * i.Quantity
        ));
        return new OrderDto(order.Id, order.UserId, order.CreatedAtUtc, order.Status, order.Subtotal, order.Total, items);
    }
}
