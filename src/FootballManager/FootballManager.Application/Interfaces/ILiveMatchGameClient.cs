using FootballManager.Domain.Matches;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the match being played in the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface ILiveMatchGameClient
{
    /// <summary>Returns the user's match as it stands, or null when no match is open in the game.</summary>
    Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default);
}
