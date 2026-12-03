namespace FootballManager.Api.Responses.Messages;

public class StaffMeetingTopicResponse
{
    public required string Name { get; set; }
    public string? Intro { get; set; }
    public List<StaffMeetingSuggestionResponse> Suggestions { get; set; } = [];
}

public class StaffMeetingSuggestionResponse
{
    public required string Text { get; set; }
    public string? Action { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsActioned { get; set; }
    public bool? IsAcknowledged { get; set; }
}
