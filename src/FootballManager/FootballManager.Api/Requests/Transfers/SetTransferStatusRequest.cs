using FootballManager.Domain.Scouting;

namespace FootballManager.Api.Requests.Transfers;

public class SetTransferStatusRequest
{
    /// <summary>The FM ids of players of the user's club.</summary>
    public List<int> PlayerIds { get; set; } = [];

    /// <summary>Listed or None; leave out to keep each player's transfer status.</summary>
    public TransferListing? TransferStatus { get; set; }

    /// <summary>Available, None or Unavailable; leave out to keep each player's loan status.</summary>
    public LoanListing? LoanStatus { get; set; }

    /// <summary>Needed to apply: how many players the dry run listed, as the user agreed to it.</summary>
    public int? ExpectedPlayers { get; set; }
}
