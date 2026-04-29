using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.API.DTOs.Users;
using ServiceDesk.API.Services;

namespace ServiceDesk.API.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserAdminService _userAdminService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserAdminService userAdminService, ILogger<UsersController> logger)
    {
        _userAdminService = userAdminService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
    {
        var users = await _userAdminService.GetAllAsync();
        return Ok(users);
    }

    [HttpPut("{id}/role")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeRole(string id, [FromBody] UpdateUserRoleRequest request)
    {
        await _userAdminService.ChangeRoleAsync(id, request.Role);
        _logger.LogInformation("Роль пользователя {UserId} успешно изменена на {Role}", id, request.Role);
        return Ok();
    }
}