using Application.DTOs;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    LoginResponseDto CreateToken(string userId, string userName, string email, int? employeeId, IEnumerable<string> roles);
}
