using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Vehicles;

namespace ServiceDesk.API.Application.Mapping;

public static class VehicleMapping
{
    public static VehicleResponse ToResponse(Vehicle vehicle) => new(
        vehicle.Id,
        vehicle.Make,
        vehicle.Model,
        vehicle.Year,
        vehicle.PlateNumber,
        vehicle.VinNumber,
        vehicle.EnginePower,
        vehicle.Color
    );
}