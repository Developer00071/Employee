using Domain.Enums;

namespace Application.Filters;

public class LeaveRequestFilter : PaginationFilter
{
    public int? EmployeeId { get; set; }
    public LeaveStatusEnum? Status { get; set; }
    public LeaveTypeEnum? LeaveType { get; set; }

    /// <summary>Leave requests that end on or after this date.</summary>
    public DateTime? From { get; set; }

    /// <summary>Leave requests that start on or before this date.</summary>
    public DateTime? To { get; set; }
}
