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
public class LeaveRequestController(ILeaveRequestServer leaveRequestServer) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GetLeaveRequestDto>>> GetLeaveRequests(
        [FromQuery] LeaveRequestFilter filter,
        CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.GetLeaveRequestsAsync(filter, cancellationToken);
        return response.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetLeaveRequestDto>>> GetLeaveRequest(int id, CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.GetLeaveRequestAsync(id, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<GetLeaveRequestDto>>> AddLeaveRequest(
        [FromBody] CreateLeaveRequestDto dto,
        CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.AddLeaveRequestAsync(dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetLeaveRequestDto>>> UpdateLeaveRequest(
        int id,
        [FromBody] UpdateLeaveRequestDto dto,
        CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.UpdateLeaveRequestAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Policy = Policies.ApproveLeave)]
    public async Task<ActionResult<ApiResponse<GetLeaveRequestDto>>> ChangeLeaveRequestStatus(
        int id,
        [FromBody] ChangeLeaveStatusDto dto,
        CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.ChangeLeaveRequestStatusAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteLeaveRequest(int id, CancellationToken cancellationToken)
    {
        var response = await leaveRequestServer.DeleteLeaveRequestAsync(id, cancellationToken);
        return response.ToActionResult();
    }
}
