using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.API.DTOs.Vehicles;
using ServiceDesk.API.Services;
using System.Security.Claims;

namespace ServiceDesk.API.Controllers;

[ApiController]
[Route("api/vehicles")]
[Produces("application/json")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VehicleResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VehicleResponse>>> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found in token");

        var vehicles = await _vehicleService.GetAllAsync(userId);
        return Ok(vehicles);
    }

    [HttpPost]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VehicleResponse>> Create([FromBody] CreateVehicleRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID not found in token");

        var response = await _vehicleService.CreateAsync(request, userId);
        return Ok(response);
    }
}