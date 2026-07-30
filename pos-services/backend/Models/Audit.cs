using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public enum AuditAction
{
    Login,
    Logout,
    OrderCreated,
    OrderModified,
    OrderCancelled,
    OrderVoided,
    PaymentProcessed,
    PaymentRefunded,
    DiscountApplied,
    TableTransferred,
    MenuUpdated,
    Item86,
    ManagerOverride,
    ReportExported
}

public class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required]
    public AuditAction Action { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    [MaxLength(2000)]
    public string? OldValues { get; set; }

    [MaxLength(2000)]
    public string? NewValues { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    [MaxLength(200)]
    public string? UserAgent { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class ManagerOverride
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ManagerUserId { get; set; }
    public User Manager { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string OverrideType { get; set; } = string.Empty;

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    [MaxLength(2000)]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
