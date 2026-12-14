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
[Authorize(Roles = Roles.Staff)]
public class EmployeeController(IEmployeeServer employeeServer) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GetEmployeeDto>>> GetEmployees(
        [FromQuery] EmployeeFilter filter,
        CancellationToken cancellationToken)
    {
        var response = await employeeServer.GetEmployeesAsync(filter, cancellationToken);
        return response.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetEmployeeDto>>> GetEmployee(int id, CancellationToken cancellationToken)
    {
        var response = await employeeServer.GetEmployeeAsync(id, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<GetEmployeeDto>>> AddEmployee(
        [FromBody] CreateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var response = await employeeServer.AddEmployeeAsync(dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetEmployeeDto>>> UpdateEmployee(
        int id,
        [FromBody] UpdateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var response = await employeeServer.UpdateEmployeeAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        var response = await employeeServer.DeleteEmployeeAsync(id, cancellationToken);
        return response.ToActionResult();
    }
}
