namespace FootballManager.Domain.Players;

/// <summary>Whether a squad player can be picked, and what stops him.</summary>
public class PlayerAvailability
{
    /// <summary>False when he's out on loan, injured or serving a ban.</summary>
    public bool Available { get; set; } = true;

    /// <summary>What stops him, e.g. "On loan at Lowestoft until 2027-04-18", "Injured: A fractured collarbone".</summary>
    public List<string> Reasons { get; set; } = [];

    /// <summary>Set when he's out on loan from the user's club.</summary>
    public PlayerLoan? LoanOut { get; set; }

    /// <summary>Set when he's at the user's club on loan from another.</summary>
    public PlayerLoan? LoanIn { get; set; }

    public string? Injury { get; set; }

    /// <summary>The game's expected return, e.g. "Expected to return in 4 - 9 days".</summary>
    public string? InjuryReturn { get; set; }

    /// <summary>Bans he's serving now, as the game words them.</summary>
    public List<string> Bans { get; set; } = [];
}

public class PlayerLoan
{
    /// <summary>The other club: where he's on loan (out), or his parent club (in).</summary>
    public string Club { get; set; } = string.Empty;

    /// <summary>yyyy-MM-dd.</summary>
    public string? From { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? Until { get; set; }
}
