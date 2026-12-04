namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>One set piece's takers from one side, first choice first: the next one takes it when the first is off.</summary>
public class SetPieceTakerList
{
    public SetPieceKind Kind { get; set; }

    /// <summary>Left or Right, never Both.</summary>
    public SetPieceSide Side { get; set; }

    public List<SetPieceTaker> Takers { get; set; } = [];
}
