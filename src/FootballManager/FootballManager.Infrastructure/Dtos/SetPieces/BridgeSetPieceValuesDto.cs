using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.SetPieces;

/// <summary>The set-piece values read from the active tactic.</summary>
internal sealed class BridgeSetPieceValuesDto
{
    [JsonPropertyName(SetPieceConstants.TakersForSide)]
    public BridgeTakersForSideDto? TakersForSide { get; set; }

    [JsonPropertyName(SetPieceConstants.PenaltyTakers)]
    public List<BridgeSetPieceTakerDto>? PenaltyTakers { get; set; }
}
