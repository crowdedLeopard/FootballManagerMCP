namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>A player in a taker list. The id is null for someone no longer in the first-team squad.</summary>
public class SetPieceTaker
{
    public int? PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;
}
