using Domain.Enums;

namespace Application.DTOs;

/// <summary>Status is not accepted from the client: a new request is always Pending.</summary>
public class CreateLeaveRequestDto
{
    /// <summary>Used only by Admin/HrManager. For employees it is taken from the token.</summary>
    public int? EmployeeId { get; set; }
    public LeaveTypeEnum LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
}
