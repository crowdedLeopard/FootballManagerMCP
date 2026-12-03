using FootballManager.Domain.Matches;

namespace FootballManager.Api.Responses.Matches;

public class LiveMatchResponse
{
    public required string TeamName { get; set; }
    public required string Opponent { get; set; }
    public string? Competition { get; set; }
    public Venue Venue { get; set; }
    public int? GoalsFor { get; set; }
    public int? GoalsAgainst { get; set; }
    public string? MatchTime { get; set; }
    public string? PlaybackTime { get; set; }
    public string? Period { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsFinished { get; set; }

    public int? PossessionLastFiveMinutes { get; set; }
    public string? PerformanceSummary { get; set; }
    public TeamMatchStatsResponse? TeamStats { get; set; }
    public TeamMatchStatsResponse? OpponentStats { get; set; }
    public List<LiveMatchIncidentResponse>? Incidents { get; set; }
    public List<DugoutNoteResponse>? Dugout { get; set; }
    public List<LiveMatchPlayerResponse> Players { get; set; } = [];
    public List<LiveMatchPlayerResponse>? OpponentPlayers { get; set; }
}

public class LiveMatchIncidentResponse
{
    public required string Type { get; set; }
    public int? Code { get; set; }
    public bool IsOurs { get; set; }
    public string? Minute { get; set; }
    public string? Player { get; set; }
    public string? SecondPlayer { get; set; }
}

public class DugoutNoteResponse
{
    public int? Minute { get; set; }
    public required string Text { get; set; }
}

public class LiveMatchPlayerResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public int? SquadNumber { get; set; }
    public string? Position { get; set; }
    public bool OnPitch { get; set; }

    /// <summary>Flags are only sent when true.</summary>
    public bool? CameOnAsSubstitute { get; set; }

    public int? MinuteOn { get; set; }
    public int? MinuteOff { get; set; }
    public double? Rating { get; set; }
    public int? Condition { get; set; }
    public string? ConditionText { get; set; }
    public string? BodyLanguage { get; set; }
    public bool? YellowCard { get; set; }
    public bool? RedCard { get; set; }
    public bool? Injured { get; set; }
    public PlayerMatchStatsResponse? Stats { get; set; }
}
