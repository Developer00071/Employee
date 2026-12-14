using Application.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Auth;

public static class IdentitySeeder
{
    // Creates missing roles and the first Admin (from configuration). Safe to run on every startup.
    public static async Task SeedIdentityAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeeder));

        try
        {
            await SeedRolesAsync(provider.GetRequiredService<RoleManager<IdentityRole>>(), logger);
            await SeedAdminAsync(provider, logger);
        }
        catch (Exception exception)
        {
            // Most often the database is not migrated yet; the API still starts.
            logger.LogError(exception, "Identity seeding failed. Did you run 'dotnet ef database update'?");
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
    {
        foreach (var role in Roles.All)
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (result.Succeeded)
            {
                logger.LogInformation("Role {Role} created.", role);
            }
            else
            {
                logger.LogError("Role {Role} was not created: {Errors}", role, Describe(result));
            }
        }
    }

    private static async Task SeedAdminAsync(IServiceProvider provider, ILogger logger)
    {
        var settings = provider.GetRequiredService<IConfiguration>()
            .GetSection(SeedAdminSettings.SectionName)
            .Get<SeedAdminSettings>();

        if (settings is null || string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogWarning("SeedAdmin settings are missing; the first Admin was not created.");
            return;
        }

        var userManager = provider.GetRequiredService<UserManager<AppUser>>();
        var admin = await userManager.FindByEmailAsync(settings.Email);

        if (admin is null)
        {
            admin = new AppUser
            {
                UserName = settings.Email,
                Email = settings.Email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(admin, settings.Password);
            if (!createResult.Succeeded)
            {
                logger.LogError("Seed Admin was not created: {Errors}", Describe(createResult));
                return;
            }

            logger.LogInformation("Seed Admin {Email} created.", settings.Email);
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);
            if (!roleResult.Succeeded)
            {
                logger.LogError("Admin role was not assigned: {Errors}", Describe(roleResult));
            }
        }
    }

    private static string Describe(IdentityResult result)
    {
        return string.Join("; ", result.Errors.Select(error => error.Description));
    }
}
