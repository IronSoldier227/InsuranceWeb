using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.AuditLogs;
using ServiceDesk.API.DTOs.Claims;
using ServiceDesk.API.DTOs.Notifications;
using ServiceDesk.API.Models;
using ServiceDesk.API.Exceptions;
using ServiceDesk.API.Services;
using Xunit;

namespace ServiceDesk.API.Tests;

public class ClaimServiceTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly ClaimService _claimService;
    private readonly FakeAuditLogService _auditLogService;
    private readonly FakeNotificationService _notificationService;

    public ClaimServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _auditLogService = new FakeAuditLogService();
        _notificationService = new FakeNotificationService();
        _claimService = new ClaimService(_dbContext, NullLogger<ClaimService>.Instance, _auditLogService, _notificationService);
    }

    [Fact]
    public async Task AssignToMeAsync_SetsAssigneeAndCreatesNotification()
    {
        var author = new ApplicationUser { Id = "author", Email = "author@test.ru", UserName = "author@test.ru", DisplayName = "Автор" };
        var manager = new ApplicationUser { Id = "manager", Email = "manager@test.ru", UserName = "manager@test.ru", DisplayName = "Менеджер" };
        var tariff = new Tariff { Id = 1, Name = "Базовый", Description = "Тестовый тариф", Price = 100m, IsActive = true };
        var vehicle = new Vehicle { Id = 1, OwnerId = author.Id, Owner = author, Make = "Toyota", Model = "Corolla", Year = 2024, PlateNumber = "A111AA", VinNumber = "VIN111", EnginePower = 100, Color = "Black" };
        var claim = new Claim { Id = 1, Title = "Заявка", Description = "Тестовая заявка", Status = ClaimStatus.New, Priority = ClaimPriority.Medium, TariffId = tariff.Id, Tariff = tariff, VehicleId = vehicle.Id, Vehicle = vehicle, AuthorId = author.Id, Author = author, CreatedAt = DateTimeOffset.UtcNow };

        _dbContext.AddRange(author, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var result = await _claimService.AssignToMeAsync(claim.Id, manager.Id);

        Assert.Equal(ClaimStatus.UnderReview.ToString(), result.Status);
        Assert.Equal(manager.Id, result.Assignee?.Id);
        Assert.Contains(_notificationService.Notifications, n => n.Title.Contains("рассмотрении") && n.Reference?.EndsWith($"/claims/{claim.Id}") == true);
    }

    [Fact]
    public async Task ChangeStatusAsync_ApprovesClaimAndCreatesNotification()
    {
        var author = new ApplicationUser { Id = "author", Email = "author@test.ru", UserName = "author@test.ru", DisplayName = "Автор" };
        var manager = new ApplicationUser { Id = "manager", Email = "manager@test.ru", UserName = "manager@test.ru", DisplayName = "Менеджер" };
        var tariff = new Tariff { Id = 1, Name = "Базовый", Description = "Тестовый тариф", Price = 100m, IsActive = true };
        var vehicle = new Vehicle { Id = 1, OwnerId = author.Id, Owner = author, Make = "Toyota", Model = "Corolla", Year = 2024, PlateNumber = "A111AA", VinNumber = "VIN111", EnginePower = 100, Color = "Black" };
        var claim = new Claim { Id = 1, Title = "Заявка", Description = "Тестовая заявка", Status = ClaimStatus.UnderReview, Priority = ClaimPriority.Medium, TariffId = tariff.Id, Tariff = tariff, VehicleId = vehicle.Id, Vehicle = vehicle, AuthorId = author.Id, Author = author, AssigneeId = manager.Id, Assignee = manager, CreatedAt = DateTimeOffset.UtcNow };

        _dbContext.AddRange(author, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var result = await _claimService.ChangeStatusAsync(claim.Id, ClaimStatus.Approved, manager.Id);

        Assert.Equal(ClaimStatus.Approved.ToString(), result.Status);
        Assert.Contains(_notificationService.Notifications, n => n.Title.Contains("подтверждена") && n.Message.Contains("Toyota") && n.Message.Contains("Базовый"));
    }

    [Fact]
    public async Task RejectAsync_SetsRejectedStatusAndCreatesNotification()
    {
        var author = new ApplicationUser { Id = "author", Email = "author@test.ru", UserName = "author@test.ru", DisplayName = "Автор" };
        var manager = new ApplicationUser { Id = "manager", Email = "manager@test.ru", UserName = "manager@test.ru", DisplayName = "Менеджер" };
        var tariff = new Tariff { Id = 1, Name = "Базовый", Description = "Тестовый тариф", Price = 100m, IsActive = true };
        var vehicle = new Vehicle { Id = 1, OwnerId = author.Id, Owner = author, Make = "Toyota", Model = "Corolla", Year = 2024, PlateNumber = "A111AA", VinNumber = "VIN111", EnginePower = 100, Color = "Black" };
        var claim = new Claim { Id = 1, Title = "Заявка", Description = "Тестовая заявка", Status = ClaimStatus.UnderReview, Priority = ClaimPriority.Medium, TariffId = tariff.Id, Tariff = tariff, VehicleId = vehicle.Id, Vehicle = vehicle, AuthorId = author.Id, Author = author, AssigneeId = manager.Id, Assignee = manager, CreatedAt = DateTimeOffset.UtcNow };

        _dbContext.AddRange(author, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var result = await _claimService.RejectAsync(claim.Id, "Нет данных", manager.Id);

        Assert.Equal(ClaimStatus.Rejected.ToString(), result.Status);
        Assert.Contains(_notificationService.Notifications, n => n.Title.Contains("отклонена") && n.Message.Contains("Нет данных"));
    }

    [Fact]
    public async Task GetAllAsync_ForCustomerReturnsOnlyOwnClaims()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var otherCustomer = CreateUser("customer-2", "other@test.ru", "Другой клиент");
        var tariff = CreateTariff();
        var customerVehicle = CreateVehicle(1, customer);
        var otherVehicle = CreateVehicle(2, otherCustomer, "B222BB", "VIN222");
        var ownClaim = CreateClaim(1, customer, tariff, customerVehicle);
        var otherClaim = CreateClaim(2, otherCustomer, tariff, otherVehicle);

        _dbContext.AddRange(customer, otherCustomer, tariff, customerVehicle, otherVehicle, ownClaim, otherClaim);
        await _dbContext.SaveChangesAsync();

        var result = (await _claimService.GetAllAsync(customer.Id, "Customer")).ToArray();

        Assert.Single(result);
        Assert.Equal(ownClaim.Id, result[0].Id);
    }

    [Fact]
    public async Task GetAllAsync_ForManagerAppliesAssignmentAndStatusFilters()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var manager = CreateUser("manager-1", "manager@test.ru", "Менеджер");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, customer);
        var newUnassigned = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.New);
        var approvedUnassigned = CreateClaim(2, customer, tariff, vehicle, ClaimStatus.Approved);
        var assignedToManager = CreateClaim(3, customer, tariff, vehicle, ClaimStatus.UnderReview, manager);

        _dbContext.AddRange(customer, manager, tariff, vehicle, newUnassigned, approvedUnassigned, assignedToManager);
        await _dbContext.SaveChangesAsync();

        var result = (await _claimService.GetAllAsync(
            manager.Id,
            "Manager",
            unassignedOnly: true,
            status: ClaimStatus.New)).ToArray();

        Assert.Single(result);
        Assert.Equal(newUnassigned.Id, result[0].Id);
    }

    [Fact]
    public async Task CreateAsync_RejectsVehicleOwnedByAnotherCustomer()
    {
        var owner = CreateUser("owner-1", "owner@test.ru", "Владелец");
        var requester = CreateUser("requester-1", "requester@test.ru", "Заявитель");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, owner);

        _dbContext.AddRange(owner, requester, tariff, vehicle);
        await _dbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _claimService.CreateAsync(new CreateClaimRequest
            {
                TariffId = tariff.Id,
                VehicleId = vehicle.Id,
                Priority = "High",
            }, requester.Id));

        Assert.Contains("Автомобиль не найден", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateActiveClaimForSameTariffAndVehicle()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, customer);
        var existingClaim = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.New);

        _dbContext.AddRange(customer, tariff, vehicle, existingClaim);
        await _dbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _claimService.CreateAsync(new CreateClaimRequest
            {
                TariffId = tariff.Id,
                VehicleId = vehicle.Id,
                Priority = "Medium",
            }, customer.Id));

        Assert.Contains("уже есть активная заявка", ex.Message);
    }

    [Fact]
    public async Task AssignToMeAsync_RejectsClaimAssignedToAnotherManager()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var firstManager = CreateUser("manager-1", "manager1@test.ru", "Менеджер 1");
        var secondManager = CreateUser("manager-2", "manager2@test.ru", "Менеджер 2");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, customer);
        var claim = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.UnderReview, firstManager);

        _dbContext.AddRange(customer, firstManager, secondManager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _claimService.AssignToMeAsync(claim.Id, secondManager.Id));

        Assert.Contains("уже назначена на другого менеджера", ex.Message);
    }

    [Fact]
    public async Task ChangeStatusAsync_RejectsInvalidStatusTransition()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var manager = CreateUser("manager-1", "manager@test.ru", "Менеджер");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, customer);
        var claim = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.New, manager);

        _dbContext.AddRange(customer, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _claimService.ChangeStatusAsync(claim.Id, ClaimStatus.Approved, manager.Id));

        Assert.Contains("Недопустимый переход", ex.Message);
    }

    [Fact]
    public async Task PayAsync_ApprovedClaimCreatesPolicyAndSetsIssuedStatus()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var manager = CreateUser("manager-1", "manager@test.ru", "Менеджер");
        var tariff = CreateTariff(price: 1000m);
        var vehicle = CreateVehicle(1, customer, enginePower: 130);
        var claim = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.Approved, manager);

        _dbContext.AddRange(customer, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var result = await _claimService.PayAsync(claim.Id, customer.Id);
        var policy = await _dbContext.Policies.SingleAsync();

        Assert.Equal(ClaimStatus.Issued.ToString(), result.Status);
        Assert.Equal(claim.Id, policy.ClaimId);
        Assert.Equal(1400m, policy.Price);
        Assert.True(policy.IsActive);
        Assert.StartsWith("POL-000001-", policy.PolicyNumber);
    }

    [Fact]
    public async Task PayAsync_RejectsPaymentByAnotherCustomer()
    {
        var customer = CreateUser("customer-1", "customer@test.ru", "Клиент");
        var otherCustomer = CreateUser("customer-2", "other@test.ru", "Другой клиент");
        var manager = CreateUser("manager-1", "manager@test.ru", "Менеджер");
        var tariff = CreateTariff();
        var vehicle = CreateVehicle(1, customer);
        var claim = CreateClaim(1, customer, tariff, vehicle, ClaimStatus.Approved, manager);

        _dbContext.AddRange(customer, otherCustomer, manager, tariff, vehicle, claim);
        await _dbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _claimService.PayAsync(claim.Id, otherCustomer.Id));

        Assert.Contains("Доступ запрещён", ex.Message);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    private class FakeAuditLogService : IAuditLogService
    {
        public Task<IEnumerable<AuditLogResponse>> GetAllAsync() => Task.FromResult(Enumerable.Empty<AuditLogResponse>());

        public Task CreateAsync(string actorId, string actorRole, string action, string subject, int? entityId, string details)
        {
            return Task.CompletedTask;
        }
    }

    private class FakeNotificationService : INotificationService
    {
        public List<Notification> Notifications { get; } = new();

        public Task<IEnumerable<NotificationResponse>> GetAllAsync(string userId)
        {
            return Task.FromResult(Notifications
                .Where(n => n.UserId == userId)
                .Select(n => new NotificationResponse
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Reference = n.Reference,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                })
                .AsEnumerable());
        }

        public Task<NotificationResponse> MarkAsReadAsync(int id, string userId)
        {
            var notification = Notifications.Single(n => n.Id == id && n.UserId == userId);
            notification.IsRead = true;
            return Task.FromResult(new NotificationResponse
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                Reference = notification.Reference,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
            });
        }

        public Task CreateAsync(string userId, string title, string message, string? reference = null)
        {
            Notifications.Add(new Notification
            {
                Id = Notifications.Count + 1,
                UserId = userId,
                Title = title,
                Message = message,
                Reference = reference,
                IsRead = false,
                CreatedAt = DateTimeOffset.UtcNow,
            });
            return Task.CompletedTask;
        }
    }

    private static ApplicationUser CreateUser(string id, string email, string displayName) => new()
    {
        Id = id,
        Email = email,
        UserName = email,
        DisplayName = displayName,
    };

    private static Tariff CreateTariff(int id = 1, decimal price = 100m) => new()
    {
        Id = id,
        Name = "Базовый",
        Description = "Тестовый тариф",
        Price = price,
        IsActive = true,
    };

    private static Vehicle CreateVehicle(
        int id,
        ApplicationUser owner,
        string plateNumber = "A111AA",
        string vinNumber = "VIN111",
        int enginePower = 100) => new()
    {
        Id = id,
        OwnerId = owner.Id,
        Owner = owner,
        Make = "Toyota",
        Model = "Corolla",
        Year = 2024,
        PlateNumber = plateNumber,
        VinNumber = vinNumber,
        EnginePower = enginePower,
        Color = "Black",
    };

    private static Claim CreateClaim(
        int id,
        ApplicationUser author,
        Tariff tariff,
        Vehicle vehicle,
        ClaimStatus status = ClaimStatus.New,
        ApplicationUser? assignee = null) => new()
    {
        Id = id,
        Title = $"Заявка {id}",
        Description = "Тестовая заявка",
        Status = status,
        Priority = ClaimPriority.Medium,
        TariffId = tariff.Id,
        Tariff = tariff,
        VehicleId = vehicle.Id,
        Vehicle = vehicle,
        AuthorId = author.Id,
        Author = author,
        AssigneeId = assignee?.Id,
        Assignee = assignee,
        CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-id),
    };
}
