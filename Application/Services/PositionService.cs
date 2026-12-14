using System.Net;
using Application.DTOs;
using Application.Filters;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Models;

namespace Application.Servers;

public class PositionService(IPositionRepository positionRepository) : IPositionServer
{
    private const string NotFoundMessage = "Position not found.";

    public async Task<PagedResponse<GetPositionDto>> GetPositionsAsync(
        PositionFilter filter,
        CancellationToken cancellationToken)
    {
        var (positions, totalRecords) = await positionRepository.GetPositionsAsync(filter, cancellationToken);
        var data = positions.Select(ToDto).ToList();
        return new PagedResponse<GetPositionDto>(
            data, filter.PageNumber, filter.PageSize, totalRecords, "Positions retrieved.");
    }

    public async Task<ApiResponse<GetPositionDto>> GetPositionAsync(int id, CancellationToken cancellationToken)
    {
        var position = await positionRepository.GetPositionAsync(id, cancellationToken);
        return position is null
            ? ApiResponse<GetPositionDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage)
            : ApiResponse<GetPositionDto>.Ok(ToDto(position), "Position retrieved.");
    }

    public async Task<ApiResponse<GetPositionDto>> AddPositionAsync(
        CreatePositionDto dto,
        CancellationToken cancellationToken)
    {
        var position = new Position
        {
            Title = dto.Title,
            MinSalary = dto.MinSalary,
            MaxSalary = dto.MaxSalary
        };

        var isAdded = await positionRepository.AddPositionAsync(position, cancellationToken);
        return isAdded
            ? ApiResponse<GetPositionDto>.Created(ToDto(position), "Position created.")
            : ApiResponse<GetPositionDto>.Fail(HttpStatusCode.BadRequest, "Position was not created.");
    }

    public async Task<ApiResponse<GetPositionDto>> UpdatePositionAsync(
        int id,
        UpdatePositionDto dto,
        CancellationToken cancellationToken)
    {
        var position = await positionRepository.GetPositionAsync(id, cancellationToken);
        if (position is null)
        {
            return ApiResponse<GetPositionDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
        }

        position.Title = dto.Title;
        position.MinSalary = dto.MinSalary;
        position.MaxSalary = dto.MaxSalary;

        var isUpdated = await positionRepository.UpdatePositionAsync(position, cancellationToken);
        return isUpdated
            ? ApiResponse<GetPositionDto>.Ok(ToDto(position), "Position updated.")
            : ApiResponse<GetPositionDto>.Fail(HttpStatusCode.BadRequest, "Position was not updated.");
    }

    public async Task<ApiResponse<bool>> DeletePositionAsync(int id, CancellationToken cancellationToken)
    {
        var isDeleted = await positionRepository.DeletePositionAsync(id, cancellationToken);
        return isDeleted
            ? ApiResponse<bool>.Ok(true, "Position deleted.")
            : ApiResponse<bool>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
    }

    private static GetPositionDto ToDto(Position position)
    {
        return new GetPositionDto
        {
            Id = position.Id,
            Title = position.Title,
            MinSalary = position.MinSalary,
            MaxSalary = position.MaxSalary
        };
    }
}
