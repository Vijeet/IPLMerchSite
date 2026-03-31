namespace IplMerchStore.Domain.Entities;

public class Franchise : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Abbreviation { get; set; } = default!;
    public string LogoUrl { get; set; } = default!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
