using Microsoft.AspNetCore.Identity;
using ServiceDesk.API.DTOs.Users;
using ServiceDesk.API.Models;

namespace ServiceDesk.API.Application.Mapping;

public static class UserMapping
{
    public static async Task<UserResponse> ToResponseAsync(
        ApplicationUser user,
        UserManager<ApplicationUser> userManager)
    {
        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Customer";

        return new UserResponse(user.Id, user.DisplayName, user.Email!, role);
    }
}