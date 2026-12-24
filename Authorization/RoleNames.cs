namespace ERunningChart.Api.Authorization;

public static class RoleNames
{
    public const string SuperAdmin = "SUPER_ADMIN";
    public const string Admin = "ADMIN";
    public const string UserLevel1 = "USERLEVEL1";
    public const string UserLevel2 = "USERLEVEL2";
    public const string Viewer = "VIEWER";

    public static string? FromDatabase(string? role) => role?.Trim().ToUpperInvariant() switch
    {
        "SUPER ADMIN" => SuperAdmin,
        "ADMIN" => Admin,
        "USER LEVEL 1" => UserLevel1,
        "USER LEVEL 2" => UserLevel2,
        "VIEWER" => Viewer,
        _ => null
    };
}
