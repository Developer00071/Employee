using System.Security.Claims;
using Application.Constants;
using Application.Interfaces;

namespace WebApi.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public int? EmployeeId =>
        int.TryParse(User?.FindFirstValue(CustomClaimTypes.EmployeeId), out var employeeId) ? employeeId : null;

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
}
