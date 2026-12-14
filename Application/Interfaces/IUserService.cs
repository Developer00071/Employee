using Application.DTOs;
using Application.Filters;
using Application.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<PagedResponse<GetUserDto>> GetUsersAsync(UserFilter filter, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> AssignRoleAsync(string userId, AssignRoleDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetUserDto>> LinkEmployeeAsync(string userId, LinkEmployeeDto dto, CancellationToken cancellationToken);
}
