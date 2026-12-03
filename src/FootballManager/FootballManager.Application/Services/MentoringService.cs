using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Mentoring;

namespace FootballManager.Application.Services;

public interface IMentoringService
{
    Task<Result<MentoringGroups>> GetGroupsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds players to and removes players from one group: checks the change and, with <paramref name="apply"/>, sends
    /// the group's new member list and reads the group back.
    /// </summary>
    Task<Result<MentoringGroupChange>> SetGroupAsync(
        int groupId, IReadOnlyList<int> add, IReadOnlyList<int> remove, bool apply, CancellationToken cancellationToken = default);
}

public class MentoringService(IMentoringGameClient gameClient) : IMentoringService
{
    private const int ReadBacks = 3;
    private static readonly TimeSpan ReadBackPause = TimeSpan.FromMilliseconds(400);

    public async Task<Result<MentoringGroups>> GetGroupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetGroupsAsync(cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<MentoringGroups>(new GameUnavailableError(exception.Message));
        }
    }

    public async Task<Result<MentoringGroupChange>> SetGroupAsync(
        int groupId, IReadOnlyList<int> add, IReadOnlyList<int> remove, bool apply, CancellationToken cancellationToken = default)
    {
        if (add.Count == 0 && remove.Count == 0)
        {
            return Fail("add", "Give at least one player to add or remove.");
        }

        var repeated = add.Concat(remove).GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

        if (repeated.Count > 0)
        {
            return Fail("add", $"Each player once, in add or in remove: {string.Join(", ", repeated)} come more than once.");
        }

        try
        {
            var groups = await gameClient.GetGroupsAsync(cancellationToken);
            var group = groups.Groups.FirstOrDefault(g => g.Id == groupId);

            if (group is null)
            {
                return Fail("groupId", $"There's no mentoring group {groupId}; the groups are {string.Join(", ", groups.Groups.Select(g => g.Id))} (see get_mentoring_groups).");
            }

            var squad = await gameClient.GetSquadAsync(cancellationToken);
            var members = group.Members.Where(m => m.PlayerId is not null).Select(m => Player(m.PlayerId!.Value, m.Name)).ToList();
            var change = new MentoringGroupChange
            {
                Applied = apply,
                GroupId = group.Id,
                GroupName = group.Name,
                MembersFrom = members
            };

            foreach (var id in remove)
            {
                var member = members.FirstOrDefault(m => m.PlayerId == id);

                if (member is null)
                {
                    return Fail("remove", $"Player {id} isn't in {group.Name}; its members are {Names(members)}.");
                }

                change.Removed.Add(member);
            }

            foreach (var id in add)
            {
                if (members.Any(m => m.PlayerId == id))
                {
                    change.Notes.Add($"{members.First(m => m.PlayerId == id).Name} is already in {group.Name}.");
                    continue;
                }

                if (!squad.TryGetValue(id, out var name))
                {
                    return Fail("add", $"No first-team player has id {id} (see get_squad).");
                }

                var other = groups.Groups.FirstOrDefault(g => g.Id != groupId && g.Members.Any(m => m.PlayerId == id));

                if (other is not null)
                {
                    return Fail("add", $"{name} is in {other.Name} (group {other.Id}); remove him from it first.");
                }

                change.Added.Add(Player(id, name));
            }

            change.MembersTo = members.Where(m => change.Removed.All(r => r.PlayerId != m.PlayerId)).Concat(change.Added).ToList();

            if (groups.MaxGroupSize is { } max && change.MembersTo.Count > max)
            {
                return Fail("add", $"A group holds at most {max} players; {group.Name} would have {change.MembersTo.Count}. Remove someone too.");
            }

            if (change.MembersTo.Count == 0)
            {
                return Fail("remove", $"That would leave {group.Name} empty; delete the group in the game instead.");
            }

            if (!apply || (change.Added.Count == 0 && change.Removed.Count == 0))
            {
                return Result.Ok(change);
            }

            try
            {
                await gameClient.SetMembersAsync(group.Id, change.MembersTo.Select(m => m.PlayerId).ToList(), cancellationToken);
            }
            catch (GameRejectedException exception)
            {
                change.Notes.Add($"The game didn't take it ({exception.Message}).");
            }

            var wanted = change.MembersTo.Select(m => m.PlayerId).Order().ToList();

            for (var read = 0; read < ReadBacks; read++)
            {
                await Task.Delay(ReadBackPause, cancellationToken);
                var now = (await gameClient.GetGroupsAsync(cancellationToken)).Groups.FirstOrDefault(g => g.Id == groupId);
                var ids = now?.Members.Where(m => m.PlayerId is not null).Select(m => m.PlayerId!.Value).Order().ToList() ?? [];
                change.Done = ids.SequenceEqual(wanted);

                if (change.Done == true)
                {
                    break;
                }
            }

            return Result.Ok(change);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<MentoringGroupChange>(new GameUnavailableError(exception.Message));
        }

        static Result<MentoringGroupChange> Fail(string field, string message) =>
            Result.Fail<MentoringGroupChange>(new ValidationError(field, [message]));

        static MentoringPlayer Player(int id, string name) => new() { PlayerId = id, Name = name };

        static string Names(IEnumerable<MentoringPlayer> players) => string.Join(", ", players.Select(p => $"{p.Name} ({p.PlayerId})"));
    }
}
