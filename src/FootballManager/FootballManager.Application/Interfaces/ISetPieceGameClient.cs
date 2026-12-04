using FootballManager.Domain.Tactics.SetPieces;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads and changes who takes the user's team's set pieces in the active tactic. Throws
/// <see cref="Exceptions.GameUnavailableException"/> when the game can't be reached.
/// </summary>
public interface ISetPieceGameClient
{
    Task<SetPieceTakers> GetTakersAsync(CancellationToken cancellationToken = default);

    /// <summary>One set piece's takers from one side (Left or Right).</summary>
    Task<List<SetPieceTaker>> GetTakerListAsync(SetPieceKind kind, SetPieceSide side, CancellationToken cancellationToken = default);

    Task<List<SetPieceTaker>> GetPenaltyTakersAsync(CancellationToken cancellationToken = default);

    /// <summary>The first-team squad's players by id, with their names.</summary>
    Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default);

    /// <summary>Makes one change to a set piece's takers from one side (Left or Right), as the takers screen does.</summary>
    Task SendTakerStepAsync(SetPieceKind kind, SetPieceSide side, TakerStep step, CancellationToken cancellationToken = default);

    /// <summary>Makes one change to the penalty takers, as the penalties screen does.</summary>
    Task SendPenaltyStepAsync(TakerStep step, CancellationToken cancellationToken = default);
}
