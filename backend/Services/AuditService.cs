using Microsoft.EntityFrameworkCore;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class AuditService
{
    private readonly AppDbContext _db;

    public AuditService(AppDbContext db) => _db = db;

    public async Task LogAsync(AuditAction action, int? userId, string? description, string? entityType = null, int? entityId = null, string? oldValues = null, string? newValues = null, string? ipAddress = null)
    {
        var log = new AuditLog
        {
            Action = action,
            UserId = userId,
            Description = description,
            EntityType = entityType,
            EntityId = entityId,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = ipAddress
        };
        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync();
    }

    public async Task<List<AuditLogDto>> GetAuditLogsAsync(DateTime? from = null, DateTime? to = null, int? userId = null, AuditAction? action = null, int page = 1, int pageSize = 50)
    {
        var query = _db.AuditLogs.Include(a => a.User).AsQueryable();

        if (from.HasValue) query = query.Where(a => a.Timestamp >= from.Value);
        if (to.HasValue) query = query.Where(a => a.Timestamp < to.Value.AddDays(1));
        if (userId.HasValue) query = query.Where(a => a.UserId == userId.Value);
        if (action.HasValue) query = query.Where(a => a.Action == action.Value);

        return await query.OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new AuditLogDto(
                a.Id,
                a.User != null ? a.User.FullName : null,
                a.Action,
                a.Description,
                a.EntityType,
                a.EntityId,
                a.Timestamp
            )).ToListAsync();
    }
}
