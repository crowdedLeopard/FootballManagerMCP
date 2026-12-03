using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Matches;

/// <summary>
/// The user's match as it is being played, read from the side of the user's team: "us" is their team, "them" the
/// opponent.
/// </summary>
public class LiveMatch
{
    public required string TeamName { get; set; }
    public required string Opponent { get; set; }
    public string? Competition { get; set; }
    public Venue Venue { get; set; }

    public int? GoalsFor { get; set; }
    public int? GoalsAgainst { get; set; }

    /// <summary>The match engine's clock, e.g. "34:21".</summary>
    public string? MatchTime { get; set; }

    /// <summary>The clock of what the user is watching, which can trail the engine's by a few seconds to a minute.</summary>
    public string? PlaybackTime { get; set; }

    /// <summary>As the game names it, e.g. "FirstHalf", "HalfTime", "SecondHalf".</summary>
    public string? Period { get; set; }

    public bool IsFinished { get; set; }

    /// <summary>The user's share of possession over the last five minutes, in percent.</summary>
    public int? PossessionLastFiveMinutes { get; set; }

    /// <summary>The game's one-line read of how the match is going, in its display language.</summary>
    public string? PerformanceSummary { get; set; }

    public TeamMatchStats? TeamStats { get; set; }
    public TeamMatchStats? OpponentStats { get; set; }

    public List<LiveMatchIncident> Incidents { get; set; } = [];

    /// <summary>The assistant's and analyst's notes in the dugout, and news from other grounds, oldest first.</summary>
    public List<DugoutNote> Dugout { get; set; } = [];

    public List<LiveMatchPlayer> Players { get; set; } = [];
    public List<LiveMatchPlayer> OpponentPlayers { get; set; } = [];
}

/// <summary>Something that happened to one side, as the game lists it: a goal, a missed penalty.</summary>
public class LiveMatchIncident
{
    /// <summary>
    /// "Goal" or "Missed Penalty", or the match screen's own name for it; "Unknown" with the game's code where the
    /// game gives no name.
    /// </summary>
    public required string Type { get; set; }

    /// <summary>The game's number for the kind of incident, sent only when it isn't named.</summary>
    public int? Code { get; set; }

    public bool IsOurs { get; set; }

    /// <summary>As the game writes it, e.g. "25'" or "90+2'".</summary>
    public string? Minute { get; set; }

    public string? Player { get; set; }

    /// <summary>For a goal, the assister.</summary>
    public string? SecondPlayer { get; set; }
}

public class DugoutNote
{
    public int? Minute { get; set; }
    public required string Text { get; set; }
}

/// <summary>One player of a side's matchday squad, as the match stands.</summary>
public class LiveMatchPlayer
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public int? SquadNumber { get; set; }

    /// <summary>Where he plays now; none for a player off the pitch.</summary>
    public TacticalPosition? Position { get; set; }

    public bool OnPitch { get; set; }
    public bool CameOnAsSubstitute { get; set; }
    public int? MinuteOn { get; set; }
    public int? MinuteOff { get; set; }

    public double? Rating { get; set; }

    /// <summary>Physical condition in percent.</summary>
    public int? Condition { get; set; }

    /// <summary>The game's word for it, e.g. "Good", "Tired".</summary>
    public string? ConditionText { get; set; }

    public string? BodyLanguage { get; set; }

    public bool YellowCard { get; set; }
    public bool RedCard { get; set; }
    public bool Injured { get; set; }

    /// <summary>His numbers so far; none for a player who hasn't played.</summary>
    public PlayerMatchStats? Stats { get; set; }
}
