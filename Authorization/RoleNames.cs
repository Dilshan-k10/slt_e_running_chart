namespace slt_e_running_chart.Authorization;

/// <summary>
/// Defines the application role names used for role-based access control.
/// </summary>
public static class RoleNames
{
    public const string SuperAdmin = "SUPER_ADMIN";
    public const string Admin = "ADMIN";
    public const string UserLevel1 = "USERLEVEL1";
    public const string UserLevel2 = "USERLEVEL2";
    public const string Viewer = "VIEWER";

    /// <summary>
    /// All supported application roles.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        SuperAdmin,
        Admin,
        UserLevel1,
        UserLevel2,
        Viewer
    ];
}
