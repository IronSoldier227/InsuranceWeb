using Microsoft.Extensions.Logging.Abstractions;
using ServiceDesk.API.Exceptions;
using ServiceDesk.API.Services;
using Xunit;

namespace ServiceDesk.API.Tests;

public sealed class UserAdminServiceTests : IAsyncLifetime
{
    private readonly TestIdentityHost _identity = new();
    private readonly TestAuditLogService _auditLog = new();
    private UserAdminService _service = default!;

    public async Task InitializeAsync()
    {
        await _identity.SeedRolesAsync("Customer", "Manager", "Admin");
        _service = new UserAdminService(
            _identity.UserManager,
            NullLogger<UserAdminService>.Instance,
            _auditLog);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsUsersExceptAdmins()
    {
        await _identity.CreateUserAsync("customer-1", "customer@test.ru", "Клиент", "Pass123", "Customer");
        await _identity.CreateUserAsync("manager-1", "manager@test.ru", "Менеджер", "Pass123", "Manager");
        await _identity.CreateUserAsync("admin-1", "admin@test.ru", "Админ", "Pass123", "Admin");

        var users = (await _service.GetAllAsync()).ToArray();

        Assert.Equal(2, users.Length);
        Assert.Contains(users, user => user.Email == "customer@test.ru" && user.Role == "Customer");
        Assert.Contains(users, user => user.Email == "manager@test.ru" && user.Role == "Manager");
        Assert.DoesNotContain(users, user => user.Email == "admin@test.ru");
    }

    [Fact]
    public async Task ChangeRoleAsync_ReplacesExistingRoleAndWritesAudit()
    {
        var user = await _identity.CreateUserAsync("customer-1", "customer@test.ru", "Клиент", "Pass123", "Customer");

        await _service.ChangeRoleAsync(user.Id, "Manager");

        var roles = await _identity.UserManager.GetRolesAsync(user);
        Assert.DoesNotContain("Customer", roles);
        Assert.Contains("Manager", roles);
        Assert.Contains(_auditLog.Entries, entry =>
            entry.Action == "Изменена роль пользователя" &&
            entry.Details.Contains(user.Id) &&
            entry.Details.Contains("Manager"));
    }

    [Fact]
    public async Task ChangeRoleAsync_RejectsInvalidRole()
    {
        var user = await _identity.CreateUserAsync("customer-1", "customer@test.ru", "Клиент", "Pass123", "Customer");

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _service.ChangeRoleAsync(user.Id, "Admin"));

        Assert.Contains("Недопустимая роль", ex.Message);
    }

    [Fact]
    public async Task ChangeRoleAsync_UnknownUserThrowsBusinessException()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _service.ChangeRoleAsync("missing-user", "Manager"));

        Assert.Contains("Пользователь не найден", ex.Message);
    }

    public async Task DisposeAsync()
    {
        await _identity.DisposeAsync();
    }
}
