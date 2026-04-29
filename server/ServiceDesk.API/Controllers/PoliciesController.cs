using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.DTOs.Policies;

namespace ServiceDesk.API.Controllers;

[ApiController]
[Route("api/policies")]
[Produces("application/json")]
public class PoliciesController : ControllerBase
{
    private readonly IPolicyService _policyService;

    public PoliciesController(IPolicyService policyService) => _policyService = policyService;

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<PolicyResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PolicyResponse>>> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found");
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Customer";
        return Ok(await _policyService.GetAllAsync(userId, role));
    }

    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(PolicyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PolicyResponse>> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found");
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Customer";
        return Ok(await _policyService.GetByIdAsync(id, userId, role));
    }
}
