using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using IplMerchStore.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IplMerchStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService) => _productService = productService;

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var products = await _productService.GetAllAsync(page, pageSize);
        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts([FromQuery] string? q, [FromQuery] Guid? franchiseId, [FromQuery] ProductType? type, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (products, total) = await _productService.SearchAsync(new ProductSearchQuery(q, franchiseId, type, page, pageSize));
        return Ok(new { products, total, page, pageSize });
    }
}
