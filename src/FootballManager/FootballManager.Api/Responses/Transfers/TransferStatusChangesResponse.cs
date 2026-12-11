using FootballManager.Api.Responses.Scouting;
using FootballManager.Domain.Scouting;

namespace FootballManager.Api.Responses.Transfers;

public class TransferStatusChangesResponse
{
    public bool Applied { get; set; }

    /// <summary>The statuses asked for; a status left out is kept as it is.</summary>
    public TransferListing? TransferStatus { get; set; }
    public LoanListing? LoanStatus { get; set; }

    /// <summary>The players changed, or who would be on a dry run.</summary>
    public int Count { get; set; }

    public List<TransferStatusPlayerResponse> Players { get; set; } = [];
    public List<SkippedPlayerResponse>? Skipped { get; set; }

    /// <summary>Ids found in no list the tools reach players through.</summary>
    public List<int>? NotFound { get; set; }

    public List<string>? Notes { get; set; }
}

public class TransferStatusPlayerResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }

    /// <summary>As the game showed him before.</summary>
    public TransferListing? TransferBefore { get; set; }
    public LoanListing? LoanBefore { get; set; }

    /// <summary>As the game shows him after the change once sent; on a dry run, what it would set.</summary>
    public TransferListing? TransferAfter { get; set; }
    public LoanListing? LoanAfter { get; set; }

    /// <summary>The game's menu entries picked, in its display language: "Transfer Status > Transfer listed".</summary>
    public List<string> Choices { get; set; } = [];

    /// <summary>What the game asks the user to confirm, when it asks.</summary>
    public string? Confirmation { get; set; }
}
