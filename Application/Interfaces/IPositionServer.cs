using Application.DTOs;
using Application.Filters;
using Application.Responses;

namespace Application.Interfaces;

public interface IPositionServer
{
    Task<PagedResponse<GetPositionDto>> GetPositionsAsync(PositionFilter filter, CancellationToken cancellationToken);
    Task<ApiResponse<GetPositionDto>> GetPositionAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<GetPositionDto>> AddPositionAsync(CreatePositionDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetPositionDto>> UpdatePositionAsync(int id, UpdatePositionDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> DeletePositionAsync(int id, CancellationToken cancellationToken);
}
