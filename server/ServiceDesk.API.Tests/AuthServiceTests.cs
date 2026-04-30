using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.DTOs.Auth;
using ServiceDesk.API.Exceptions;
using Xunit;

namespace ServiceDesk.API.Tests;

public sealed class AuthServiceTests : IAsyncLifetime
{
    private readonly TestIdentityHost _identity = new();
    private AuthService _service = default!;

    public async Task InitializeAsync()
    {
        await _identity.SeedRolesAsync("Customer", "Manager", "Admin");
        _service = new AuthService(
            _identity.UserManager,
            new TokenService(CreateJwtConfiguration()),
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task RegisterAsync_CreatesCustomerUserAndReturnsToken()
    {
        var result = await _service.RegisterAsync(new RegisterRequest("new@test.ru", "Pass123", "Новый клиент"));

        var user = await _identity.UserManager.FindByEmailAsync("new@test.ru");
        var roles = await _identity.UserManager.GetRolesAsync(user!);

        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.NotNull(user);
        Assert.Contains("Customer", roles);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmailThrowsBusinessException()
    {
        await _identity.CreateUserAsync("user-1", "dup@test.ru", "Клиент", "Pass123", "Customer");

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RegisterAsync(new RegisterRequest("dup@test.ru", "Pass123", "Дубликат")));

        Assert.Contains("уже существует", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_WrongPasswordThrowsUnauthorizedException()
    {
        await _identity.CreateUserAsync("user-1", "login@test.ru", "Клиент", "Pass123", "Customer");

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginRequest("login@test.ru", "Wrong123")));

        Assert.Contains("Неверный email или пароль", ex.Message);
    }

    [Fact]
    public async Task GetMeAsync_ReturnsUserRole()
    {
        var user = await _identity.CreateUserAsync("manager-1", "manager@test.ru", "Менеджер", "Pass123", "Manager");

        var me = await _service.GetMeAsync(user.Id);

        Assert.Equal(user.Id, me.Id);
        Assert.Equal("manager@test.ru", me.Email);
        Assert.Equal("Менеджер", me.DisplayName);
        Assert.Equal("Manager", me.Role);
    }

    public async Task DisposeAsync()
    {
        await _identity.DisposeAsync();
    }

    private static IConfiguration CreateJwtConfiguration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-secret-key-test-secret-key-123456",
                ["Jwt:Issuer"] = "ServiceDesk.Tests",
                ["Jwt:Audience"] = "ServiceDesk.Client",
                ["Jwt:ExpiresHours"] = "2",
            })
            .Build();
}
