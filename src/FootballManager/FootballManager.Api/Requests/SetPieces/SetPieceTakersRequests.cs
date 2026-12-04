using FootballManager.Domain.Tactics.SetPieces;

namespace FootballManager.Api.Requests.SetPieces;

public class SetSetPieceTakersRequest
{
    public SetPieceKind Kind { get; set; }

    /// <summary>Left, Right, or Both (the same takers in both lists).</summary>
    public SetPieceSide Side { get; set; }

    /// <summary>The takers wanted, first choice first; the list becomes exactly these.</summary>
    public List<int> PlayerIds { get; set; } = [];
}

public class SetPenaltyTakersRequest
{
    /// <summary>The penalty takers wanted, first choice first; the list becomes exactly these.</summary>
    public List<int> PlayerIds { get; set; } = [];
}
