using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Application.Mapping;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Claims;
using ServiceDesk.API.Exceptions;

namespace ServiceDesk.API.Services;

public class ClaimService : IClaimService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ClaimService> _logger;
    private readonly IAuditLogService _auditLog;
    private readonly INotificationService _notificationService;

    public ClaimService(AppDbContext db, ILogger<ClaimService> logger, IAuditLogService auditLog, INotificationService notificationService)
    {
        _db = db;
        _logger = logger;
        _auditLog = auditLog;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<ClaimResponse>> GetAllAsync(string userId, string role, bool? unassignedOnly = null, bool? assignedToMe = null, ClaimStatus? status = null)
    {
        _logger.LogInformation("=== GetAllAsync DEBUG === Role={Role}, UserId={UserId}, Unassigned={Unassigned}, AssignedToMe={Assigned}, Status={Status}",
    role, userId, unassignedOnly, assignedToMe, status);
        var query = _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .Include(c => c.Author)
            .Include(c => c.Assignee)
            .AsQueryable();

        if (role == "Customer")
        {
            query = query.Where(c => c.AuthorId == userId);
        }
        else if (role == "Manager")
        {
            if (unassignedOnly == true)
                query = query.Where(c => c.AssigneeId == null);
            if (assignedToMe == true)
                query = query.Where(c => c.AssigneeId == userId);
            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);
        }

        var claims = await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return claims.Select(ClaimMapping.ToResponse);
    }

    public async Task<ClaimResponse> GetByIdAsync(int id, string userId, string role)
    {
        var claim = await _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .Include(c => c.Author)
            .Include(c => c.Assignee)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null) throw new BusinessException("Заявка не найдена");
        if (role == "Customer" && claim.AuthorId != userId) throw new BusinessException("Доступ запрещён");

        return ClaimMapping.ToResponse(claim);
    }

    public async Task<ClaimResponse> CreateAsync(CreateClaimRequest request, string authorId)
    {
        var tariff = await _db.Tariffs.FirstOrDefaultAsync(t => t.Id == request.TariffId && t.IsActive);
        if (tariff == null) throw new BusinessException("Тариф не найден или неактивен");

        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == request.VehicleId && v.OwnerId == authorId);
        if (vehicle == null) throw new BusinessException("Автомобиль не найден или не принадлежит вам");

        var blockingStatuses = new[] { ClaimStatus.New, ClaimStatus.UnderReview, ClaimStatus.Approved, ClaimStatus.Issued };
        var existing = await _db.Claims.AnyAsync(c =>
            c.TariffId == request.TariffId && c.VehicleId == request.VehicleId &&
            c.AuthorId == authorId && blockingStatuses.Contains(c.Status));

        if (existing) throw new BusinessException("У вас уже есть активная заявка на этот тариф и автомобиль.");

        if (!Enum.TryParse<ClaimPriority>(request.Priority, true, out var priority))
            throw new BusinessException("Неверный приоритет.");

        var claim = new Claim
        {
            Title = $"Заявка на {tariff.Name}",
            Description = $"Автомобиль: {vehicle.Make} {vehicle.Model}, госномер {vehicle.PlateNumber}",
            Priority = priority,
            Status = ClaimStatus.New,
            TariffId = request.TariffId,
            VehicleId = request.VehicleId,
            AuthorId = authorId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Claims.Add(claim);
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync(authorId, "Customer", "Создана заявка", "Claim", claim.Id,
            $"Тариф: {tariff.Name}; Авто: {vehicle.Make} {vehicle.Model} {vehicle.PlateNumber}");

        var created = await _db.Claims
            .Include(c => c.Tariff).Include(c => c.Vehicle).Include(c => c.Author).Include(c => c.Assignee)
            .FirstAsync(c => c.Id == claim.Id);

        _logger.LogInformation("Заявка {ClaimId} создана пользователем {UserId}", claim.Id, authorId);
        return ClaimMapping.ToResponse(created);
    }

    public async Task<ClaimResponse> AssignToMeAsync(int id, string managerId)
    {
        var claim = await _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) throw new BusinessException("Заявка не найдена");

        if (claim.AssigneeId == managerId)
            throw new BusinessException("Заявка уже назначена на вас");
        if (claim.AssigneeId != null)
            throw new BusinessException("Заявка уже назначена на другого менеджера");

        claim.AssigneeId = managerId;
        claim.Status = ClaimStatus.UnderReview;
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync(managerId, "Manager", "Принял заявку в работу", "Claim", id, "Заявка взята в работу");
        await _notificationService.CreateAsync(claim.AuthorId, "Ваша заявка находится на рассмотрении", $"Заявка №{id} на тариф {claim.Tariff.Name} для автомобиля" +
            $" {claim.Vehicle.Make} {claim.Vehicle.Model} {claim.Vehicle.PlateNumber} принята менеджером в работу.", $"/claims/{id}");
        _logger.LogInformation("Менеджер {ManagerId} взял заявку {ClaimId}", managerId, id);
        return await GetByIdAsync(id, managerId, "Manager");
    }

    public async Task<ClaimResponse> ChangeStatusAsync(int id, ClaimStatus newStatus, string managerId)
    {
        var claim = await _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null) throw new BusinessException("Заявка не найдена");
        if (claim.AssigneeId != managerId) throw new BusinessException("Доступ запрещён");
        if (claim.Status == newStatus) throw new BusinessException("Статус уже установлен");

        var allowed = claim.Status switch
        {
            ClaimStatus.UnderReview => new[] { ClaimStatus.Approved },
            _ => Array.Empty<ClaimStatus>()
        };

        if (!allowed.Contains(newStatus))
            throw new BusinessException($"Недопустимый переход статуса из {claim.Status} в {newStatus}");

        claim.Status = newStatus;
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync(managerId, "Manager", "Подтверждена заявка", "Claim", id, $"Статус изменён на {newStatus}");
        await _notificationService.CreateAsync(
            claim.AuthorId,
            "Ваша заявка подтверждена",
            $"Ваша заявка №{id} на тариф {claim.Tariff.Name} для автомобиля {claim.Vehicle.Make} {claim.Vehicle.Model} {claim.Vehicle.PlateNumber} подтверждена.",
            $"/claims/{id}"
        );
        _logger.LogInformation("Менеджер {ManagerId} сменил статус заявки {ClaimId} на {Status}", managerId, id, newStatus);
        return await GetByIdAsync(id, managerId, "Manager");
    }

    public async Task<ClaimResponse> PayAsync(int id, string customerId)
    {
        var claim = await _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .Include(c => c.Author)
            .Include(c => c.Assignee)
            .Include(c => c.Policy)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null) throw new BusinessException("Заявка не найдена");
        if (claim.AuthorId != customerId) throw new BusinessException("Доступ запрещён");
        if (claim.Status == ClaimStatus.Issued) throw new BusinessException("Полис уже оформлен");
        if (claim.Status != ClaimStatus.Approved) throw new BusinessException("Только подтверждённую заявку можно оплатить");
        if (claim.Policy != null) throw new BusinessException("Полис уже создан");

        var issuedAt = DateTimeOffset.UtcNow;
        var policy = new Policy
        {
            ClaimId = claim.Id,
            PolicyNumber = $"POL-{claim.Id:D6}-{issuedAt:yyyyMMddHHmmss}",
            Price = ClaimPriceCalculator.CalculatePrice(claim.Tariff.Price, claim.Vehicle.EnginePower),
            IsActive = true,
            IssuedAt = issuedAt,
            ValidUntil = issuedAt.AddYears(1)
        };

        _db.Policies.Add(policy);
        claim.Status = ClaimStatus.Issued;
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync(customerId, "Customer", "Оплачен полис", "Claim", id, $"Полис {policy.PolicyNumber} оформлен");
        _logger.LogInformation("Пользователь {CustomerId} оплатил заявку {ClaimId} и полис оформлен", customerId, id);
        return await GetByIdAsync(id, customerId, "Customer");
    }

    public async Task<ClaimResponse> RejectAsync(int id, string reason, string managerId)
    {
        var claim = await _db.Claims
            .Include(c => c.Tariff)
            .Include(c => c.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) throw new BusinessException("Заявка не найдена");
        if (claim.AssigneeId != managerId) throw new BusinessException("Доступ запрещён");

        if (claim.Status is ClaimStatus.Rejected or ClaimStatus.Issued)
            throw new BusinessException("Заявка уже имеет финальный статус");

        claim.Status = ClaimStatus.Rejected;
        claim.Description += $"\n[Причина отклонения]: {reason}"; 
        await _db.SaveChangesAsync();

        await _auditLog.CreateAsync(managerId, "Manager", "Отклонена заявка", "Claim", id, $"Причина: {reason}");
        await _notificationService.CreateAsync(claim.AuthorId, "Ваша заявка отклонена", $"Ваша заявка №{id} на тариф {claim.Tariff.Name}" +
            $" для автомобиля {claim.Vehicle.Make} {claim.Vehicle.Model} {claim.Vehicle.PlateNumber} отклонена. Причина: {reason}", $"/claims/{id}");
        _logger.LogInformation("Менеджер {ManagerId} отклонил заявку {ClaimId}. Причина: {Reason}", managerId, id, reason);
        return await GetByIdAsync(id, managerId, "Manager");
    }
}
