using ServiceDesk.API.Models;

namespace ServiceDesk.API.Application.Services;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user, string role);
}
