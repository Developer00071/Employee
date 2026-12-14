namespace Application.Filters;

public class EmployeeFilter : PaginationFilter
{
    /// <summary>Matches first name, last name or email.</summary>
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
    public bool? IsActive { get; set; }
}
