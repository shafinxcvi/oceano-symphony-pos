using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly AuditService _auditService;

    public AuthController(AuthService authService, AuditService auditService)
    {
        _authService = authService;
        _auditService = auditService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null) return Unauthorized(new { message = "Invalid PIN" });

        await _auditService.LogAsync(Models.AuditAction.Login, result.UserId, $"User {result.FullName} logged in");
        return Ok(result);
    }

    [Authorize]
    [HttpGet("users")]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        return Ok(await _authService.GetUsersAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("users")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request)
    {
        var user = await _authService.CreateUserAsync(request.FullName, request.Pin, request.Role);
        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("users/{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var success = await _authService.UpdateUserAsync(id, request.FullName, request.Role, request.IsActive);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("users/{id}/pin")]
    public async Task<IActionResult> AdminChangePin(int id, [FromBody] AdminChangePinRequest request)
    {
        var success = await _authService.AdminChangePinAsync(id, request.NewPin);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var success = await _authService.DeleteUserAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var user = await _authService.GetUserByIdAsync(userId);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [Authorize]
    [HttpPut("change-pin")]
    public async Task<IActionResult> ChangePin([FromBody] ChangePinRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var success = await _authService.ChangePinAsync(userId, request.NewPin);
        if (!success) return BadRequest();
        return Ok(new { message = "PIN changed successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("check-pin")]
    public async Task<IActionResult> CheckPin([FromBody] CheckPinRequest request)
    {
        var exists = await _authService.PinExistsAsync(request.Pin);
        return Ok(new { available = !exists });
    }

    public record ChangePinRequest(string NewPin);
}
