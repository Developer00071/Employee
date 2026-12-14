using System.Net;
using Application.Constants;
using Application.DTOs;
using Application.Filters;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Responses;
using Infrastructure.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class UserService(
    UserManager<AppUser> userManager,
    IEmployeeRepository employeeRepository,
    ILogger<UserService> logger) : IUserService
{
    private const string UserNotFoundMessage = "User not found.";
    private const string EmployeeNotFoundMessage = "Employee not found.";
    private const string EmployeeAlreadyLinkedMessage = "This employee is already linked to another user.";
    private const string UnknownRoleMessage = "Unknown role.";

    public async Task<PagedResponse<GetUserDto>> GetUsersAsync(UserFilter filter, CancellationToken cancellationToken)
    {
        var query = userManager.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            query = query.Where(u => u.Email != null && EF.Functions.ILike(u.Email, $"%{filter.Email.Trim()}%"));
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderBy(u => u.Email)
            .ThenBy(u => u.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        var data = users.Select(AuthService.ToDto).ToList();
        return new PagedResponse<GetUserDto>(data, filter.PageNumber, filter.PageSize, totalRecords, "Users retrieved.");
    }

    public async Task<ApiResponse<bool>> AssignRoleAsync(
        string userId,
        AssignRoleDto dto,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!Roles.All.Contains(dto.Role))
        {
            return ApiResponse<bool>.Fail(
                HttpStatusCode.BadRequest, UnknownRoleMessage, [$"Allowed roles: {string.Join(", ", Roles.All)}"]);
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return ApiResponse<bool>.Fail(HttpStatusCode.NotFound, UserNotFoundMessage);
        }

        if (await userManager.IsInRoleAsync(user, dto.Role))
        {
            return ApiResponse<bool>.Ok(true, "User already has this role.");
        }

        var result = await userManager.AddToRoleAsync(user, dto.Role);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToList();
            return ApiResponse<bool>.Fail(HttpStatusCode.BadRequest, "Role was not assigned.", errors);
        }

        logger.LogInformation("Role {Role} assigned to user {UserId}.", dto.Role, userId);
        return ApiResponse<bool>.Ok(true, "Role assigned. The user must log in again to get a new token.");
    }

    public async Task<ApiResponse<GetUserDto>> LinkEmployeeAsync(
        string userId,
        LinkEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.NotFound, UserNotFoundMessage);
        }

        var employee = await employeeRepository.GetEmployeeAsync(dto.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.NotFound, EmployeeNotFoundMessage);
        }

        var isLinkedElsewhere = await userManager.Users
            .AnyAsync(u => u.EmployeeId == dto.EmployeeId && u.Id != userId, cancellationToken);
        if (isLinkedElsewhere)
        {
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.Conflict, EmployeeAlreadyLinkedMessage);
        }

        user.EmployeeId = dto.EmployeeId;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToList();
            return ApiResponse<GetUserDto>.Fail(HttpStatusCode.BadRequest, "Employee was not linked.", errors);
        }

        logger.LogInformation("User {UserId} linked to employee {EmployeeId}.", userId, dto.EmployeeId);
        return ApiResponse<GetUserDto>.Ok(
            AuthService.ToDto(user), "Employee linked. The user must log in again to get a new token.");
    }
}
