using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly PaymentService _paymentService;
    private readonly AuditService _auditService;

    public PaymentController(PaymentService paymentService, AuditService auditService)
    {
        _paymentService = paymentService;
        _auditService = auditService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> ProcessPayment([FromBody] ProcessPaymentRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _paymentService.ProcessPaymentAsync(request, userId);
        if (result == null) return BadRequest(new { message = "Payment failed" });

        await _auditService.LogAsync(Models.AuditAction.PaymentProcessed, userId,
            $"Payment of RM {request.Amount:F2} processed for order", "Payment", result.Id);

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<PaymentDto>>> GetPayments([FromQuery] DateTime? date, [FromQuery] int? orderId)
    {
        return Ok(await _paymentService.GetPaymentsAsync(date, orderId));
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard()
    {
        return Ok(await _paymentService.GetDashboardSummaryAsync());
    }
}
