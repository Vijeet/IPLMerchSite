namespace IplMerchStore.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public ProductType ProductType { get; set; }
    public Guid FranchiseId { get; set; }
    public Franchise Franchise { get; set; } = default!;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";
    public string ImageUrl { get; set; } = default!;
    public int InventoryCount { get; set; }
    public bool IsActive { get; set; } = true;
    public string SKU { get; set; } = default!;
}
