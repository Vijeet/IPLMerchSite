using IplMerchStore.Domain.Entities;
using IplMerchStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IplMerchStore.Infrastructure.Data;

public static class DbSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var franchises = new List<Franchise>
        {
            new() { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name="Mumbai Indians", Abbreviation="MI", LogoUrl="https://example.com/mi.png", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow},
            new() { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name="Chennai Super Kings", Abbreviation="CSK", LogoUrl="https://example.com/csk.png", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow},
            new() { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name="Royal Challengers Bangalore", Abbreviation="RCB", LogoUrl="https://example.com/rcb.png", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow},
            new() { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name="Kolkata Knight Riders", Abbreviation="KKR", LogoUrl="https://example.com/kkr.png", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow},
            new() { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name="Delhi Capitals", Abbreviation="DC", LogoUrl="https://example.com/dc.png", CreatedAtUtc=DateTime.UtcNow, UpdatedAtUtc=DateTime.UtcNow}
        };

        modelBuilder.Entity<Franchise>().HasData(franchises);

        var products = new List<Product>();
        var random = new Random(1234);
        var types = Enum.GetValues<ProductType>();
        for (int i = 0; i < 50; i++)
        {
            var franchise = franchises[i % franchises.Count];
            var type = types[i % types.Length];
            products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = $"{franchise.Abbreviation} {type} {i+1}",
                Description = $"{franchise.Name} official {type} item",
                ProductType = type,
                FranchiseId = franchise.Id,
                Currency = "INR",
                Price = 999 + i*10,
                ImageUrl = $"https://example.com/{franchise.Abbreviation.ToLower()}-{type.ToString().ToLower()}-{i}.jpg",
                InventoryCount = 20 + random.Next(0, 30),
                IsActive = true,
                SKU = $"{franchise.Abbreviation}-{type.ToString().ToUpper()}-{i+1:000}",
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        modelBuilder.Entity<Product>().HasData(products);
    }
}
