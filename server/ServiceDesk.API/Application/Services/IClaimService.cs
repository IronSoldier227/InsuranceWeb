using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Claims;

namespace ServiceDesk.API.Services;

public interface IClaimService
{
    Task<IEnumerable<ClaimResponse>> GetAllAsync(string userId, string role, bool? unassignedOnly = null, bool? assignedToMe = null, ClaimStatus? status = null);
    Task<ClaimResponse> GetByIdAsync(int id, string userId, string role);
    Task<ClaimResponse> CreateAsync(CreateClaimRequest request, string authorId);

    Task<ClaimResponse> AssignToMeAsync(int id, string managerId);
    Task<ClaimResponse> ChangeStatusAsync(int id, ClaimStatus newStatus, string managerId);
    Task<ClaimResponse> RejectAsync(int id, string reason, string managerId);
    Task<ClaimResponse> PayAsync(int id, string customerId);
}