using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db) => _db = db;

    public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, int userId)
    {
        var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{DateTime.UtcNow.Ticks % 10000:D4}";
        var order = new Order
        {
            OrderNumber = orderNumber,
            Status = OrderStatus.Pending,
            OrderType = request.OrderType,
            TableId = request.TableId,
            CreatedByUserId = userId,
            GuestCount = request.GuestCount,
            SpecialInstructions = request.SpecialInstructions,
        };

        decimal subTotal = 0;

        foreach (var itemReq in request.Items)
        {
            var menuItem = await _db.MenuItems.FindAsync(itemReq.MenuItemId);
            if (menuItem == null) continue;

            var itemTotal = menuItem.Price * itemReq.Quantity;
            var orderItem = new OrderItem
            {
                MenuItemId = itemReq.MenuItemId,
                Quantity = itemReq.Quantity,
                UnitPrice = menuItem.Price,
                TotalPrice = itemTotal,
                SpecialInstructions = itemReq.SpecialInstructions,
            };

            if (itemReq.ModifierOptionIds != null)
            {
                foreach (var modOptId in itemReq.ModifierOptionIds)
                {
                    var modOpt = await _db.ModifierOptions.FindAsync(modOptId);
                    if (modOpt != null)
                    {
                        orderItem.Modifiers.Add(new OrderModifier
                        {
                            ModifierOptionId = modOptId,
                            AdditionalPrice = modOpt.AdditionalPrice
                        });
                        itemTotal += modOpt.AdditionalPrice * itemReq.Quantity;
                    }
                }
                orderItem.TotalPrice = itemTotal;
            }

            order.Items.Add(orderItem);
            subTotal += itemTotal;
        }

        order.SubTotal = subTotal;
        order.TaxAmount = Math.Round(subTotal * 0.06m, 2);
        order.TotalAmount = subTotal + order.TaxAmount;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Occupy table if assigned
        if (request.TableId.HasValue)
        {
            var table = await _db.RestaurantTables.FindAsync(request.TableId.Value);
            if (table != null && table.Status != TableStatus.Occupied)
            {
                table.Status = TableStatus.Occupied;
                table.OccupiedAt = DateTime.UtcNow;
                table.RunningBillTotal = order.TotalAmount;
                await _db.SaveChangesAsync();
            }
        }

        return new CreateOrderResponse(order.Id, order.OrderNumber, order.TotalAmount);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var o = await _db.Orders
            .Include(o => o.Table)
            .Include(o => o.CreatedBy)
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Include(o => o.Items).ThenInclude(i => i.Modifiers).ThenInclude(m => m.ModifierOption)
            .FirstOrDefaultAsync(o => o.Id == id);

        return o == null ? null : MapToDto(o);
    }

    public async Task<List<OrderDto>> GetOrdersAsync(OrderStatus? status = null, DateTime? date = null)
    {
        var query = _db.Orders
            .Include(o => o.Table)
            .Include(o => o.CreatedBy)
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (date.HasValue)
        {
            var start = date.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(o => o.CreatedAt >= start && o.CreatedAt < end);
        }

        return await query.OrderByDescending(o => o.CreatedAt).Select(MapToDtoExpression).ToListAsync();
    }

    public async Task<List<OrderDto>> GetActiveOrdersAsync()
    {
        return await _db.Orders
            .Include(o => o.Table)
            .Include(o => o.CreatedBy)
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.CreatedAt)
            .Select(MapToDtoExpression)
            .ToListAsync();
    }

    public async Task<List<OrderDto>> GetOrdersByTableAsync(int tableId)
    {
        return await _db.Orders
            .Include(o => o.Table)
            .Include(o => o.CreatedBy)
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Where(o => o.TableId == tableId && o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.CreatedAt)
            .Select(MapToDtoExpression)
            .ToListAsync();
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status, string? notes, int? userId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order == null) return false;

        var previousStatus = order.Status;
        order.Status = status;

        if (status == OrderStatus.Confirmed)
            order.ConfirmedAt = DateTime.UtcNow;
        else if (status == OrderStatus.Completed || status == OrderStatus.Cancelled)
            order.CompletedAt = DateTime.UtcNow;

        _db.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderId = orderId,
            PreviousStatus = previousStatus,
            NewStatus = status,
            ChangedByUserId = userId,
            Notes = notes
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateOrderItemStatusAsync(int orderItemId, OrderItemStatus status)
    {
        var item = await _db.OrderItems.FindAsync(orderItemId);
        if (item == null) return false;

        item.Status = status;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<OrderDto?> RemoveOrderItemAsync(int orderId, int itemId, int userId, string? reason = null)
    {
        var order = await _db.Orders
            .Include(o => o.Table)
            .Include(o => o.CreatedBy)
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Include(o => o.Items).ThenInclude(i => i.Modifiers).ThenInclude(m => m.ModifierOption)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return null;

        var item = order.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return null;

        if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
            return null;

        item.Status = OrderItemStatus.Cancelled;
        item.CancellationReason = reason;

        var ticketItems = await _db.KitchenTicketItems
            .Where(kti => kti.OrderItemId == itemId)
            .ToListAsync();
        foreach (var ti in ticketItems)
            ti.Status = KitchenTicketItemStatus.Ready;

        var nonCancelledItems = order.Items.Where(i => i.Status != OrderItemStatus.Cancelled).ToList();
        order.SubTotal = nonCancelledItems.Sum(i => i.TotalPrice);
        order.TaxAmount = Math.Round(order.SubTotal * 0.06m, 2);
        order.TotalAmount = order.SubTotal + order.TaxAmount;

        if (order.TableId.HasValue)
        {
            var table = await _db.RestaurantTables.FindAsync(order.TableId.Value);
            if (table != null)
                table.RunningBillTotal = order.TotalAmount;
        }

        await _db.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task<int> CreateKitchenTicketAsync(int orderId, KitchenStation station)
    {
        var order = await _db.Orders
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return 0;

        // Filter items by station
        var stationItems = order.Items.Where(i => GetStationForCategory(i.MenuItem.CategoryId) == station).ToList();
        if (!stationItems.Any()) return 0;

        var ticket = new KitchenTicket
        {
            OrderId = orderId,
            Station = station,
        };

        foreach (var item in stationItems)
        {
            ticket.Items.Add(new KitchenTicketItem
            {
                OrderItemId = item.Id,
            });
        }

        _db.KitchenTickets.Add(ticket);
        await _db.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task<List<KitchenTicketDto>> GetKitchenTicketsAsync(KitchenStation? station = null, KitchenTicketStatus? status = null)
    {
        var query = _db.KitchenTickets
            .Include(kt => kt.Order).ThenInclude(o => o.Table)
            .Include(kt => kt.Items).ThenInclude(i => i.OrderItem).ThenInclude(oi => oi.MenuItem)
            .AsQueryable();

        if (station.HasValue)
            query = query.Where(kt => kt.Station == station.Value);

        if (status.HasValue)
            query = query.Where(kt => kt.Status == status.Value);

        return await query.OrderByDescending(kt => kt.CreatedAt)
            .Select(kt => new KitchenTicketDto(
                kt.Id,
                kt.OrderId,
                kt.Order.OrderNumber,
                kt.Station,
                kt.Status,
                kt.CreatedAt,
                kt.StartedAt,
                kt.CompletedAt,
                kt.Priority,
                kt.IsFlagged,
                kt.FlagColor,
                kt.Items.Select(i => new KitchenTicketItemDto(
                    i.Id,
                    i.OrderItemId,
                    i.OrderItem.MenuItem.Name,
                    i.OrderItem.Quantity,
                    i.Status,
                    i.OrderItem.SpecialInstructions
                )).ToList()
            )).ToListAsync();
    }

    public async Task<bool> UpdateKitchenTicketStatusAsync(int ticketId, KitchenTicketStatus status)
    {
        var ticket = await _db.KitchenTickets.FindAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = status;

        if (status == KitchenTicketStatus.Preparing)
            ticket.StartedAt = DateTime.UtcNow;
        else if (status == KitchenTicketStatus.Completed)
            ticket.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    private KitchenStation GetStationForCategory(int categoryId)
    {
        return categoryId switch
        {
            1 or 9 or 10 or 11 or 12 => KitchenStation.Bar,
            2 => KitchenStation.JuiceBar,
            5 => KitchenStation.GrillStation,
            8 => KitchenStation.PastryStation,
            _ => KitchenStation.MainKitchen
        };
    }

    private static OrderDto MapToDto(Order o) => new(
        o.Id, o.OrderNumber, o.Status, o.OrderType,
        o.TableId, o.Table?.Name,
        o.CreatedByUserId, o.CreatedBy?.FullName ?? "",
        o.GuestCount, o.SubTotal, o.TaxAmount, o.DiscountAmount, o.TotalAmount,
        o.SpecialInstructions, o.CreatedAt, o.ConfirmedAt, o.CompletedAt,
        o.Items?.Select(i => new OrderItemDto(
            i.Id, i.MenuItemId, i.MenuItem?.Name ?? "",
            i.Quantity, i.UnitPrice, i.TotalPrice, i.Status,
            i.SpecialInstructions, i.CancellationReason,
            i.Modifiers?.Select(m => new OrderModifierDto(m.Id, m.ModifierOptionId, "", m.AdditionalPrice)).ToList() ?? new()
        )).ToList() ?? new()
    );

    private static System.Linq.Expressions.Expression<Func<Order, OrderDto>> MapToDtoExpression =>
        o => new OrderDto(
            o.Id, o.OrderNumber, o.Status, o.OrderType,
            o.TableId, o.Table != null ? o.Table.Name : null,
            o.CreatedByUserId, o.CreatedBy != null ? o.CreatedBy.FullName : "",
            o.GuestCount, o.SubTotal, o.TaxAmount, o.DiscountAmount, o.TotalAmount,
            o.SpecialInstructions, o.CreatedAt, o.ConfirmedAt, o.CompletedAt,
            o.Items.Select(i => new OrderItemDto(
                i.Id, i.MenuItemId, i.MenuItem != null ? i.MenuItem.Name : "",
                i.Quantity, i.UnitPrice, i.TotalPrice, i.Status,
                i.SpecialInstructions, i.CancellationReason,
                i.Modifiers.Select(m => new OrderModifierDto(m.Id, m.ModifierOptionId, "", m.AdditionalPrice)).ToList()
            )).ToList()
        );
}
