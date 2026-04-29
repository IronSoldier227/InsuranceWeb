using ServiceDesk.API.DTOs.Vehicles;

namespace ServiceDesk.API.Services;

public interface IVehicleService
{
    Task<IEnumerable<VehicleResponse>> GetAllAsync(string userId);

    Task<VehicleResponse> CreateAsync(CreateVehicleRequest request, string userId);
}