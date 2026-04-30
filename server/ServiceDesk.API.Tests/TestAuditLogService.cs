using ServiceDesk.API.Application.Services;
using ServiceDesk.API.DTOs.AuditLogs;

namespace ServiceDesk.API.Tests;

internal sealed class TestAuditLogService : IAuditLogService
{
    public List<(string ActorId, string ActorRole, string Action, string Subject, int? EntityId, string Details)> Entries { get; } = new();

    public Task<IEnumerable<AuditLogResponse>> GetAllAsync() =>
        Task.FromResult(Enumerable.Empty<AuditLogResponse>());

    public Task CreateAsync(string actorId, string actorRole, string action, string subject, int? entityId, string details)
    {
        Entries.Add((actorId, actorRole, action, subject, entityId, details));
        return Task.CompletedTask;
    }
}
