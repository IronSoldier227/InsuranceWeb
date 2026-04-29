using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Application.Mapping;
using ServiceDesk.API.Data;
using ServiceDesk.API.DTOs.Policies;
using ServiceDesk.API.Exceptions;
using ServiceDesk.API.Domain;

namespace ServiceDesk.API.Application.Services;

public class PolicyService : IPolicyService
{
    private readonly AppDbContext _db;

    public PolicyService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PolicyResponse>> GetAllAsync(string userId, string role)
    {
        var query = _db.Policies
            .Include(p => p.Claim)
            .ThenInclude(c => c.Tariff)
            .Include(p => p.Claim)
            .ThenInclude(c => c.Vehicle)
            .AsQueryable();

        if (role == "Customer")
        {
            query = query.Where(p => p.Claim.AuthorId == userId);
        }

        var policies = await query.OrderByDescending(p => p.IssuedAt).ToListAsync();
        return policies.Select(PolicyMapping.ToResponse);
    }

    public async Task<PolicyResponse> GetByIdAsync(int id, string userId, string role)
    {
        var policy = await _db.Policies
            .Include(p => p.Claim)
            .ThenInclude(c => c.Tariff)
            .Include(p => p.Claim)
            .ThenInclude(c => c.Vehicle)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null) throw new BusinessException("Полис не найден");
        if (role == "Customer" && policy.Claim.AuthorId != userId)
            throw new BusinessException("Доступ запрещён");

        return PolicyMapping.ToResponse(policy);
    }
}
