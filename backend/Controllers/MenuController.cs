using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Services;

namespace OceanoSymphony.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly MenuService _menuService;

    public MenuController(MenuService menuService) => _menuService = menuService;

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        return Ok(await _menuService.GetCategoriesAsync());
    }

    [HttpGet("items")]
    public async Task<ActionResult<List<MenuItemDto>>> GetMenuItems([FromQuery] int? categoryId, [FromQuery] bool? availableOnly)
    {
        return Ok(await _menuService.GetMenuItemsAsync(categoryId, availableOnly));
    }

    [HttpGet("items/{id}")]
    public async Task<ActionResult<MenuItemDto>> GetMenuItem(int id)
    {
        var item = await _menuService.GetMenuItemByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("items")]
    public async Task<ActionResult<MenuItemDto>> CreateMenuItem([FromBody] CreateMenuItemRequest request)
    {
        var item = await _menuService.CreateMenuItemAsync(request);
        return CreatedAtAction(nameof(GetMenuItem), new { id = item.Id }, item);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("items/{id}")]
    public async Task<IActionResult> UpdateMenuItem(int id, [FromBody] UpdateMenuItemRequest request)
    {
        var success = await _menuService.UpdateMenuItemAsync(id, request);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("items/{id}/86")]
    public async Task<IActionResult> Toggle86(int id, [FromBody] Toggle86Request request)
    {
        var success = await _menuService.Toggle86Async(id, request.Is86);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("items/{id}")]
    public async Task<IActionResult> DeleteMenuItem(int id)
    {
        var success = await _menuService.DeleteMenuItemAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("categories")]
    public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var category = await _menuService.CreateCategoryAsync(request);
        if (category == null) return BadRequest();
        return Ok(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
    {
        var success = await _menuService.UpdateCategoryAsync(id, request);
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var success = await _menuService.DeleteCategoryAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
