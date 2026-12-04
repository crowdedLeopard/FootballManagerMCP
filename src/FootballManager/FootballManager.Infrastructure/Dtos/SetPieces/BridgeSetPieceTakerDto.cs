namespace FootballManager.Infrastructure.Dtos.SetPieces;

/// <summary>A row of a taker list: the player's place (from 0) and the player.</summary>
internal sealed class BridgeSetPieceTakerDto
{
    public int Index { get; set; }
    public BridgeReferenceDto? Player { get; set; }
}
