using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IplMerchStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    public CartController(ICartService cartService) => _cartService = cartService;

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetCart(Guid userId) => Ok(await _cartService.GetCartAsync(userId));

    [HttpPost("{userId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid userId, [FromBody] CartItemRequest request)
    {
        var cart = await _cartService.AddItemAsync(userId, request);
        return Ok(cart);
    }

    [HttpPut("{userId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid userId, Guid productId, [FromBody] CartItemRequest request)
    {
        var cart = await _cartService.UpdateItemAsync(userId, productId, request);
        return Ok(cart);
    }

    [HttpDelete("{userId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid userId, Guid productId)
    {
        await _cartService.RemoveItemAsync(userId, productId);
        return NoContent();
    }
}
