using Application.DTOs;
using Application.Filters;
using Application.Responses;

namespace Application.Interfaces;

public interface ILeaveRequestServer
{
    Task<PagedResponse<GetLeaveRequestDto>> GetLeaveRequestsAsync(LeaveRequestFilter filter, CancellationToken cancellationToken);
    Task<ApiResponse<GetLeaveRequestDto>> GetLeaveRequestAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<GetLeaveRequestDto>> AddLeaveRequestAsync(CreateLeaveRequestDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetLeaveRequestDto>> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetLeaveRequestDto>> ChangeLeaveRequestStatusAsync(int id, ChangeLeaveStatusDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> DeleteLeaveRequestAsync(int id, CancellationToken cancellationToken);
}
