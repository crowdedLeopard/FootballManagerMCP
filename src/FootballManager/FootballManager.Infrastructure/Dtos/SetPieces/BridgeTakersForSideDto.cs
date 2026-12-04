namespace FootballManager.Infrastructure.Dtos.SetPieces;

/// <summary>
/// One set piece's takers from one side (SetPieceTakerDataForSide): the dropdown value it was read for, the set
/// piece's tactical type, which the takers screen's events name it by, the side, and the takers in order.
/// </summary>
internal sealed class BridgeTakersForSideDto
{
    public int SetPieceType { get; set; }
    public int SetPieceTacticalType { get; set; }
    public int SetPieceSide { get; set; }
    public List<BridgeSetPieceTakerDto>? SetPieceTakerList { get; set; }
}
