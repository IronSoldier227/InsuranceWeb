using System.ComponentModel.DataAnnotations;
using ServiceDesk.API.Domain;

namespace ServiceDesk.API.DTOs.Claims;

public record CreateClaimRequest
{
    [Required]
    public int TariffId { get; set; }

    [Required]
    public int VehicleId { get; set; }

    [Required]
    public required string Priority { get; set; }
}