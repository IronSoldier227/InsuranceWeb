using ServiceDesk.API.Domain;
using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.Domain;

public class Policy
{
    public int Id { get; set; }
    public int ClaimId { get; set; }
    public Claim Claim { get; set; } = default!;
    [MaxLength(50)]
    public string PolicyNumber { get; set; } = default!;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ValidUntil { get; set; }
}
