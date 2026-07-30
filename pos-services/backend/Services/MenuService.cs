using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class MenuService
{
    private readonly AppDbContext _db;

    public MenuService(AppDbContext db) => _db = db;

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryDto(c.Id, c.Name, c.SortOrder, c.IsActive))
            .ToListAsync();
    }

    public async Task<List<MenuItemDto>> GetMenuItemsAsync(int? categoryId = null, bool? availableOnly = null)
    {
        var query = _db.MenuItems.Include(m => m.Category).AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(m => m.CategoryId == categoryId.Value);

        if (availableOnly == true)
            query = query.Where(m => m.IsAvailable && !m.Is86);

        return await query
            .OrderBy(m => m.Category.SortOrder).ThenBy(m => m.SortOrder)
            .Select(m => new MenuItemDto(
                m.Id, m.Name, m.Price, m.Description, m.ImageUrl,
                m.CategoryId, m.Category.Name, m.IsAvailable, m.Is86, m.SortOrder))
            .ToListAsync();
    }

    public async Task<MenuItemDto?> GetMenuItemByIdAsync(int id)
    {
        var m = await _db.MenuItems.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id);
        return m == null ? null : new MenuItemDto(
            m.Id, m.Name, m.Price, m.Description, m.ImageUrl,
            m.CategoryId, m.Category.Name, m.IsAvailable, m.Is86, m.SortOrder);
    }

    public async Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemRequest request)
    {
        var item = new MenuItem
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            IsAvailable = request.IsAvailable,
            SortOrder = await _db.MenuItems.CountAsync(m => m.CategoryId == request.CategoryId) + 1
        };
        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync();

        var cat = await _db.Categories.FindAsync(request.CategoryId);
        return new MenuItemDto(item.Id, item.Name, item.Price, item.Description, item.ImageUrl,
            item.CategoryId, cat?.Name ?? "", item.IsAvailable, item.Is86, item.SortOrder);
    }

    public async Task<bool> UpdateMenuItemAsync(int id, UpdateMenuItemRequest request)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null) return false;

        item.Name = request.Name;
        item.Price = request.Price;
        item.Description = request.Description;
        item.ImageUrl = request.ImageUrl;
        item.IsAvailable = request.IsAvailable;
        item.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Toggle86Async(int id, bool is86)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null) return false;

        item.Is86 = is86;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteMenuItemAsync(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null) return false;

        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            SortOrder = request.SortOrder,
            IsActive = true
        };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return new CategoryDto(category.Id, category.Name, category.SortOrder, category.IsActive);
    }

    public async Task<bool> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return false;

        category.Name = request.Name;
        category.SortOrder = request.SortOrder;
        category.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return false;

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return true;
    }
}
