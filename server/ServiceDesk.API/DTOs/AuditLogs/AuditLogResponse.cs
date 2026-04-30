namespace ServiceDesk.API.DTOs.AuditLogs;

public record AuditLogResponse(
    int Id,
    DateTimeOffset Timestamp,
    string ActorDisplayName,
    string ActorRole,
    string Action,
    string Subject,
    int? EntityId,
    string Details
);
