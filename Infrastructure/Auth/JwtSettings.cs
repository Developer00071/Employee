namespace Infrastructure.Auth;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    // HMAC-SHA256 needs a key of at least 256 bits (32 bytes).
    public const int MinKeyLength = 32;

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpireMinutes { get; set; }
}
