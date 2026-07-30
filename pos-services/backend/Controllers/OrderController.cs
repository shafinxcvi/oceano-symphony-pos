using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly AuditService _auditService;

    public OrderController(OrderService orderService, AuditService auditService)
    {
        _orderService = orderService;
        _auditService = auditService;
    }

    [HttpPost]
    public async Task<ActionResult<CreateOrderResponse>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _orderService.CreateOrderAsync(request, userId);

        await _auditService.LogAsync(AuditAction.OrderCreated, userId,
            $"Order {result.OrderNumber} created with total RM {result.TotalAmount:F2}",
            "Order", result.Id);

        // Create kitchen tickets
        await _orderService.CreateKitchenTicketAsync(result.Id, KitchenStation.MainKitchen);
        await _orderService.CreateKitchenTicketAsync(result.Id, KitchenStation.Bar);
        await _orderService.CreateKitchenTicketAsync(result.Id, KitchenStation.JuiceBar);
        await _orderService.CreateKitchenTicketAsync(result.Id, KitchenStation.GrillStation);
        await _orderService.CreateKitchenTicketAsync(result.Id, KitchenStation.PastryStation);

        return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetOrders([FromQuery] OrderStatus? status, [FromQuery] DateTime? date)
    {
        return Ok(await _orderService.GetOrdersAsync(status, date));
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<OrderDto>>> GetActiveOrders()
    {
        return Ok(await _orderService.GetActiveOrdersAsync());
    }

    [HttpGet("table/{tableId}")]
    public async Task<ActionResult<List<OrderDto>>> GetOrdersByTable(int tableId)
    {
        return Ok(await _orderService.GetOrdersByTableAsync(tableId));
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var success = await _orderService.UpdateOrderStatusAsync(id, request.Status, request.Notes, userId);
        if (!success) return NotFound();

        await _auditService.LogAsync(AuditAction.OrderModified, userId,
            $"Order status changed to {request.Status}", "Order", id);

        return NoContent();
    }

    [HttpPut("items/{itemId}/status")]
    public async Task<IActionResult> UpdateOrderItemStatus(int itemId, [FromBody] UpdateOrderItemStatusRequest request)
    {
        var success = await _orderService.UpdateOrderItemStatusAsync(itemId, request.Status);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{orderId}/items/{itemId}")]
    public async Task<ActionResult<OrderDto>> RemoveOrderItem(int orderId, int itemId, [FromBody] RemoveOrderItemRequest? request = null)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _orderService.RemoveOrderItemAsync(orderId, itemId, userId, request?.Reason);
        if (result == null) return NotFound();

        await _auditService.LogAsync(AuditAction.OrderVoided, userId,
            $"Item #{itemId} removed from order #{orderId}", "OrderItem", itemId);

        return Ok(result);
    }

    // Kitchen endpoints
    [HttpGet("kitchen/tickets")]
    public async Task<ActionResult<List<KitchenTicketDto>>> GetKitchenTickets([FromQuery] KitchenStation? station, [FromQuery] KitchenTicketStatus? status)
    {
        return Ok(await _orderService.GetKitchenTicketsAsync(station, status));
    }

    [Authorize(Roles = "Kitchen,Bartender,JuiceBar,Admin")]
    [HttpPut("kitchen/tickets/{ticketId}/status")]
    public async Task<IActionResult> UpdateKitchenTicketStatus(int ticketId, [FromBody] UpdateKitchenTicketStatusRequest request)
    {
        var success = await _orderService.UpdateKitchenTicketStatusAsync(ticketId, request.Status);
        if (!success) return NotFound();
        return NoContent();
    }
}
