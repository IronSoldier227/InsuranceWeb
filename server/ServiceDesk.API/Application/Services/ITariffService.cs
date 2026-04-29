using ServiceDesk.API.DTOs.Tariffs;
namespace ServiceDesk.API.Services;

public interface ITariffService
{
    Task<IEnumerable<TariffResponse>> GetAllAsync(bool includeInactive, string role);
    Task<TariffResponse> CreateAsync(CreateTariffRequest request);
    Task<TariffResponse> UpdateAsync(int id, UpdateTariffRequest request);
    Task<TariffResponse> SetActiveAsync(int id, SetActiveTariffRequest request);
}