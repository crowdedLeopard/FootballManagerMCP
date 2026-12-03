using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>The match being played, as its match screen's record holds it.</summary>
internal sealed class BridgeLiveMatchDto
{
    [JsonPropertyName(LiveMatchConstants.HomeTeamName)]
    public string? HomeTeamName { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayTeamName)]
    public string? AwayTeamName { get; set; }

    [JsonPropertyName(LiveMatchConstants.HomeScore)]
    public int? HomeScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayScore)]
    public int? AwayScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.Time)]
    public string? Time { get; set; }

    [JsonPropertyName(LiveMatchConstants.PlaybackTime)]
    public string? PlaybackTime { get; set; }

    [JsonPropertyName(LiveMatchConstants.Period)]
    public string? Period { get; set; }

    [JsonPropertyName(LiveMatchConstants.HasFinalResult)]
    public bool? HasFinalResult { get; set; }

    [JsonPropertyName(LiveMatchConstants.IsHomeTeamHuman)]
    public bool? IsHomeTeamHuman { get; set; }

    [JsonPropertyName(LiveMatchConstants.InvolvesHumanTeam)]
    public bool? InvolvesHumanTeam { get; set; }

    [JsonPropertyName(LiveMatchConstants.Competition)]
    public string? Competition { get; set; }

    [JsonPropertyName(LiveMatchConstants.PerformanceSummary)]
    public string? PerformanceSummary { get; set; }
}

/// <summary>One side's numbers so far.</summary>
internal sealed class BridgeLiveSideDto
{
    [JsonPropertyName(MatchConstants.TeamStats)]
    public BridgeTeamMatchStatsDto? Stats { get; set; }

    [JsonPropertyName(LiveMatchConstants.LastFiveMinutesPossession)]
    public int? LastFiveMinutesPossession { get; set; }
}

/// <summary>
/// One player of a side's matchday squad: who he is, where he plays now, and his numbers so far (the fields of
/// <see cref="BridgePlayerMatchStatsDto"/>, read by the same names).
/// </summary>
internal sealed class BridgeLivePlayerDto
{
    [JsonPropertyName(LiveMatchConstants.PlayerName)]
    public string? Name { get; set; }

    [JsonPropertyName(LiveMatchConstants.PlayerId)]
    public int? Id { get; set; }

    // A mask while he's on the pitch; the game has been seen to send false for an unset value, so it's read loosely.
    [JsonPropertyName(LiveMatchConstants.Position)]
    public JsonElement? Position { get; set; }

    public ulong? PositionMask =>
        Position is { ValueKind: JsonValueKind.Number } mask && mask.TryGetUInt64(out var bits) && bits != 0 ? bits : null;

    public int? IncidentType { get; set; }
    public int? MatchTime { get; set; }

    /// <summary>The lineup slot he holds now; -1 off the pitch.</summary>
    public int? PlayerTeamSelectionIndex { get; set; }

    public bool? YellowCardedInMatch { get; set; }
    public bool? RedCardedInMatch { get; set; }
    public double? TotalRating { get; set; }
    public int? Goals { get; set; }
    public int? Assists { get; set; }
    public double? ExpectedGoals { get; set; }
    public double? ExpectedAssists { get; set; }
    public int? TotalShots { get; set; }
    public int? ShotsOnTarget { get; set; }
    public int? KeyPasses { get; set; }
    public int? ClearCutChances { get; set; }
    public int? ChancesCreated { get; set; }
    public int? PassAttempts { get; set; }
    public int? PassCompletionPercentage { get; set; }
    public int? ProgressivePasses { get; set; }
    public int? DribblesMade { get; set; }
    public int? CrossAttempts { get; set; }
    public int? CrossesCompleted { get; set; }
    public int? TackleAttempts { get; set; }
    public int? TackleCompleted { get; set; }
    public int? Interceptions { get; set; }
    public int? PossessionWon { get; set; }
    public int? PossessionLost { get; set; }
    public int? AerialDuelsAttempted { get; set; }
    public int? AerialDuelsCompleted { get; set; }
    public int? TotalSaves { get; set; }
    public double? DistanceRan { get; set; }
}

/// <summary>A match player's state: condition, rating, body language and comings and goings.</summary>
internal sealed class BridgeMatchPlayerStateDto
{
    [JsonPropertyName(LiveMatchConstants.StatePlayerId)]
    public int? Id { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateSquadNumber)]
    public int? SquadNumber { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateCondition)]
    public int? Condition { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateConditionText)]
    public string? ConditionText { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateRating)]
    public double? Rating { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateBodyLanguage)]
    public string? BodyLanguage { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateSubbedOn)]
    public bool? SubbedOn { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateMinuteOn)]
    public int? MinuteOn { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateMinuteOff)]
    public int? MinuteOff { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateInjury)]
    public int? InjuryType { get; set; }

    [JsonPropertyName(LiveMatchConstants.StateRedCard)]
    public bool? RedCard { get; set; }
}

/// <summary>One incident of the match's list.</summary>
internal sealed class BridgeLiveIncidentDto
{
    [JsonPropertyName(LiveMatchConstants.IncidentCode)]
    public int? Code { get; set; }

    /// <summary>0 home, 1 away.</summary>
    [JsonPropertyName(LiveMatchConstants.IncidentSide)]
    public int? Side { get; set; }

    [JsonPropertyName(LiveMatchConstants.IncidentMinute)]
    public string? Minute { get; set; }

    [JsonPropertyName(LiveMatchConstants.IncidentPlayer)]
    public string? Player { get; set; }

    [JsonPropertyName(LiveMatchConstants.IncidentSecondPlayer)]
    public string? SecondPlayer { get; set; }
}

/// <summary>One side's incidents of a kind for one player, as the match screen names them.</summary>
internal sealed class BridgeNamedIncidentDto
{
    [JsonPropertyName(LiveMatchConstants.NamedIncidentType)]
    public string? Type { get; set; }

    /// <summary>E.g. "25, 35".</summary>
    [JsonPropertyName(LiveMatchConstants.NamedIncidentMinutes)]
    public string? Minutes { get; set; }

    [JsonPropertyName(LiveMatchConstants.IncidentPlayer)]
    public string? Player { get; set; }
}

internal sealed class BridgeDugoutEventDto
{
    [JsonPropertyName(LiveMatchConstants.DugoutText)]
    public string? Text { get; set; }

    [JsonPropertyName(LiveMatchConstants.DugoutMinute)]
    public int? Minute { get; set; }
}
