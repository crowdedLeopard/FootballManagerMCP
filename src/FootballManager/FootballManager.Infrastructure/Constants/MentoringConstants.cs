namespace FootballManager.Infrastructure.Constants;

// The user's mentoring groups, on the user's team (from the user's manager, with the user's manager and team as
// contexts). Each group is a MentoringGroup record: its number, name, size and limit, and its players.
internal static class MentoringConstants
{
    public const string Groups = "Team.MentoringGroups";
    public const string Id = GameConstants.UniqueId;
    public const string Name = GameConstants.Name;
    public const string Count = "Count";
    public const string MaxSize = "MaxValue";

    public static readonly string[] GroupProperties = [Id, Name, Count, MaxSize];

    public static string Players(int index) => $"{Groups}[{index}].Players";

    // A change goes as the game's group editor sends it: the group's whole new member list, on the group.
    public const string EditEvent = "EventFmxEditMentoringGroup";
    public const string MemberContext = "P";

    public static string Group(int groupId) => $"{Groups}[{Id}={groupId}]";

    public static string SquadPlayer(int playerId) => $"{TacticConstants.SquadPath}[{Id}={playerId}]";

    // On a group's player.
    public const string Age = "Age";
    public const string Influence = "HierarchyInfluenceCategoryString";
    public const string Effect = "MentoringEffect";
    public const string SocialGroup = "SocialGroupString";
    public const string Personality = "Personality";
    public const string Leadership = "AttributeLeadership.PropertyValue";

    public static readonly string[] PlayerProperties = [Id, Name, Age, Influence, Effect, SocialGroup, Personality, Leadership];
}
