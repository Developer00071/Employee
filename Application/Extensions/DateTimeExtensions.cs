namespace Application.Extensions;

public static class DateTimeExtensions
{
    // PostgreSQL "timestamp with time zone" accepts only UTC values in Npgsql.
    public static DateTime ToUtc(this DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
