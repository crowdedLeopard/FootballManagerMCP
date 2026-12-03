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

/// <summary>A change to one group's members: who was in it, who is to be, and, once applied, whether the game shows it.</summary>
public class MentoringGroupChange
{
    public bool Applied { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<MentoringPlayer> MembersFrom { get; set; } = [];
    public List<MentoringPlayer> MembersTo { get; set; } = [];
    public List<MentoringPlayer> Added { get; set; } = [];
    public List<MentoringPlayer> Removed { get; set; } = [];

    /// <summary>Once applied: whether the group read back afterwards holds exactly the new members.</summary>
    public bool? Done { get; set; }

    public List<string> Notes { get; set; } = [];
}

public class MentoringPlayer
{
    public int PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
