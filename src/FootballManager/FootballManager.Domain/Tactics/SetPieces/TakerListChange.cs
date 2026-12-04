namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>A change to one taker list: how it stands, how it is to be, and the steps the game is sent.</summary>
public class TakerListChange
{
    /// <summary>Which list, e.g. "Corners, Left" or "Penalties".</summary>
    public string List { get; set; } = string.Empty;

    public List<SetPieceTaker> From { get; set; } = [];
    public List<SetPieceTaker> To { get; set; } = [];

    /// <summary>The steps planned (a dry run) or sent (applied), in order.</summary>
    public List<string> Steps { get; set; } = [];

    /// <summary>The list as the game shows it once applied.</summary>
    public List<SetPieceTaker>? After { get; set; }

    public bool? Done { get; set; }
}
