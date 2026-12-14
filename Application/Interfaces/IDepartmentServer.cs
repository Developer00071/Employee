using Application.DTOs;
using Application.Filters;
using Application.Responses;

namespace Application.Interfaces;

public interface IDepartmentServer
{
    Task<PagedResponse<GetDepartmentDto>> GetDepartmentsAsync(DepartmentFilter filter, CancellationToken cancellationToken);
    Task<ApiResponse<GetDepartmentDto>> GetDepartmentAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<GetDepartmentDto>> AddDepartmentAsync(CreateDepartmentDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetDepartmentDto>> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> DeleteDepartmentAsync(int id, CancellationToken cancellationToken);
}
