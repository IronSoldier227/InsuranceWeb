using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Claims;
using ServiceDesk.API.Application.Services;

namespace ServiceDesk.API.Application.Mapping;

public static class ClaimMapping
{
    public static ClaimResponse ToResponse(Claim claim) => new(
    claim.Id,
    claim.Title ?? $"Заявка #{claim.Id}",
    claim.Description ?? "Без описания",
    claim.Status.ToString(),
    claim.Priority.ToString(),
    claim.CreatedAt,
    claim.TariffId,
    claim.Tariff.Name,
    claim.VehicleId,
    claim.Vehicle.Make,
    claim.Vehicle.Model,
    claim.Vehicle.PlateNumber,
    ClaimPriceCalculator.CalculatePrice(claim.Tariff.Price, claim.Vehicle.EnginePower),
    new UserBriefResponse(claim.Author.Id, claim.Author.DisplayName, claim.Author.Email!),
    claim.Assignee != null
        ? new UserBriefResponse(claim.Assignee.Id, claim.Assignee.DisplayName, claim.Assignee.Email!)
        : null
);
}