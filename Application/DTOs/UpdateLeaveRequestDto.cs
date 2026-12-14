using Domain.Enums;

namespace Application.DTOs;

/// <summary>Status is changed only via the approve endpoint (ChangeLeaveStatusDto).</summary>
public class UpdateLeaveRequestDto
{
    public LeaveTypeEnum LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
}
