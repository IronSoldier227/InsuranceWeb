using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.DTOs.Tariffs;

public record CreateTariffRequest(
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(500)] string Description,
    [Required, Range(0.01, 999999.99)] decimal Price
);