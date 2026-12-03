using FootballManager.Domain.Mentoring;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's mentoring groups in the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when
/// the game can't be reached.
/// </summary>
public interface IMentoringGameClient
{
    Task<MentoringGroups> GetGroupsAsync(CancellationToken cancellationToken = default);
}
