using FootballManager.Domain.Teams;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads and changes the user's club captain and vice-captain in the running game. Throws
/// <see cref="Exceptions.GameUnavailableException"/> when the game can't be reached.
/// </summary>
public interface ICaptaincyGameClient
{
    Task<Captaincy> GetCaptaincyAsync(CancellationToken cancellationToken = default);

    /// <summary>The first-team squad's players by id, with their names.</summary>
    Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default);

    /// <summary>The players the game's "Change Captain" (or "Change Vice Captain") menu offers.</summary>
    Task<List<CaptaincyChoice>> GetChoicesAsync(bool vice, CancellationToken cancellationToken = default);

    /// <summary>Picks the menu's entry, as confirming the game's dialog does.</summary>
    Task PickAsync(bool vice, CaptaincyChoice choice, CancellationToken cancellationToken = default);
}
