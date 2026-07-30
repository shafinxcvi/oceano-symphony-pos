using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class TableService
{
    private readonly AppDbContext _db;

    public TableService(AppDbContext db) => _db = db;

    public async Task<List<TableDto>> GetTablesAsync(string? section = null)
    {
        var query = _db.RestaurantTables.AsQueryable();

        if (!string.IsNullOrEmpty(section))
            query = query.Where(t => t.Section == section);

        return await query.OrderBy(t => t.Name).Select(t => new TableDto(
            t.Id, t.Name, t.Capacity, t.GuestCount, t.Status, t.Section, t.Area, t.OccupiedAt, t.RunningBillTotal
        )).ToListAsync();
    }

    public async Task<List<TableDto>> GetTablesAllAsync()
    {
        return await _db.RestaurantTables.OrderBy(t => t.Name).Select(t => new TableDto(
            t.Id, t.Name, t.Capacity, t.GuestCount, t.Status, t.Section, t.Area, t.OccupiedAt, t.RunningBillTotal
        )).ToListAsync();
    }

    public async Task<TableDto?> GetTableByIdAsync(int id)
    {
        var t = await _db.RestaurantTables.FindAsync(id);
        return t == null ? null : new TableDto(t.Id, t.Name, t.Capacity, t.GuestCount, t.Status, t.Section, t.Area, t.OccupiedAt, t.RunningBillTotal);
    }

    public async Task<bool> OccupyTableAsync(int tableId, int guestCount = 0)
    {
        var table = await _db.RestaurantTables.FindAsync(tableId);
        if (table == null || table.Status == TableStatus.Occupied) return false;

        table.Status = TableStatus.Occupied;
        table.OccupiedAt = DateTime.UtcNow;
        table.GuestCount = guestCount;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> FreeTableAsync(int tableId)
    {
        var table = await _db.RestaurantTables.FindAsync(tableId);
        if (table == null) return false;

        table.Status = TableStatus.Available;
        table.OccupiedAt = null;
        table.GuestCount = 0;
        table.RunningBillTotal = 0;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TransferTableAsync(int fromTableId, TransferTableRequest request, int userId)
    {
        var fromTable = await _db.RestaurantTables.FindAsync(fromTableId);
        var toTable = await _db.RestaurantTables.FindAsync(request.ToTableId);
        if (fromTable == null || toTable == null) return false;
        if (toTable.Status == TableStatus.Occupied) return false;

        var transfer = new TableTransfer
        {
            FromTableId = fromTableId,
            ToTableId = request.ToTableId,
            OrderId = request.OrderId,
            PerformedByUserId = userId,
            Reason = request.Reason
        };
        _db.TableTransfers.Add(transfer);

        if (request.OrderId.HasValue)
        {
            var order = await _db.Orders.FindAsync(request.OrderId.Value);
            if (order != null)
            {
                order.TableId = request.ToTableId;
            }
        }

        fromTable.Status = TableStatus.Available;
        fromTable.OccupiedAt = null;
        fromTable.RunningBillTotal = 0;

        toTable.Status = TableStatus.Occupied;
        toTable.OccupiedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateTableStatusAsync(int tableId, TableStatus status)
    {
        var table = await _db.RestaurantTables.FindAsync(tableId);
        if (table == null) return false;

        table.Status = status;
        if (status == TableStatus.Available)
        {
            table.OccupiedAt = null;
            table.RunningBillTotal = 0;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<TableDto?> CreateTableAsync(CreateTableRequest request)
    {
        var table = new RestaurantTable
        {
            Name = request.Name,
            Capacity = request.Capacity,
            Section = request.Section,
            Area = request.Area,
            Status = TableStatus.Available
        };
        _db.RestaurantTables.Add(table);
        await _db.SaveChangesAsync();
        return new TableDto(table.Id, table.Name, table.Capacity, table.GuestCount, table.Status, table.Section, table.Area, table.OccupiedAt, table.RunningBillTotal);
    }

    public async Task<bool> UpdateTableAsync(int id, UpdateTableRequest request)
    {
        var table = await _db.RestaurantTables.FindAsync(id);
        if (table == null) return false;

        table.Name = request.Name;
        table.Capacity = request.Capacity;
        table.Section = request.Section;
        table.Area = request.Area;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTableAsync(int id)
    {
        var table = await _db.RestaurantTables.FindAsync(id);
        if (table == null) return false;

        _db.RestaurantTables.Remove(table);
        await _db.SaveChangesAsync();
        return true;
    }
}
