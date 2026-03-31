using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using IplMerchStore.Domain.Entities;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IplMerchStore.Application.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<ProductDto>> GetAllAsync(int page, int pageSize)
    {
        var query = _db.Products
            .Include(x => x.Franchise)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name);

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await _db.Products.Include(p => p.Franchise).FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        return product is null ? null : ToDto(product);
    }

    public async Task<(IEnumerable<ProductDto> Products, int Total)> SearchAsync(ProductSearchQuery query)
    {
        var q = _db.Products.Include(p => p.Franchise).Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Query))
        {
            var normalized = query.Query.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(normalized) || p.Description.ToLower().Contains(normalized));
        }

        if (query.FranchiseId.HasValue)
            q = q.Where(p => p.FranchiseId == query.FranchiseId.Value);

        if (query.ProductType.HasValue)
            q = q.Where(p => p.ProductType == query.ProductType.Value);

        var total = await q.CountAsync();

        var results = await q
            .OrderBy(p => p.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => ToDto(p))
            .ToListAsync();

        return (results, total);
    }

    private static ProductDto ToDto(Product p)
        => new ProductDto(p.Id, p.Name, p.Description, p.ProductType, p.FranchiseId, p.Price, p.Currency, p.ImageUrl, p.InventoryCount, p.IsActive, p.SKU);
}
