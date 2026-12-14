using System.Net;
using Application.Constants;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Infrastructure.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IJwtTokenService jwtTokenService,
    ILogger<AuthService> logger) : IAuthService
{
    // One message for "no such email" and "wrong password" so attackers can't find valid emails.
    private const string InvalidCredentialsMessage = "Invalid email or password.";
    private const string LockedOutMessage = "Account is locked. Try again later.";
    private const string NotAllowedMessage = "Sign-in is not allowed for this account.";
    private const string UserNotFoundMessage = "User not found.";

    public async Task<ApiResponse<GetUserDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        // Identity hashes the password itself; never hash manually.
        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToList();
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.BadRequest, "Registration failed.", errors);
        }

        // The role is always the default one; it is never read from the request.
        var roleResult = await userManager.AddToRoleAsync(user, Roles.Default);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            var errors = roleResult.Errors.Select(error => error.Description).ToList();
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.InternalServerError, "Registration failed.", errors);
        }

        logger.LogInformation("User {UserId} registered.", user.Id);
        return ApiResponse<GetUserDto>.Created(ToDto(user), "User registered.");
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null)
        {
            return ApiResponse<LoginResponseDto>.Fail(HttpStatusCode.Unauthorized, InvalidCredentialsMessage);
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            logger.LogWarning("User {UserId} is locked out.", user.Id);
            return ApiResponse<LoginResponseDto>.Fail(HttpStatusCode.Forbidden, LockedOutMessage);
        }

        if (result.IsNotAllowed)
        {
            return ApiResponse<LoginResponseDto>.Fail(HttpStatusCode.Forbidden, NotAllowedMessage);
        }

        if (!result.Succeeded)
        {
            return ApiResponse<LoginResponseDto>.Fail(HttpStatusCode.Unauthorized, InvalidCredentialsMessage);
        }

        // Roles are copied into the token now, so a role change needs a new login.
        var roles = await userManager.GetRolesAsync(user);
        var token = jwtTokenService.CreateToken(user.Id, user.UserName!, user.Email!, user.EmployeeId, roles);

        logger.LogInformation("User {UserId} logged in.", user.Id);
        return ApiResponse<LoginResponseDto>.Ok(token, "Login successful.");
    }

    public async Task<ApiResponse<GetUserDto>> GetUserAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByIdAsync(userId);
        return user is null
            ? ApiResponse<GetUserDto>.Fail(HttpStatusCode.NotFound, UserNotFoundMessage)
            : ApiResponse<GetUserDto>.Ok(ToDto(user), "User retrieved.");
    }

    internal static GetUserDto ToDto(AppUser user)
    {
        return new GetUserDto
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            EmployeeId = user.EmployeeId
        };
    }
}
