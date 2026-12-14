using System.Net;
using Application.Constants;
using Application.DTOs;
using Application.Extensions;
using Application.Filters;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Enums;
using Domain.Models;

namespace Application.Servers;

public class LeaveRequestService(
    ILeaveRequestRepository leaveRequestRepository,
    ICurrentUserService currentUser) : ILeaveRequestServer
{
    private const string NotFoundMessage = "Leave request not found.";
    private const string ForbiddenMessage = "You can access only your own leave requests.";
    private const string NotLinkedMessage = "Your account is not linked to an employee.";
    private const string OnlyPendingMessage = "Only pending leave requests can be changed.";
    private const string EmployeeIdRequiredMessage = "EmployeeId is required.";
    private const string InvalidStatusMessage = "Unknown leave status.";

    // Admin and HrManager work with all requests; an employee only with their own.
    private bool IsStaff => currentUser.IsInRole(Roles.Admin) || currentUser.IsInRole(Roles.HrManager);

    public async Task<PagedResponse<GetLeaveRequestDto>> GetLeaveRequestsAsync(
        LeaveRequestFilter filter,
        CancellationToken cancellationToken)
    {
        if (!IsStaff)
        {
            if (currentUser.EmployeeId is null)
            {
                return new PagedResponse<GetLeaveRequestDto>([], filter.PageNumber, filter.PageSize, 0, NotLinkedMessage);
            }

            // Ignore whatever EmployeeId the client sent.
            filter.EmployeeId = currentUser.EmployeeId;
        }

        var (leaveRequests, totalRecords) =
            await leaveRequestRepository.GetLeaveRequestsAsync(filter, cancellationToken);
        var data = leaveRequests.Select(ToDto).ToList();
        return new PagedResponse<GetLeaveRequestDto>(
            data, filter.PageNumber, filter.PageSize, totalRecords, "Leave requests retrieved.");
    }

    public async Task<ApiResponse<GetLeaveRequestDto>> GetLeaveRequestAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetLeaveRequestAsync(id, cancellationToken);
        if (leaveRequest is null)
        {
            return ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
        }

        return CanAccess(leaveRequest)
            ? ApiResponse<GetLeaveRequestDto>.Ok(ToDto(leaveRequest), "Leave request retrieved.")
            : ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.Forbidden, ForbiddenMessage);
    }

    public async Task<ApiResponse<GetLeaveRequestDto>> AddLeaveRequestAsync(
        CreateLeaveRequestDto dto,
        CancellationToken cancellationToken)
    {
        int employeeId;
        if (IsStaff)
        {
            if (dto.EmployeeId is null)
            {
                return ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.BadRequest, EmployeeIdRequiredMessage);
            }

            employeeId = dto.EmployeeId.Value;
        }
        else
        {
            if (currentUser.EmployeeId is null)
            {
                return ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.Forbidden, NotLinkedMessage);
            }

            employeeId = currentUser.EmployeeId.Value;
        }

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employeeId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate.ToUtc(),
            EndDate = dto.EndDate.ToUtc(),
            Reason = dto.Reason,
            Status = LeaveStatusEnum.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var isAdded = await leaveRequestRepository.AddLeaveRequestAsync(leaveRequest, cancellationToken);
        return isAdded
            ? ApiResponse<GetLeaveRequestDto>.Created(ToDto(leaveRequest), "Leave request created.")
            : ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.BadRequest, "Leave request was not created.");
    }

    public async Task<ApiResponse<GetLeaveRequestDto>> UpdateLeaveRequestAsync(
        int id,
        UpdateLeaveRequestDto dto,
        CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetLeaveRequestAsync(id, cancellationToken);
        var error = CheckCanModify(leaveRequest);
        if (error is not null)
        {
            return ApiResponse<GetLeaveRequestDto>.Fail(error.Value.StatusCode, error.Value.Message);
        }

        leaveRequest!.LeaveType = dto.LeaveType;
        leaveRequest.StartDate = dto.StartDate.ToUtc();
        leaveRequest.EndDate = dto.EndDate.ToUtc();
        leaveRequest.Reason = dto.Reason;

        var isUpdated = await leaveRequestRepository.UpdateLeaveRequestAsync(leaveRequest, cancellationToken);
        return isUpdated
            ? ApiResponse<GetLeaveRequestDto>.Ok(ToDto(leaveRequest), "Leave request updated.")
            : ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.BadRequest, "Leave request was not updated.");
    }

    // Access is checked by the ApproveLeave policy on the endpoint.
    public async Task<ApiResponse<GetLeaveRequestDto>> ChangeLeaveRequestStatusAsync(
        int id,
        ChangeLeaveStatusDto dto,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(dto.Status))
        {
            return ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.BadRequest, InvalidStatusMessage);
        }

        var leaveRequest = await leaveRequestRepository.GetLeaveRequestAsync(id, cancellationToken);
        if (leaveRequest is null)
        {
            return ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
        }

        leaveRequest.Status = dto.Status;

        var isUpdated = await leaveRequestRepository.UpdateLeaveRequestAsync(leaveRequest, cancellationToken);
        return isUpdated
            ? ApiResponse<GetLeaveRequestDto>.Ok(ToDto(leaveRequest), "Leave request status changed.")
            : ApiResponse<GetLeaveRequestDto>.Fail(HttpStatusCode.BadRequest, "Leave request status was not changed.");
    }

    public async Task<ApiResponse<bool>> DeleteLeaveRequestAsync(int id, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetLeaveRequestAsync(id, cancellationToken);
        var error = CheckCanModify(leaveRequest);
        if (error is not null)
        {
            return ApiResponse<bool>.Fail(error.Value.StatusCode, error.Value.Message);
        }

        var isDeleted = await leaveRequestRepository.DeleteLeaveRequestAsync(id, cancellationToken);
        return isDeleted
            ? ApiResponse<bool>.Ok(true, "Leave request deleted.")
            : ApiResponse<bool>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
    }

    private bool CanAccess(LeaveRequest leaveRequest)
    {
        return IsStaff || leaveRequest.EmployeeId == currentUser.EmployeeId;
    }

    // Staff can change any request; an employee only their own and only while it is Pending.
    private (HttpStatusCode StatusCode, string Message)? CheckCanModify(LeaveRequest? leaveRequest)
    {
        if (leaveRequest is null)
        {
            return (HttpStatusCode.NotFound, NotFoundMessage);
        }

        if (!CanAccess(leaveRequest))
        {
            return (HttpStatusCode.Forbidden, ForbiddenMessage);
        }

        if (!IsStaff && leaveRequest.Status != LeaveStatusEnum.Pending)
        {
            return (HttpStatusCode.BadRequest, OnlyPendingMessage);
        }

        return null;
    }

    private static GetLeaveRequestDto ToDto(LeaveRequest leaveRequest)
    {
        return new GetLeaveRequestDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Status = leaveRequest.Status,
            Reason = leaveRequest.Reason,
            CreatedAt = leaveRequest.CreatedAt
        };
    }
}
