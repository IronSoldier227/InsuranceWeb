namespace ServiceDesk.API.DTOs.Policies;

public record PolicyResponse(
    int Id,
    string PolicyNumber,
    int ClaimId,
    int TariffId,
    string TariffName,
    int VehicleId,
    string VehicleMake,
    string VehicleModel,
    string VehiclePlate,
    decimal Price,
    bool IsActive,
    DateTimeOffset IssuedAt,
    DateTimeOffset ValidUntil
);
