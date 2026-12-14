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
public class PositionController(IPositionServer positionServer) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GetPositionDto>>> GetPositions(
        [FromQuery] PositionFilter filter,
        CancellationToken cancellationToken)
    {
        var response = await positionServer.GetPositionsAsync(filter, cancellationToken);
        return response.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetPositionDto>>> GetPosition(int id, CancellationToken cancellationToken)
    {
        var response = await positionServer.GetPositionAsync(id, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPost]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<GetPositionDto>>> AddPosition(
        [FromBody] CreatePositionDto dto,
        CancellationToken cancellationToken)
    {
        var response = await positionServer.AddPositionAsync(dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<GetPositionDto>>> UpdatePosition(
        int id,
        [FromBody] UpdatePositionDto dto,
        CancellationToken cancellationToken)
    {
        var response = await positionServer.UpdatePositionAsync(id, dto, cancellationToken);
        return response.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.ManageStaff)]
    public async Task<ActionResult<ApiResponse<bool>>> DeletePosition(int id, CancellationToken cancellationToken)
    {
        var response = await positionServer.DeletePositionAsync(id, cancellationToken);
        return response.ToActionResult();
    }
}
