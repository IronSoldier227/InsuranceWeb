using ServiceDesk.API.DTOs.Users;

namespace ServiceDesk.API.Services;

public interface IUserAdminService
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task ChangeRoleAsync(string userId, string role);
}