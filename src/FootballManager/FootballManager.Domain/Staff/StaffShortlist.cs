namespace FootballManager.Domain.Staff;

/// <summary>A staff member's "Add To Staff Shortlist" menu, as the game offers it for him.</summary>
public class StaffShortlistMenu
{
    public string? Name { get; set; }

    /// <summary>The game offers to add him (he isn't on the staff shortlist).</summary>
    public bool CanAdd { get; set; }

    /// <summary>The game offers to remove him: he's on the staff shortlist.</summary>
    public bool IsShortlisted { get; set; }

    /// <summary>How long he can be kept on it, in the menu's order ("Indefinitely", "1 Month", ...).</summary>
    public List<string> Durations { get; set; } = [];
}

/// <summary>Staff to put on the staff shortlist, and, once applied, whether the game shows each there.</summary>
public class StaffShortlistResult
{
    public bool Applied { get; set; }
    public string Duration { get; set; } = string.Empty;
    public List<StaffShortlistEntry> Staff { get; set; } = [];
}

public class StaffShortlistEntry
{
    public int StaffId { get; set; }
    public string? Name { get; set; }

    /// <summary>"planned", "already shortlisted", "not found" (not in the staff search's results), "added", "not added".</summary>
    public string Status { get; set; } = string.Empty;

    public string? Note { get; set; }
}
