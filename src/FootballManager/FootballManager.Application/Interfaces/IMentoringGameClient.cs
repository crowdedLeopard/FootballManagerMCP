using FootballManager.Domain.Mentoring;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads and changes the user's mentoring groups in the running game. Throws
/// <see cref="Exceptions.GameUnavailableException"/> when the game can't be reached, and
/// <see cref="Exceptions.GameRejectedException"/> when it refuses a change.
/// </summary>
public interface IMentoringGameClient
{
    Task<MentoringGroups> GetGroupsAsync(CancellationToken cancellationToken = default);

    /// <summary>The first-team squad's players by id, with their names: the players a group can take.</summary>
    Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the members of group <paramref name="groupId"/> with <paramref name="playerIds"/>, as confirming the
    /// game's group editor does: the group's whole new member list in one edit.
    /// </summary>
    Task SetMembersAsync(int groupId, IReadOnlyList<int> playerIds, CancellationToken cancellationToken = default);
}
