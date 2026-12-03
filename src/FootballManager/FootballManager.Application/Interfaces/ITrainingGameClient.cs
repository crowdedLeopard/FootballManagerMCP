using FootballManager.Domain.Training;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads and changes the team's training in the running game. Throws <see cref="Exceptions.GameUnavailableException"/>
/// when the game can't be reached, and <see cref="Exceptions.GameRejectedException"/> when it refuses a change.
/// </summary>
public interface ITrainingGameClient
{
    /// <summary>This week's and next week's schedule, the session types, and each player's own training.</summary>
    Task<TrainingOverview> GetTrainingAsync(CancellationToken cancellationToken = default);

    /// <summary>Sets a player's additional focus (-1 for none), as his focus dropdown does.</summary>
    Task SetFocusAsync(int playerId, long focus, CancellationToken cancellationToken = default);

    /// <summary>Sets a player's training intensity, or rests him, as his intensity dropdown does.</summary>
    Task SetIntensityAsync(int playerId, long intensity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the session at <paramref name="slot"/> on <paramref name="date"/> (one of the read weeks' days), which
    /// holds <paramref name="current"/>, as editing the session's card in the calendar does.
    /// </summary>
    Task SetSessionAsync(string date, int slot, int current, int session, CancellationToken cancellationToken = default);

    /// <summary>
    /// The training positions and roles the player's "Position/Role" menu offers, and the out-of-possession roles his
    /// training screen offers. Null when he isn't in the training squad.
    /// </summary>
    Task<TrainingPositionState?> GetPositionChoicesAsync(int playerId, CancellationToken cancellationToken = default);

    /// <summary>Picks a position and role in the player's "Position/Role" menu, by their indexes in it.</summary>
    Task SetPositionAsync(int playerId, int positionIndex, int roleIndex, CancellationToken cancellationToken = default);

    /// <summary>Sets the player's out-of-possession training role, as its dropdown does.</summary>
    Task SetOutOfPossessionRoleAsync(int playerId, long role, CancellationToken cancellationToken = default);
}
