using FootballManager.Domain.Tactics.SetPieces;

namespace FootballManager.Api.Responses.SetPieces;

public class SetPieceTakersResponse
{
    public List<SetPieceTakerListResponse> Lists { get; set; } = [];
    public List<SetPieceTakerResponse> PenaltyTakers { get; set; } = [];
}

public class SetPieceTakerListResponse
{
    public SetPieceKind Kind { get; set; }
    public SetPieceSide Side { get; set; }
    public List<SetPieceTakerResponse> Takers { get; set; } = [];
}

public class SetPieceTakerResponse
{
    public int? PlayerId { get; set; }
    public required string Name { get; set; }
}

public class SetPieceTakersChangeResponse
{
    public bool Applied { get; set; }
    public List<TakerListChangeResponse> Lists { get; set; } = [];
    public bool? Done { get; set; }
    public List<string> Notes { get; set; } = [];
}

public class TakerListChangeResponse
{
    public required string List { get; set; }
    public List<SetPieceTakerResponse> From { get; set; } = [];
    public List<SetPieceTakerResponse> To { get; set; } = [];
    public List<string> Steps { get; set; } = [];
    public List<SetPieceTakerResponse>? After { get; set; }
    public bool? Done { get; set; }
}
