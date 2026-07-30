using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TableController : ControllerBase
{
    private readonly TableService _tableService;

    public TableController(TableService tableService) => _tableService = tableService;

    [HttpGet]
    public async Task<ActionResult<List<TableDto>>> GetTables([FromQuery] string? section)
    {
        return Ok(await _tableService.GetTablesAsync(section));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TableDto>> GetTable(int id)
    {
        var table = await _tableService.GetTableByIdAsync(id);
        if (table == null) return NotFound();
        return Ok(table);
    }

    [HttpPost("{id}/occupy")]
    public async Task<IActionResult> OccupyTable(int id, [FromBody] OccupyTableRequest? request = null)
    {
        var guestCount = request?.GuestCount ?? 0;
        var success = await _tableService.OccupyTableAsync(id, guestCount);
        if (!success) return BadRequest(new { message = "Table not available" });
        return Ok(new { message = "Table occupied" });
    }

    [HttpPost("{id}/free")]
    public async Task<IActionResult> FreeTable(int id)
    {
        var success = await _tableService.FreeTableAsync(id);
        if (!success) return NotFound();
        return Ok(new { message = "Table freed" });
    }

    [HttpPost("{id}/transfer")]
    public async Task<IActionResult> TransferTable(int id, [FromBody] TransferTableRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var success = await _tableService.TransferTableAsync(id, request, userId);
        if (!success) return BadRequest(new { message = "Transfer failed" });
        return Ok(new { message = "Table transferred" });
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTableStatusRequest request)
    {
        var success = await _tableService.UpdateTableStatusAsync(id, request.Status);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TableDto>> CreateTable([FromBody] CreateTableRequest request)
    {
        var table = await _tableService.CreateTableAsync(request);
        if (table == null) return BadRequest();
        return Ok(table);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTable(int id, [FromBody] UpdateTableRequest request)
    {
        var success = await _tableService.UpdateTableAsync(id, request);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTable(int id)
    {
        var success = await _tableService.DeleteTableAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    public record OccupyTableRequest(int GuestCount);
    public record UpdateTableStatusRequest(TableStatus Status);
}
