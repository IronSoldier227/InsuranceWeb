using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Application.Mapping;
using ServiceDesk.API.Data;
using ServiceDesk.API.DTOs.AuditLogs;
using ServiceDesk.API.Domain;

namespace ServiceDesk.API.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _db;

    public AuditLogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<AuditLogResponse>> GetAllAsync()
    {
        var logs = await _db.AuditLogs.OrderByDescending(l => l.Timestamp).ToListAsync();
        return logs.Select(AuditLogMapping.ToResponse);
    }

    public async Task CreateAsync(string actorId, string actorRole, string action, string subject, int? entityId, string details)
    {
        var actorDisplayName = await GetActorDisplayNameAsync(actorId);
        var log = new AuditLog
        {
            Timestamp = DateTimeOffset.UtcNow,
            ActorId = actorDisplayName,
            ActorRole = actorRole,
            Action = action,
            Subject = subject,
            EntityId = entityId,
            Details = details
        };

        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync();
    }

    private async Task<string> GetActorDisplayNameAsync(string actorId)
    {
        if (string.IsNullOrWhiteSpace(actorId) || actorId == "system")
            return actorId;

        var user = await _db.Users.FindAsync(actorId);
        return user?.DisplayName ?? actorId;
    }
}
