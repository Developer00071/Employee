using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

/// <summary>No role or employee fields on purpose: users must not choose them.</summary>
public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
