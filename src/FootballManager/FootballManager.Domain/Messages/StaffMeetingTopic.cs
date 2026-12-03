namespace FootballManager.Domain.Messages;

/// <summary>One topic of a weekly staff meeting's advice (e.g. "Scouting and Transfers Team Vacancies (3)").</summary>
public class StaffMeetingTopic
{
    public string Name { get; set; } = string.Empty;

    /// <summary>The topic's opening line.</summary>
    public string? Intro { get; set; }

    public List<StaffMeetingSuggestion> Suggestions { get; set; } = [];
}

/// <summary>One suggestion of a staff meeting topic, as the staff member writes it.</summary>
public class StaffMeetingSuggestion
{
    public string Text { get; set; } = string.Empty;

    /// <summary>The button the game offers for it, e.g. "Change Mentality" or "Make Offer".</summary>
    public string? Action { get; set; }

    public bool IsActioned { get; set; }
    public bool IsAcknowledged { get; set; }
}
