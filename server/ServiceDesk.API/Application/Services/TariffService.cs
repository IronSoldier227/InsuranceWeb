using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Application.Mapping;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Tariffs;
using ServiceDesk.API.Exceptions;

namespace ServiceDesk.API.Services;

public class TariffService : ITariffService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TariffService> _logger;
    private readonly IAuditLogService _auditLog;

    public TariffService(AppDbContext db, ILogger<TariffService> logger, IAuditLogService auditLog)
    {
        _db = db;
        _logger = logger;
        _auditLog = auditLog;
    }

    public async Task<IEnumerable<TariffResponse>> GetAllAsync(bool includeInactive, string role)
    {
        IQueryable<Tariff> query = _db.Tariffs;

        if (!includeInactive && role != "Admin")
            query = query.Where(t => t.IsActive);

        var tariffs = await query.OrderBy(t => t.Name).ToListAsync();
        return tariffs.Select(t => t.ToResponse()).ToArray();
    }

    public async Task<TariffResponse> CreateAsync(CreateTariffRequest request)
    {
        var name = (request.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessException("Имя не должно быть пустым");

        if (await _db.Tariffs.AnyAsync(t => t.Name == name))
            throw new BusinessException("Тариф с таким названием уже существует");

        var tariff = new Tariff
        {
            Name = name,
            Description = request.Description,
            Price = request.Price,
            IsActive = true 
        };

        _db.Tariffs.Add(tariff);
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync("system", "Admin", "Создан тариф", "Tariff", tariff.Id, $"{tariff.Name} ({tariff.Price})");
        _logger.LogInformation("Создан тариф: {Name} ({Price})", tariff.Name, tariff.Price);
        return tariff.ToResponse();
    }

    public async Task<TariffResponse> UpdateAsync(int id, UpdateTariffRequest request)
    {
        var tariff = await _db.Tariffs.FindAsync(id)
            ?? throw new BusinessException("Тариф не найден.");

        var name = (request.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessException("Имя не должно быть пустым");

        if (await _db.Tariffs.AnyAsync(t => t.Name == name && t.Id != id))
            throw new BusinessException("Тариф с таким названием уже существует.");

        tariff.Name = name;
        tariff.Description = request.Description;
        tariff.Price = request.Price;

        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync("system", "Admin", "Обновлён тариф", "Tariff", id, $"{tariff.Name} ({tariff.Price})");
        _logger.LogInformation("Обновлён тариф: {Id} {Name}", id, tariff.Name);
        return tariff.ToResponse();
    }

    public async Task<TariffResponse> SetActiveAsync(int id, SetActiveTariffRequest request)
    {
        var tariff = await _db.Tariffs.FindAsync(id)
            ?? throw new BusinessException("Тариф не найден.");

        tariff.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync("system", "Admin", "Изменена активность тарифа", "Tariff", id, $"IsActive={tariff.IsActive}");
        _logger.LogInformation("Тариф {Id} переведён в состояние {IsActive}", id, tariff.IsActive);
        return tariff.ToResponse();
    }
}