using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceDesk.API.Data;
using ServiceDesk.API.Models;

namespace ServiceDesk.API.Tests;

internal sealed class TestIdentityHost : IAsyncDisposable
{
    private readonly ServiceProvider _provider;

    public TestIdentityHost()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        _provider = services.BuildServiceProvider();
    }

    public AppDbContext DbContext => _provider.GetRequiredService<AppDbContext>();
    public UserManager<ApplicationUser> UserManager => _provider.GetRequiredService<UserManager<ApplicationUser>>();
    public RoleManager<IdentityRole> RoleManager => _provider.GetRequiredService<RoleManager<IdentityRole>>();

    public async Task SeedRolesAsync(params string[] roles)
    {
        foreach (var role in roles)
        {
            if (!await RoleManager.RoleExistsAsync(role))
            {
                await RoleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public async Task<ApplicationUser> CreateUserAsync(string id, string email, string displayName, string password, params string[] roles)
    {
        var user = new ApplicationUser
        {
            Id = id,
            UserName = email,
            Email = email,
            DisplayName = displayName,
        };

        var createResult = await UserManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(error => error.Description)));
        }

        if (roles.Length > 0)
        {
            await SeedRolesAsync(roles);
            var roleResult = await UserManager.AddToRolesAsync(user, roles);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(error => error.Description)));
            }
        }

        return user;
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();
    }
}
