using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public enum KitchenStation
{
    MainKitchen,
    Bar,
    JuiceBar,
    GrillStation,
    PastryStation
}

public enum KitchenTicketStatus
{
    Pending,
    Preparing,
    Ready,
    Completed,
    Cancelled
}

public class KitchenTicket
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Required]
    public KitchenStation Station { get; set; }

    public KitchenTicketStatus Status { get; set; } = KitchenTicketStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int Priority { get; set; } = 0;

    public bool IsFlagged { get; set; } = false;

    [MaxLength(10)]
    public string? FlagColor { get; set; }

    public ICollection<KitchenTicketItem> Items { get; set; } = new List<KitchenTicketItem>();
    public ICollection<PreparationLog> PreparationLogs { get; set; } = new List<PreparationLog>();
}

public class KitchenTicketItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int KitchenTicketId { get; set; }
    public KitchenTicket KitchenTicket { get; set; } = null!;

    [Required]
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;

    public KitchenTicketItemStatus Status { get; set; } = KitchenTicketItemStatus.Pending;

    public DateTime? MarkedReadyAt { get; set; }
}

public enum KitchenTicketItemStatus
{
    Pending,
    Preparing,
    Ready
}

public class PreparationLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int KitchenTicketId { get; set; }
    public KitchenTicket KitchenTicket { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    public int? UserId { get; set; }
    public User? User { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
