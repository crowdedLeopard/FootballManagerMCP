namespace FootballManager.Domain.Teams;

/// <summary>The user's team's club captain and vice-captain.</summary>
public class Captaincy
{
    public CaptaincyPlayer? Captain { get; set; }
    public CaptaincyPlayer? ViceCaptain { get; set; }
}

public class CaptaincyPlayer
{
    public int? PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>One of the players the game's "Change Captain" (or "Change Vice Captain") menu offers.</summary>
public class CaptaincyChoice
{
    /// <summary>The entry's place in the menu.</summary>
    public int Index { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>The event picking the entry sends.</summary>
    public int Event { get; set; }

    /// <summary>The menu marks him "(Selected)": he holds the role now.</summary>
    public bool Selected { get; set; }

    /// <summary>The menu marks him "(Unavailable)" (out on loan, say): the game won't give him the role.</summary>
    public bool Unavailable { get; set; }

    /// <summary>The game's own confirmation text for picking him, which warns about morale where it applies.</summary>
    public string? Warning { get; set; }
}

/// <summary>A change of captain or vice-captain: who holds it, who is to, and, once applied, whether the game shows it.</summary>
public class CaptaincyChange
{
    public bool Applied { get; set; }

    /// <summary>"Captain" or "ViceCaptain".</summary>
    public string Role { get; set; } = string.Empty;

    public CaptaincyPlayer? From { get; set; }
    public CaptaincyPlayer? To { get; set; }

    /// <summary>The game's confirmation text for the change (it asks the user before making it).</summary>
    public string? Warning { get; set; }

    public bool? Done { get; set; }
    public List<string> Notes { get; set; } = [];
}
