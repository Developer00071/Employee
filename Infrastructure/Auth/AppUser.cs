using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth;

public class AppUser : IdentityUser
{
    // Linked by an Admin (topic 4), never taken from the registration request.
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
