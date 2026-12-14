using Microsoft.OpenApi;

namespace WebApi.Extensions;

public static class SwaggerExtensions
{
    private const string BearerSchemeName = "Bearer";

    // Adds the "Authorize" button: paste the token from /api/Auth/login (without the "Bearer " prefix).
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(BearerSchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT from POST /api/Auth/login. Paste the token only."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(BearerSchemeName, document)] = []
            });
        });

        return services;
    }
}
