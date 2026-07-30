using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

public class MenuItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public bool IsAvailable { get; set; } = true;

    public bool Is86 { get; set; } = false;

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Modifier> Modifiers { get; set; } = new List<Modifier>();
    public ICollection<MenuAvailability> Availabilities { get; set; } = new List<MenuAvailability>();
}

public class Modifier
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public bool IsRequired { get; set; }

    public int MaxSelections { get; set; } = 1;

    public ICollection<ModifierOption> Options { get; set; } = new List<ModifierOption>();
}

public class ModifierOption
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal AdditionalPrice { get; set; }

    [Required]
    public int ModifierId { get; set; }
    public Modifier Modifier { get; set; } = null!;

    public bool IsAvailable { get; set; } = true;

    public ICollection<OrderModifier> OrderModifiers { get; set; } = new List<OrderModifier>();
}

public class MenuAvailability
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly AvailableFrom { get; set; }

    public TimeOnly AvailableUntil { get; set; }

    public bool IsAvailable { get; set; } = true;
}
