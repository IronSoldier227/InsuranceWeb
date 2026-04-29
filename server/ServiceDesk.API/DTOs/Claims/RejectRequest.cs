using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.DTOs.Claims;

public record RejectRequest
{
    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = default!;
}