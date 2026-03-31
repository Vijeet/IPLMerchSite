using IplMerchStore.Domain.Entities;

namespace IplMerchStore.Application.Dtos;

public record ProductSearchQuery(
    string? Query,
    Guid? FranchiseId,
    ProductType? ProductType,
    int Page,
    int PageSize
);
