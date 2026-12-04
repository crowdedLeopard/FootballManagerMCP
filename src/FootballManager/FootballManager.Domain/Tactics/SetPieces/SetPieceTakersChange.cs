namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>A change to one or more taker lists; once applied, whether the game shows every list as asked.</summary>
public class SetPieceTakersChange
{
    public bool Applied { get; set; }
    public List<TakerListChange> Lists { get; set; } = [];
    public bool? Done { get; set; }
    public List<string> Notes { get; set; } = [];
}
