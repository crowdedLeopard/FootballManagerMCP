namespace FootballManager.Api.Responses.Players;

/// <summary>Whether the player can be picked for the next match, and what stops him.</summary>
public class PlayerAvailabilityResponse
{
    /// <summary>False when he's out on loan, injured or serving a ban.</summary>
    public bool Available { get; set; }

    /// <summary>What stops him, e.g. "On loan at Lowestoft until 2027-04-18".</summary>
    public List<string> Reasons { get; set; } = [];

    /// <summary>Set when he's out on loan from the user's club: he can't be picked.</summary>
    public PlayerLoanResponse? LoanOut { get; set; }

    /// <summary>Set when he's at the user's club on loan from another.</summary>
    public PlayerLoanResponse? LoanIn { get; set; }

    public string? Injury { get; set; }
    public string? InjuryReturn { get; set; }
    public List<string>? Bans { get; set; }
}

public class PlayerLoanResponse
{
    /// <summary>The other club: where he's on loan (out), or his parent club (in).</summary>
    public string Club { get; set; } = string.Empty;
    public string? From { get; set; }
    public string? Until { get; set; }
}
