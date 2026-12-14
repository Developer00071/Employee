namespace Infrastructure.Auth;

public static class IdentityRules
{
    public const int RequiredPasswordLength = 8;
    public const int RequiredUniquePasswordChars = 1;
    public const int MaxFailedAccessAttempts = 5;
    public const int LockoutMinutes = 15;
}
