namespace Application.Interfaces;

/// <summary>The user of the current HTTP request, read from the JWT claims.</summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    int? EmployeeId { get; }
    bool IsInRole(string role);
}
