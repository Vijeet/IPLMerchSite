using FluentAssertions;
using IplMerchStore.Application.Services;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ProductServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByQueryAndFranchise()
    {
        var context = CreateContext();
        context.Franchises.Add(new IplMerchStore.Domain.Entities.Franchise { Id = Guid.NewGuid(), Name = "Test", Abbreviation = "T", LogoUrl = "", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow });
        var franchiseId = context.Franchises.Single().Id;
        context.Products.AddRange(
            new IplMerchStore.Domain.Entities.Product { Id = Guid.NewGuid(), Name = "Alpha Jersey", Description = "desc", ProductType = IplMerchStore.Domain.Entities.ProductType.Jersey, FranchiseId = franchiseId, Price = 100, Currency = "INR", ImageUrl = "", InventoryCount=10, IsActive=true, SKU="A1", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow },
            new IplMerchStore.Domain.Entities.Product { Id = Guid.NewGuid(), Name = "Beta Cap", Description = "desc", ProductType = IplMerchStore.Domain.Entities.ProductType.Cap, FranchiseId = franchiseId, Price = 90, Currency = "INR", ImageUrl = "", InventoryCount=5, IsActive=true, SKU="B1", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow });
        context.SaveChanges();

        var service = new ProductService(context);
        var (products, total) = await service.SearchAsync(new IplMerchStore.Application.Dtos.ProductSearchQuery("Alpha", franchiseId, null, 1, 10));

        total.Should().Be(1);
        products.Should().ContainSingle(p => p.Name == "Alpha Jersey");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNullForNotFound()
    {
        var context = CreateContext();
        var service = new ProductService(context);
        var result = await service.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }
}
