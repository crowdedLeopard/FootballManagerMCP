namespace FootballManager.Infrastructure.Constants;

// The club captain and vice-captain, on the user's team, and the team's menus that change them
// (FM.GamePlugin.ActionID TeamSelectCaptain and TeamSelectViceCaptain).
internal static class CaptaincyConstants
{
    public const string Team = "Team";
    public const string CaptainId = "Team.Captain." + GameConstants.UniqueId;
    public const string CaptainName = "Team.Captain." + GameConstants.Name;
    public const string ViceCaptainId = "Team.ViceCaptain." + GameConstants.UniqueId;
    public const string ViceCaptainName = "Team.ViceCaptain." + GameConstants.Name;

    public static readonly string[] Properties = [CaptainId, CaptainName, ViceCaptainId, ViceCaptainName];

    public const uint CaptainAction = 1112887921;
    public const uint ViceCaptainAction = 859991371;

    // How the menus mark the player who holds the role, and one the game won't give it to.
    public const string Selected = "(Selected)";
    public const string Unavailable = "(Unavailable)";
}
