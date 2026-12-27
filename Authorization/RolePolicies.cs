namespace ERunningChart.Api.Authorization;

public static class RolePolicies
{
    public const string SuperAdmin = "RequireSuperAdmin";
    public const string Admin = "RequireAdmin";
    public const string UserLevel1 = "RequireUserLevel1";
    public const string UserLevel2 = "RequireUserLevel2";
    public const string Viewer = "RequireViewer";

    public static IReadOnlyDictionary<string, string> Descriptions { get; } =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [RoleNames.SuperAdmin] = "Highest-level access",
            [RoleNames.Admin] = "Administrative access",
            [RoleNames.UserLevel1] = "Level 1 access",
            [RoleNames.UserLevel2] = "Level 2 access",
            [RoleNames.Viewer] = "Read-only access"
        };
}
