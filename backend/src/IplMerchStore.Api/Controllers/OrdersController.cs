using IplMerchStore.Application.Dtos;
using IplMerchStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IplMerchStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        var order = await _orderService.CheckoutAsync(request);
        return CreatedAtAction(nameof(GetOrder), new { userId = order.UserId, orderId = order.OrderId }, order);
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetOrders(Guid userId)
    {
        var orders = await _orderService.GetOrdersAsync(userId);
        return Ok(orders);
    }

    [HttpGet("{userId:guid}/{orderId:guid}")]
    public async Task<IActionResult> GetOrder(Guid userId, Guid orderId)
    {
        var order = await _orderService.GetOrderAsync(userId, orderId);
        if (order == null) return NotFound();
        return Ok(order);
    }
}
