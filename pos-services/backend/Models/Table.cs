using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public enum TableStatus
{
    Available,
    Occupied,
    PaymentInProgress,
    Reserved,
    OutOfService
}

public class RestaurantTable
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int Capacity { get; set; } = 4;

    public int GuestCount { get; set; } = 0;

    public TableStatus Status { get; set; } = TableStatus.Available;

    [Required]
    [MaxLength(50)]
    public string Section { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Area { get; set; }

    public DateTime? OccupiedAt { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal RunningBillTotal { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class TableTransfer
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int FromTableId { get; set; }
    public RestaurantTable FromTable { get; set; } = null!;

    [Required]
    public int ToTableId { get; set; }
    public RestaurantTable ToTable { get; set; } = null!;

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    public int PerformedByUserId { get; set; }
    public User PerformedBy { get; set; } = null!;

    public DateTime TransferredAt { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Reason { get; set; }
}
