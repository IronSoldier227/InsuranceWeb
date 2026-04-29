using ServiceDesk.API.Models;
using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.Domain;

public class Claim
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string Title { get; set; } = default!;
    [MaxLength(2000)]
    public string Description { get; set; } = default!;
    public ClaimStatus Status { get; set; } = ClaimStatus.New;
    public ClaimPriority Priority { get; set; } = ClaimPriority.Medium;
    public int TariffId { get; set; }
    public Tariff Tariff { get; set; } = default!;
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = default!;
    public string AuthorId { get; set; } = default!;
    public ApplicationUser Author { get; set; } = default!;
    public string? AssigneeId { get; set; }
    public ApplicationUser? Assignee { get; set; }
    public Policy? Policy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}