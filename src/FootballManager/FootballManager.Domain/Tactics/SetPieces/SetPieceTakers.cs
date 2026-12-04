namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>Who takes the user's team's set pieces in the active tactic: every taker list, and the penalty order.</summary>
public class SetPieceTakers
{
    public List<SetPieceTakerList> Lists { get; set; } = [];

    /// <summary>Penalty takers, first choice first.</summary>
    public List<SetPieceTaker> PenaltyTakers { get; set; } = [];
}
