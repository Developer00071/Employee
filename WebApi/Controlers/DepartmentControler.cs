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
[Authorize]
public class DepartmentController(IDepartmentServer departmentServer) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GetDepartmentDto>>> GetDepartments(
        [FromQuery] DepartmentFilter filter,
        CancellationToken cancellationToken)
    {
        var response = await departmentServer.GetDepartmentsAsync(filter, cancellationToken);
        return response.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetDepartmentDto>>> GetDepartment(int id, CancellationToken cancellationToken)
    {
        var response = await departmentServer.GetDepartmentAsync(id, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPost]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<GetDepartmentDto>>> AddDepartment(
        [FromBody] CreateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var response = await departmentServer.AddDepartmentAsync(dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<GetDepartmentDto>>> UpdateDepartment(
        int id,
        [FromBody] UpdateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var response = await departmentServer.UpdateDepartmentAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteDepartment(int id, CancellationToken cancellationToken)
    {
        var response = await departmentServer.DeleteDepartmentAsync(id, cancellationToken);
        return response.ToActionResult();
    }
}
