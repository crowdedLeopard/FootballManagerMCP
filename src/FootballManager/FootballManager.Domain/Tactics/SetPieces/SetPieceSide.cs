namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>
/// Which of a set piece's two taker lists. The game keeps two per set piece: its takers screen labels them "Left
/// Footers" and "Right Footers" for corners and free kicks, and the left and right sides for throw-ins.
/// </summary>
public enum SetPieceSide
{
    Left,
    Right,

    /// <summary>Both lists, given the same takers.</summary>
    Both
}
