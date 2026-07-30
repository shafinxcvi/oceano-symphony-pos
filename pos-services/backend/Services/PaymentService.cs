using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class PaymentService
{
    private readonly AppDbContext _db;

    public PaymentService(AppDbContext db) => _db = db;

    public async Task<PaymentDto?> ProcessPaymentAsync(ProcessPaymentRequest request, int userId)
    {
        var order = await _db.Orders.FindAsync(request.OrderId);
        if (order == null) return null;

        var payment = new Payment
        {
            OrderId = request.OrderId,
            ProcessedByUserId = userId,
            Method = request.Method,
            Status = PaymentStatus.Completed,
            Amount = request.Amount,
            TipAmount = request.TipAmount,
            ChangeAmount = request.Method == PaymentMethod.Cash ? Math.Max(0, request.Amount - order.TotalAmount - request.TipAmount) : 0,
            ReferenceNumber = request.ReferenceNumber,
            CompletedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);

        // Generate receipt
        var receiptNumber = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{DateTime.UtcNow.Ticks % 10000:D4}";
        payment.Receipts.Add(new Receipt
        {
            ReceiptNumber = receiptNumber
        });

        // Update order status
        order.Status = OrderStatus.Completed;
        order.CompletedAt = DateTime.UtcNow;

        // Free the table
        if (order.TableId.HasValue)
        {
            var table = await _db.RestaurantTables.FindAsync(order.TableId.Value);
            if (table != null)
            {
                table.Status = TableStatus.Available;
                table.OccupiedAt = null;
                table.RunningBillTotal = 0;
            }
        }

        await _db.SaveChangesAsync();

        var processedBy = await _db.Users.FindAsync(userId);
        return new PaymentDto(
            payment.Id, payment.OrderId, order.OrderNumber,
            processedBy?.FullName, payment.Method, payment.Status,
            payment.Amount, payment.TipAmount, payment.ChangeAmount,
            payment.ReferenceNumber, payment.CreatedAt, payment.CompletedAt
        );
    }

    public async Task<List<PaymentDto>> GetPaymentsAsync(DateTime? date = null, int? orderId = null)
    {
        var query = _db.Payments
            .Include(p => p.Order)
            .Include(p => p.ProcessedBy)
            .AsQueryable();

        if (date.HasValue)
        {
            var start = date.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(p => p.CreatedAt >= start && p.CreatedAt < end);
        }

        if (orderId.HasValue)
            query = query.Where(p => p.OrderId == orderId.Value);

        return await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new PaymentDto(
                p.Id, p.OrderId, p.Order.OrderNumber,
                p.ProcessedBy != null ? p.ProcessedBy.FullName : null,
                p.Method, p.Status, p.Amount, p.TipAmount, p.ChangeAmount,
                p.ReferenceNumber, p.CreatedAt, p.CompletedAt
            )).ToListAsync();
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var tables = await _db.RestaurantTables.ToListAsync();
        var todayOrders = await _db.Orders.Where(o => o.CreatedAt >= today && o.CreatedAt < tomorrow).ToListAsync();
        var todayPayments = await _db.Payments
            .Where(p => p.CreatedAt >= today && p.CreatedAt < tomorrow && p.Status == PaymentStatus.Completed)
            .ToListAsync();

        return new DashboardSummaryDto(
            TotalTables: tables.Count,
            AvailableTables: tables.Count(t => t.Status == TableStatus.Available),
            OccupiedTables: tables.Count(t => t.Status == TableStatus.Occupied),
            PendingOrders: todayOrders.Count(o => o.Status == OrderStatus.Pending),
            PreparingOrders: todayOrders.Count(o => o.Status == OrderStatus.Preparing),
            ReadyOrders: todayOrders.Count(o => o.Status == OrderStatus.Ready),
            TodaySales: todayPayments.Sum(p => p.Amount),
            TodayOrders: todayOrders.Count
        );
    }
}
