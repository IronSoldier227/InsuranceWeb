using ServiceDesk.API.Domain;

namespace ServiceDesk.API.DTOs.Claims;

public record ClaimResponse(
    int Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    DateTimeOffset CreatedAt,
    int TariffId,
    string TariffName,
    int VehicleId,
    string VehicleMake,
    string VehicleModel,
    string VehiclePlate,
    decimal Price,
    UserBriefResponse Author,
    UserBriefResponse? Assignee
);