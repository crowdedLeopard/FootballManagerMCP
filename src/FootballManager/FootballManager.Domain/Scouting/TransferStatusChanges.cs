namespace FootballManager.Domain.Scouting;

/// <summary>A player's transfer status at the user's club, as his menu's "Transfer Status" shows it.</summary>
public enum TransferListing
{
    /// <summary>"No status set": not for sale.</summary>
    None,

    /// <summary>"Transfer listed": other clubs are told he's for sale.</summary>
    Listed
}

/// <summary>A player's loan status at the user's club, as his menu's "Loan Status" shows it.</summary>
public enum LoanListing
{
    /// <summary>"No status set".</summary>
    None,

    /// <summary>"Available for loan": other clubs are told he can go out on loan.</summary>
    Available,

    /// <summary>"Unavailable for loan": the club turns loan approaches down.</summary>
    Unavailable
}

/// <summary>Transfer and loan statuses set through the players' menus in the game, or planned by a dry run.</summary>
public class TransferStatusChanges
{
    /// <summary>False for a dry run, which only checks.</summary>
    public bool Applied { get; set; }

    /// <summary>The transfer status asked for, or null to leave it.</summary>
    public TransferListing? Transfer { get; set; }

    /// <summary>The loan status asked for, or null to leave it.</summary>
    public LoanListing? Loan { get; set; }

    /// <summary>The players changed (or who would be).</summary>
    public List<PlayerTransferStatusChange> Players { get; set; } = [];

    /// <summary>
    /// Players left out: already as asked, the game doesn't offer the change for them (not the club's own player, say),
    /// or it warns against it.
    /// </summary>
    public List<SkippedPlayer> Skipped { get; set; } = [];

    /// <summary>Ids found in none of the lists the tools can reach a player through.</summary>
    public List<int> NotFound { get; set; } = [];

    /// <summary>What stopped the run before the end, or what the game didn't show after a change.</summary>
    public List<string> Notes { get; set; } = [];
}

/// <summary>One player's transfer and loan status, before and after (or as planned).</summary>
public class PlayerTransferStatusChange
{
    /// <summary>False until the game has been sent the change.</summary>
    public bool Applied { get; set; }

    public int PlayerId { get; set; }
    public required string PlayerName { get; set; }

    /// <summary>The menu entries picked, as the game labels them: "Transfer Status > Transfer listed".</summary>
    public List<string> Choices { get; set; } = [];

    /// <summary>What the game asks the user to confirm, when it asks.</summary>
    public string? Confirmation { get; set; }

    /// <summary>As the menu showed him before the change; null when it ticked no option.</summary>
    public TransferListing? TransferBefore { get; set; }
    public LoanListing? LoanBefore { get; set; }

    /// <summary>As the menu shows him after the change; for a dry run, the statuses it would set.</summary>
    public TransferListing? TransferAfter { get; set; }
    public LoanListing? LoanAfter { get; set; }
}
