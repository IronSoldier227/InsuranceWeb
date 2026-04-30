using ServiceDesk.API.DTOs.AuditLogs;

namespace ServiceDesk.API.Application.Services;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogResponse>> GetAllAsync();
    Task CreateAsync(string actorId, string actorRole, string action, string subject, int? entityId, string details);
}
