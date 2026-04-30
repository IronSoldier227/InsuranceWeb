using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Policies;

namespace ServiceDesk.API.Application.Mapping;

public static class PolicyMapping
{
    public static PolicyResponse ToResponse(Policy policy) => new(
        policy.Id,
        policy.PolicyNumber,
        policy.ClaimId,
        policy.Claim.TariffId,
        policy.Claim.Tariff.Name,
        policy.Claim.VehicleId,
        policy.Claim.Vehicle.Make,
        policy.Claim.Vehicle.Model,
        policy.Claim.Vehicle.PlateNumber,
        policy.Price,
        policy.IsActive,
        policy.IssuedAt,
        policy.ValidUntil
    );
}
