using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Claims;
using ServiceDesk.API.Services;

namespace ServiceDesk.API.Controllers;

[ApiController]
[Route("api/claims")]
[Authorize]
[Produces("application/json")]
public class ClaimsController : ControllerBase
{
    private readonly IClaimService _claimService;

    public ClaimsController(IClaimService claimService) => _claimService = claimService;

    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ClaimResponse>> Create([FromBody] CreateClaimRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found in token");

        var result = await _claimService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClaimResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<ClaimResponse>>> GetAll(
        [FromQuery] bool? unassignedOnly = null,
        [FromQuery] bool? assignedToMe = null,
        [FromQuery] string? status = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found");
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Customer";

        var statusEnum = string.IsNullOrEmpty(status)
            ? (ClaimStatus?)null
            : Enum.TryParse<ClaimStatus>(status, true, out var parsed) ? parsed : null;

        return Ok(await _claimService.GetAllAsync(userId, role, unassignedOnly, assignedToMe, statusEnum));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found in token");
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Customer";

        return Ok(await _claimService.GetByIdAsync(id, userId, role));
    }

    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClaimResponse>> AssignToMe(int id)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(await _claimService.AssignToMeAsync(id, managerId));
    }

    [HttpPost("{id:int}/status")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!Enum.TryParse<ClaimStatus>(request.Status, true, out var status))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad Request",
                Detail = $"Invalid status value: {request.Status}",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(await _claimService.ChangeStatusAsync(id, status, managerId));
    }

    [HttpPost("{id:int}/pay")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClaimResponse>> Pay(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(await _claimService.PayAsync(id, userId));
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(ClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClaimResponse>> Reject(int id, [FromBody] RejectRequest request)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reason = request.Reason?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(reason))
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad Request",
                Detail = "Reject reason is required and must not be blank.",
                Instance = HttpContext.Request.Path
            });

        return Ok(await _claimService.RejectAsync(id, reason, managerId));
    }
}