using IplMerchStore.Domain.Entities;

namespace IplMerchStore.Application.Dtos;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    ProductType ProductType,
    Guid FranchiseId,
    decimal Price,
    string Currency,
    string ImageUrl,
    int InventoryCount,
    bool IsActive,
    string SKU
);
