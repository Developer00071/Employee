using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class AssignRoleDto
{
    [Required]
    public string Role { get; set; } = null!;
}
