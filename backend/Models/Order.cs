using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Ready,
    Served,
    Completed,
    Cancelled
}

public enum OrderType
{
    DineIn,
    Takeaway,
    Delivery
}

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public OrderType OrderType { get; set; } = OrderType.DineIn;

    public int? TableId { get; set; }
    public RestaurantTable? Table { get; set; }

    public int CreatedByUserId { get; set; }
    public User CreatedBy { get; set; } = null!;

    public int? AssignedWaiterUserId { get; set; }
    public User? AssignedWaiter { get; set; }

    public int GuestCount { get; set; } = 1;

    [Column(TypeName = "decimal(10,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(500)]
    public string? SpecialInstructions { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public ICollection<KitchenTicket> KitchenTickets { get; set; } = new List<KitchenTicket>();
}

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Required]
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    public OrderItemStatus Status { get; set; } = OrderItemStatus.Pending;

    [MaxLength(500)]
    public string? SpecialInstructions { get; set; }

    [MaxLength(500)]
    public string? CancellationReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderModifier> Modifiers { get; set; } = new List<OrderModifier>();
}

public enum OrderItemStatus
{
    Pending,
    Preparing,
    Ready,
    Served,
    Cancelled
}

public class OrderModifier
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;

    [Required]
    public int ModifierOptionId { get; set; }
    public ModifierOption ModifierOption { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    public decimal AdditionalPrice { get; set; }
}

public class OrderStatusHistory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Required]
    public OrderStatus PreviousStatus { get; set; }

    [Required]
    public OrderStatus NewStatus { get; set; }

    public int? ChangedByUserId { get; set; }
    public User? ChangedBy { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
