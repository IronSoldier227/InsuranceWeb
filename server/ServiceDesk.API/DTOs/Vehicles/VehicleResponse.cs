namespace ServiceDesk.API.DTOs.Vehicles;

public record VehicleResponse(
    int Id,
    string Make,
    string Model,
    int Year,
    string PlateNumber,
    string VinNumber,
    int EnginePower,
    string Color
);