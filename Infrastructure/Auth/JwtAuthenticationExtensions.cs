using System.Net;
using System.Security.Claims;
using System.Text;
using Application.Interfaces;
using Application.Responses;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth;

public static class JwtAuthenticationExtensions
{
    private const string UnauthorizedMessage = "Authentication is required.";
    private const string ForbiddenMessage = "You do not have permission to perform this action.";

    // Must be called after AddIdentity: it replaces Identity's cookie scheme as the default.
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Issuer), "Jwt:Issuer is required.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "Jwt:Audience is required.")
            .Validate(s => Encoding.UTF8.GetByteCount(s.Key) >= JwtSettings.MinKeyLength,
                $"Jwt:Key must be at least {JwtSettings.MinKeyLength} bytes. Set it in User Secrets.")
            .Validate(s => s.ExpireMinutes > 0, "Jwt:ExpireMinutes must be positive.")
            .ValidateOnStart();

        services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((bearerOptions, jwtOptions) =>
            {
                var settings = jwtOptions.Value;
                bearerOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                bearerOptions.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        await WriteErrorAsync(context.Response, HttpStatusCode.Unauthorized, UnauthorizedMessage);
                    },
                    OnForbidden = context =>
                        WriteErrorAsync(context.Response, HttpStatusCode.Forbidden, ForbiddenMessage)
                };
            });

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }

    // Keeps 401/403 in the same ApiResponse format as the rest of the API.
    private static Task WriteErrorAsync(HttpResponse response, HttpStatusCode statusCode, string message)
    {
        var body = ApiResponse<object>.Fail(statusCode, message);
        response.StatusCode = body.StatusCode;
        return response.WriteAsJsonAsync(body);
    }
}
