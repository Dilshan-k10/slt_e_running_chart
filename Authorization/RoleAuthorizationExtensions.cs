namespace ERunningChart.Api.Authorization;

public static class RoleAuthorizationExtensions
{
    public static IServiceCollection AddRoleAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(RolePolicies.SuperAdmin, policy =>
                policy.RequireAuthenticatedUser().RequireRole(RoleNames.SuperAdmin));
            options.AddPolicy(RolePolicies.Admin, policy =>
                policy.RequireAuthenticatedUser().RequireRole(RoleNames.Admin));
            options.AddPolicy(RolePolicies.UserLevel1, policy =>
                policy.RequireAuthenticatedUser().RequireRole(RoleNames.UserLevel1));
            options.AddPolicy(RolePolicies.UserLevel2, policy =>
                policy.RequireAuthenticatedUser().RequireRole(RoleNames.UserLevel2));
            options.AddPolicy(RolePolicies.Viewer, policy =>
                policy.RequireAuthenticatedUser().RequireRole(RoleNames.Viewer));
        });

        return services;
    }
}
