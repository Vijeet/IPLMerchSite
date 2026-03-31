using IplMerchStore.Application.Dtos;

namespace IplMerchStore.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(int page, int pageSize);
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<(IEnumerable<ProductDto> Products, int Total)> SearchAsync(ProductSearchQuery query);
}
