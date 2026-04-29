using ServiceDesk.API.Models;
using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.API.Domain;

public class Vehicle
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = default!;
    public ApplicationUser Owner { get; set; } = default!;

    [MaxLength(50)]
    public string Make { get; set; } = default!;

    [MaxLength(50)]
    public string Model { get; set; } = default!;

    public int Year { get; set; }

    [MaxLength(17)]
    public string VinNumber { get; set; } = default!;

    public int EnginePower { get; set; }

    [MaxLength(50)]
    public string Color { get; set; } = default!;

    [MaxLength(20)]
    public string PlateNumber { get; set; } = default!;
}