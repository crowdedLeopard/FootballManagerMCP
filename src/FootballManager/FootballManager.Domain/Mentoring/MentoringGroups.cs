namespace FootballManager.Domain.Mentoring;

/// <summary>The user's first-team mentoring groups.</summary>
public class MentoringGroups
{
    /// <summary>The most players a group can hold.</summary>
    public int? MaxGroupSize { get; set; }

    public List<MentoringGroup> Groups { get; set; } = [];
}

public class MentoringGroup
{
    /// <summary>The group's number in the game (1, 2, ...).</summary>
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public List<MentoringMember> Members { get; set; } = [];
}

public class MentoringMember
{
    public int? PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }

    /// <summary>His standing in the squad hierarchy, e.g. "Team Leader", "Highly Influential Player", "Others".</summary>
    public string? Influence { get; set; }

    /// <summary>The game's mentoring effect value for him in the group (0 for the senior members seen so far, 1-3 for the
    /// younger ones it influences).</summary>
    public int? MentoringEffect { get; set; }

    public string? SocialGroup { get; set; }
    public string? Personality { get; set; }
    public int? Leadership { get; set; }
}
