namespace Application.DTOs;

public class UpdatePositionDto
{
    public string Title { get; set; } = null!;
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }
}
