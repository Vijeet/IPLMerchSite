using FluentAssertions;
using IplMerchStore.Application.Services;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CartServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        var franchise = new IplMerchStore.Domain.Entities.Franchise { Id = Guid.NewGuid(), Name = "Test", Abbreviation = "T", LogoUrl = "", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow };
        context.Franchises.Add(franchise);
        var product = new IplMerchStore.Domain.Entities.Product { Id = Guid.NewGuid(), Name = "P", Description = "D", ProductType = IplMerchStore.Domain.Entities.ProductType.Jersey, FranchiseId = franchise.Id, Price = 100M, Currency="INR", ImageUrl="", InventoryCount=10, IsActive=true, SKU="SKU", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow };
        context.Products.Add(product);
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task AddItemAsync_ShouldCreateCartAndItem()
    {
        var context = CreateContext();
        var cartService = new CartService(context);
        var userId = Guid.NewGuid();
        var prodId = context.Products.Single().Id;

        var cart = await cartService.AddItemAsync(userId, new IplMerchStore.Application.Dtos.CartItemRequest(prodId, 2));

        cart.Items.Should().HaveCount(1);
        cart.Total.Should().Be(200);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowWhenInventoryInsufficient()
    {
        var context = CreateContext();
        var cartService = new CartService(context);
        var userId = Guid.NewGuid();
        var prodId = context.Products.Single().Id;
        await Assert.ThrowsAsync<InvalidOperationException>(() => cartService.AddItemAsync(userId, new IplMerchStore.Application.Dtos.CartItemRequest(prodId, 20)));
    }
}
