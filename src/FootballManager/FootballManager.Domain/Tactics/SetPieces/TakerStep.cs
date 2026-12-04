namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>
/// One change to a taker list. Places count from 0: <see cref="Place"/> is where the player is now (for Add, where he
/// lands, the end of the list) and <see cref="ToPlace"/> where a move takes him.
/// </summary>
public sealed record TakerStep(TakerAction Action, int PlayerId, int Place, int ToPlace);
