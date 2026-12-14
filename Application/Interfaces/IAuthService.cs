using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<GetUserDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken);
    Task<ApiResponse<GetUserDto>> GetUserAsync(string userId, CancellationToken cancellationToken);
}
