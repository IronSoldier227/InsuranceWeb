using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.DTOs.Vehicles;

public record CreateVehicleRequest
{
    [Required, MaxLength(50)]
    public string Make { get; set; } = default!;

    [Required, MaxLength(50)]
    public string Model { get; set; } = default!;

    [Range(1900, 2026)]
    public int Year { get; set; }

    [Required, MaxLength(20)]
    public string PlateNumber { get; set; } = default!;

    [Required, MaxLength(17)]
    public string VinNumber { get; set; } = default!;

    [Range(10, 1000)]
    public int EnginePower { get; set; }

    [Required, MaxLength(50)]
    public string Color { get; set; } = default!;
}