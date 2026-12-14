using Application.Constants;
using Application.DTOs;
using Application.Filters;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Extensions;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GetUserDto>>> GetUsers(
        [FromQuery] UserFilter filter,
        CancellationToken cancellationToken)
    {
        var response = await userService.GetUsersAsync(filter, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPost("{id}/roles")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignRole(
        string id,
        [FromBody] AssignRoleDto dto,
        CancellationToken cancellationToken)
    {
        var response = await userService.AssignRoleAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id}/employee")]
    public async Task<ActionResult<ApiResponse<GetUserDto>>> LinkEmployee(
        string id,
        [FromBody] LinkEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var response = await userService.LinkEmployeeAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }
}
