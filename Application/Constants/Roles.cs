namespace Application.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string HrManager = "HrManager";
    public const string Employee = "Employee";

    // Every new user gets this role; the role is never taken from the request.
    public const string Default = Employee;

    // In [Authorize(Roles = ...)] a comma means OR: Admin OR HrManager.
    public const string Staff = Admin + "," + HrManager;

    public static readonly IReadOnlyList<string> All = [Admin, HrManager, Employee];
}
