using IplMerchStore.Application.Interfaces;
using IplMerchStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IplMerchStore.Application.Services;

public class SearchService : ISearchService
{
    private readonly AppDbContext _db;

    public SearchService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<string>> GetSuggestionsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Array.Empty<string>();

        var normalized = query.Trim().ToLower();
        return await _db.Products
            .Where(p => p.Name.ToLower().Contains(normalized))
            .OrderBy(p => p.Name)
            .Take(10)
            .Select(p => p.Name)
            .Distinct()
            .ToListAsync();
    }
}
