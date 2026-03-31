using FluentAssertions;
using IplMerchStore.Application.Services;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class OrderServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        var franchise = new IplMerchStore.Domain.Entities.Franchise { Id = Guid.NewGuid(), Name="X", Abbreviation="X", LogoUrl="", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow };
        context.Franchises.Add(franchise);
        var product = new IplMerchStore.Domain.Entities.Product { Id=Guid.NewGuid(), Name="P", Description="D", ProductType=IplMerchStore.Domain.Entities.ProductType.Mug, FranchiseId=franchise.Id, Price=150M, Currency="INR", ImageUrl="", InventoryCount=10, IsActive=true, SKU="SKU123", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow };
        context.Products.Add(product);
        context.SaveChanges();

        var userId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var cart = new IplMerchStore.Domain.Entities.Cart { Id=Guid.NewGuid(), UserId = userId, CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow };
        var cartItem = new IplMerchStore.Domain.Entities.CartItem { Id = Guid.NewGuid(), CartId = cart.Id, ProductId = product.Id, Product = product, UnitPrice = 150, Quantity = 2, CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow};
        cart.Items.Add(cartItem);
        context.Carts.Add(cart);
        context.CartItems.Add(cartItem);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrderAndClearCart()
    {
        var context = CreateContext();
        var orderService = new OrderService(context);
        var request = new IplMerchStore.Application.Dtos.CheckoutRequest(Guid.Parse("99999999-9999-9999-9999-999999999999"));

        var order = await orderService.CheckoutAsync(request);

        order.Should().NotBeNull();
        order.Items.Should().HaveCount(1);
        order.Total.Should().Be(300);
        (await context.Carts.Include(c => c.Items).FirstAsync(c => c.UserId == request.UserId)).Items.Should().BeEmpty();
    }
}
