namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>What the game's takers screens can do to a taker list, one player at a time.</summary>
public enum TakerAction
{
    /// <summary>Puts the player at the end of the list (the screen's "Add to ..." buttons).</summary>
    Add,

    /// <summary>Takes the player out of the list (the row's minus button).</summary>
    Remove,

    /// <summary>Moves the player one place up or down (the row's arrows).</summary>
    Move
}
