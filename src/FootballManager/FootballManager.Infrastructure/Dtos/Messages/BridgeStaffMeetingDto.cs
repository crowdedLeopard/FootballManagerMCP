using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Messages;

/// <summary>A weekly staff meeting's advice of one kind, as the meeting screen lists it by topic.</summary>
internal sealed class BridgeStaffMeetingDto
{
    [JsonPropertyName(InboxConstants.StaffMeeting)]
    public List<BridgeStaffMeetingTopicDto>? Topics { get; set; }
}

internal sealed class BridgeStaffMeetingTopicDto
{
    [JsonPropertyName("TopicName")]
    public string? Name { get; set; }

    [JsonPropertyName("IntroString")]
    public string? Intro { get; set; }

    [JsonPropertyName("SuggestionList")]
    public List<BridgeStaffMeetingSuggestionDto>? Suggestions { get; set; }
}

internal sealed class BridgeStaffMeetingSuggestionDto
{
    [JsonPropertyName("SuggestionExplanationString")]
    public string? Text { get; set; }

    [JsonPropertyName("ActionString")]
    public string? Action { get; set; }

    [JsonPropertyName("IsSuggestionActioned")]
    public bool? IsActioned { get; set; }

    [JsonPropertyName("IsSuggestionAcknowledged")]
    public bool? IsAcknowledged { get; set; }
}
