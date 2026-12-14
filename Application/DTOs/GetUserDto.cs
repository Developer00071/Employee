namespace Application.DTOs;

public class GetUserDto
{
    public string Id { get; set; } = null!;
    public string? Email { get; set; }
    public string? UserName { get; set; }
    public int? EmployeeId { get; set; }
}
