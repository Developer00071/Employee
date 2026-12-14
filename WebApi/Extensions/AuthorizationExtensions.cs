using Application.Constants;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            // Secure by default: every endpoint needs a valid token unless it has [AllowAnonymous].
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.ManageStaff, policy => policy.RequireRole(Roles.Admin, Roles.HrManager))
            .AddPolicy(Policies.ApproveLeave, policy => policy.RequireRole(Roles.Admin, Roles.HrManager));

        return services;
    }
}
