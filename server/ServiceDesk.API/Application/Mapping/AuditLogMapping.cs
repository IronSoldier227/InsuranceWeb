using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.AuditLogs;

namespace ServiceDesk.API.Application.Mapping;

public static class AuditLogMapping
{
    public static AuditLogResponse ToResponse(AuditLog log) => new(
        log.Id,
        log.Timestamp,
        log.ActorId,
        log.ActorRole,
        log.Action,
        log.Subject,
        log.EntityId,
        log.Details
    );
}
