using Application.DTOs;
using Application.Filters;
using Application.Responses;

namespace Application.Interfaces;

public interface IEmployeeServer
{
    Task<PagedResponse<GetEmployeeDto>> GetEmployeesAsync(EmployeeFilter filter, CancellationToken cancellationToken);
    Task<ApiResponse<GetEmployeeDto>> GetEmployeeAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<GetEmployeeDto>> AddEmployeeAsync(CreateEmployeeDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetEmployeeDto>> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> DeleteEmployeeAsync(int id, CancellationToken cancellationToken);
}
