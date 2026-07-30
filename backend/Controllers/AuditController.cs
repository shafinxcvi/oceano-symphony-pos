using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditController : ControllerBase
{
    private readonly AuditService _auditService;

    public AuditController(AuditService auditService) => _auditService = auditService;

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public async Task<ActionResult<List<AuditLogDto>>> GetAuditLogs(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] int? userId, [FromQuery] AuditAction? action,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        return Ok(await _auditService.GetAuditLogsAsync(from, to, userId, action, page, pageSize));
    }
}
