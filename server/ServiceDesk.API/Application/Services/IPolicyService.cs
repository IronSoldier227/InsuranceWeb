using ServiceDesk.API.DTOs.Policies;

namespace ServiceDesk.API.Application.Services;

public interface IPolicyService
{
    Task<IEnumerable<PolicyResponse>> GetAllAsync(string userId, string role);
    Task<PolicyResponse> GetByIdAsync(int id, string userId, string role);
}
