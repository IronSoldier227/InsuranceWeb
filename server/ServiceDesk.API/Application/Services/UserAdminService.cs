using Microsoft.AspNetCore.Identity;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.DTOs.Users;
using ServiceDesk.API.Exceptions;
using ServiceDesk.API.Models;

namespace ServiceDesk.API.Services;

public class UserAdminService : IUserAdminService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UserAdminService> _logger;
    private readonly IAuditLogService _auditLog;
    private readonly string[] _validRoles = { "Customer", "Manager" };

    public UserAdminService(
        UserManager<ApplicationUser> userManager,
        ILogger<UserAdminService> logger,
        IAuditLogService auditLog)
    {
        _userManager = userManager;
        _logger = logger;
        _auditLog = auditLog;
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users =  _userManager.Users.ToList();
        var result = new List<UserResponse>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Customer";

            if (role == "Admin") continue;

            result.Add(new UserResponse(user.Id, user.DisplayName, user.Email!, role));
        }

        return result.AsReadOnly();
    }

    public async Task ChangeRoleAsync(string userId, string role)
    {
        if (!_validRoles.Contains(role))
            throw new BusinessException($"Недопустимая роль: {role}");

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new BusinessException("Пользователь не найден");

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                var errors = string.Join("; ", removeResult.Errors.Select(e => e.Description));
                throw new BusinessException($"Не удалось удалить текущие роли: {errors}");
            }
        }

        var addResult = await _userManager.AddToRoleAsync(user, role);
        if (!addResult.Succeeded)
        {
            var errors = string.Join("; ", addResult.Errors.Select(e => e.Description));
            throw new BusinessException($"Не удалось назначить новую роль: {errors}");
        }

        await _auditLog.CreateAsync("system", "Admin", "Изменена роль пользователя", "User", null, $"Пользователь {user.DisplayName} ({user.Id}) получил роль {role}");
        _logger.LogInformation("Роль пользователя {UserId} изменена на {Role}", userId, role);
    }
}