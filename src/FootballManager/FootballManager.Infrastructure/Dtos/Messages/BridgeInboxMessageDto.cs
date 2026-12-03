using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Messages;

/// <summary>A message of the user's inbox, as the portal lists it.</summary>
internal sealed class BridgeInboxMessageDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(InboxConstants.Date)]
    public string? Date { get; set; }

    [JsonPropertyName(InboxConstants.Time)]
    public string? Time { get; set; }

    [JsonPropertyName(InboxConstants.Sender)]
    public string? Sender { get; set; }

    [JsonPropertyName(InboxConstants.Title)]
    public string? Title { get; set; }

    [JsonPropertyName(InboxConstants.Subtitle)]
    public string? Subtitle { get; set; }

    [JsonPropertyName(InboxConstants.Body)]
    public string? Body { get; set; }

    [JsonPropertyName(InboxConstants.IsRead)]
    public bool? IsRead { get; set; }

    [JsonPropertyName(InboxConstants.IsImportant)]
    public bool? IsImportant { get; set; }

    [JsonPropertyName(InboxConstants.IsPriority)]
    public bool? IsPriority { get; set; }

    [JsonPropertyName(InboxConstants.CanReply)]
    public bool? CanReply { get; set; }

    [JsonPropertyName(InboxConstants.HasReplied)]
    public bool? HasReplied { get; set; }

    [JsonPropertyName(InboxConstants.IsForwarded)]
    public bool? IsForwarded { get; set; }

    [JsonPropertyName(InboxConstants.Source)]
    public string? Source { get; set; }

    [JsonPropertyName(InboxConstants.Article)]
    public string? Article { get; set; }

    [JsonPropertyName(InboxConstants.ActionReferences)]
    public JsonElement? ActionReferences { get; set; }

    /// <summary>The kind of weekly staff meeting a staff-advice message reports, if it is one.</summary>
    public int? StaffMeetingType()
    {
        if (ActionReferences is not { ValueKind: JsonValueKind.Array } references)
        {
            return null;
        }

        foreach (var reference in references.EnumerateArray())
        {
            if (reference.ValueKind == JsonValueKind.Object &&
                reference.TryGetProperty(InboxConstants.ActionReference, out var record) &&
                record.ValueKind == JsonValueKind.Object &&
                record.TryGetProperty(InboxConstants.StaffMeetingType, out var type) &&
                type.ValueKind == JsonValueKind.Number &&
                type.TryGetInt32(out var value))
            {
                return value;
            }
        }

        return null;
    }
}
