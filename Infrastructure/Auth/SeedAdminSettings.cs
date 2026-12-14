namespace Infrastructure.Auth;

public class SeedAdminSettings
{
    public const string SectionName = "SeedAdmin";

    public string Email { get; set; } = string.Empty;

    // Keep it in User Secrets / environment variables, never in appsettings.json.
    public string Password { get; set; } = string.Empty;
}
