using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Application.Mapping;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Vehicles;
using ServiceDesk.API.Exceptions;

namespace ServiceDesk.API.Services;

public class VehicleService : IVehicleService
{
    private readonly AppDbContext _db;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(AppDbContext db, ILogger<VehicleService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<VehicleResponse>> GetAllAsync(string userId)
    {
        var vehicles = await _db.Vehicles
            .Where(v => v.OwnerId == userId)
            .OrderBy(v => v.Make)
            .ToListAsync();

        return vehicles.Select(VehicleMapping.ToResponse);
    }

    public async Task<VehicleResponse> CreateAsync(CreateVehicleRequest request, string userId)
    {
        var vinExists = await _db.Vehicles.AnyAsync(v => v.VinNumber == request.VinNumber);
        if (vinExists)
            throw new BusinessException("Автомобиль с таким VIN-номером уже зарегистрирован в системе");

        var plateExists = await _db.Vehicles.AnyAsync(v => v.PlateNumber == request.PlateNumber);
        if (plateExists)
            throw new BusinessException("Автомобиль с таким госномером уже зарегистрирован в системе");

        var vehicle = new Vehicle
        {
            OwnerId = userId,
            Make = request.Make,
            Model = request.Model,
            Year = request.Year,
            VinNumber = request.VinNumber,
            EnginePower = request.EnginePower,
            Color = request.Color,
            PlateNumber = request.PlateNumber
        };

        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Автомобиль {Vin} добавлен пользователем {UserId}", vehicle.VinNumber, userId);
        return VehicleMapping.ToResponse(vehicle);
    }
}