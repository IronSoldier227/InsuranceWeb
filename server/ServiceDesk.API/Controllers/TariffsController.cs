using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.API.DTOs.Tariffs;
using ServiceDesk.API.Services;
using System.Security.Claims;

namespace ServiceDesk.API.Controllers;

[ApiController]
[Route("api/tariffs")]
[Produces("application/json")]
public class TariffsController : ControllerBase
{
    private readonly ITariffService _tariffService;

    public TariffsController(ITariffService tariffService) => _tariffService = tariffService;

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<TariffResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TariffResponse>>> GetAll([FromQuery] bool includeInactive = false)
    {
        var role = User.FindFirstValue("role") ?? "Customer";
        return Ok(await _tariffService.GetAllAsync(includeInactive, role));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(TariffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TariffResponse>> Create([FromBody] CreateTariffRequest request)
    {
        return Ok(await _tariffService.CreateAsync(request));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(TariffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TariffResponse>> Update(int id, [FromBody] UpdateTariffRequest request)
    {
        return Ok(await _tariffService.UpdateAsync(id, request));
    }

    [HttpPatch("{id:int}/active")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(TariffResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TariffResponse>> SetActive(int id, [FromBody] SetActiveTariffRequest request)
    {
        return Ok(await _tariffService.SetActiveAsync(id, request));
    }
}