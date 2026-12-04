namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>
/// A set piece with its own list of takers, as the game's set-piece takers screen offers them. Throw-ins have one list
/// for the whole pitch: the screen's defensive, middle and attacking thirds all show and change the same takers.
/// </summary>
public enum SetPieceKind
{
    Corners,
    FreeKicksShootingRange,
    FreeKicksWide,
    FreeKicksDeep,
    ThrowIns
}
