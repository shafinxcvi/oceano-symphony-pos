using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public enum PaymentMethod
{
    Cash,
    CreditCard,
    DebitCard,
    QRPayment,
    OnlineBanking,
    EWallet
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded,
    Partial
}

public class Payment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int? ProcessedByUserId { get; set; }
    public User? ProcessedBy { get; set; }

    [Required]
    public PaymentMethod Method { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TipAmount { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal ChangeAmount { get; set; } = 0;

    [MaxLength(200)]
    public string? ReferenceNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
}

public class Receipt
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PaymentId { get; set; }
    public Payment Payment { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string ReceiptNumber { get; set; } = string.Empty;

    public bool IsPrinted { get; set; } = false;

    public bool IsEmailed { get; set; } = false;

    [MaxLength(200)]
    public string? EmailAddress { get; set; }

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class SplitBill
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [MaxLength(100)]
    public string SplitIdentifier { get; set; } = string.Empty;

    public SplitMethod Method { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public bool IsPaid { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum SplitMethod
{
    ByItem,
    BySeat,
    Even
}

public class Discount
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public DiscountType Type { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Value { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal CalculatedAmount { get; set; }

    public int? ApprovedByUserId { get; set; }
    public User? ApprovedBy { get; set; }

    public int? RequestedByUserId { get; set; }
    public User? RequestedBy { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum DiscountType
{
    Percentage,
    FixedAmount,
    Comp
}
