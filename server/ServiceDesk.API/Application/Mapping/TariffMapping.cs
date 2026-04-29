using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Tariffs;

namespace ServiceDesk.API.Application.Mapping;

public static class TariffMapping
{
    public static TariffResponse ToResponse(this Tariff tariff) =>
        new(tariff.Id, tariff.Name, tariff.Description, tariff.Price, tariff.IsActive);
}