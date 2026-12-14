using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class LinkEmployeeDto
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }
}
