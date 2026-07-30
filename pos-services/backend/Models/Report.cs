using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OceanoSymphony.Api.Models;

public class DailyClosing
{
    [Key]
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalSales { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal CashSales { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal CardSales { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal QRSales { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalTax { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalDiscounts { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalTips { get; set; }

    public int TotalOrders { get; set; }

    public int? ClosedByUserId { get; set; }
    public User? ClosedBy { get; set; }

    public DateTime ClosedAt { get; set; } = DateTime.UtcNow;

    public bool IsExported { get; set; } = false;
}

public class SalesSummary
{
    [Key]
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [MaxLength(50)]
    public string Section { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ServerName { get; set; }

    [MaxLength(50)]
    public string PaymentType { get; set; } = string.Empty;

    public int OrderCount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DiscountAmount { get; set; }
}
