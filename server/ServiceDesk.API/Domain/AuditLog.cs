namespace ServiceDesk.API.Domain;

public class AuditLog
{
    public int Id { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string ActorId { get; set; } = default!;
    public string ActorRole { get; set; } = default!;
    public string Action { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public int? EntityId { get; set; }
    public string Details { get; set; } = default!;
}
