using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.DTOs.Claims;

public record ChangeStatusRequest
{
    [Required]
    public string Status { get; set; } = default!;
}