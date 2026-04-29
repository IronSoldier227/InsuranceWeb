using System.ComponentModel.DataAnnotations;
using ServiceDesk.API.Domain;

namespace ServiceDesk.API.DTOs.Claims;

public record ChangeStatusRequest
{
    [Required]
    public ClaimStatus Status { get; set; }
}