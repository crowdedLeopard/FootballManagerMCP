using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Tactics.SetPieces;

namespace FootballManager.Application.Services;

public interface ISetPieceService
{
    Task<Result<SetPieceTakers>> GetTakersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets a set piece's takers from one side, or both, to the players given, first choice first: plans the steps and,
    /// with <paramref name="apply"/>, makes them one at a time, reading the list back after each.
    /// </summary>
    Task<Result<SetPieceTakersChange>> SetTakersAsync(
        SetPieceKind kind, SetPieceSide side, IReadOnlyList<int> playerIds, bool apply, CancellationToken cancellationToken = default);

    /// <summary>Sets the penalty takers to the players given, first choice first, as <see cref="SetTakersAsync"/> does.</summary>
    Task<Result<SetPieceTakersChange>> SetPenaltyTakersAsync(
        IReadOnlyList<int> playerIds, bool apply, CancellationToken cancellationToken = default);
}

public class SetPieceService(ISetPieceGameClient gameClient) : ISetPieceService
{
    // Plenty for any list the screens offer; a plan longer than this means the game isn't taking the steps.
    private const int MaxSteps = 40;
    private const int MaxTakers = 10;
    private static readonly TimeSpan StepPause = TimeSpan.FromMilliseconds(250);

    public async Task<Result<SetPieceTakers>> GetTakersAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetTakersAsync(cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SetPieceTakers>(new GameUnavailableError(exception.Message));
        }
    }

    public Task<Result<SetPieceTakersChange>> SetTakersAsync(
        SetPieceKind kind, SetPieceSide side, IReadOnlyList<int> playerIds, bool apply, CancellationToken cancellationToken = default)
    {
        var sides = side == SetPieceSide.Both ? new[] { SetPieceSide.Left, SetPieceSide.Right } : [side];
        var lists = sides.Select(s => new TakerListAccess(
                $"{kind}, {s}",
                ct => gameClient.GetTakerListAsync(kind, s, ct),
                (step, ct) => gameClient.SendTakerStepAsync(kind, s, step, ct)))
            .ToList();

        return ChangeAsync(lists, playerIds, apply, cancellationToken);
    }

    public Task<Result<SetPieceTakersChange>> SetPenaltyTakersAsync(
        IReadOnlyList<int> playerIds, bool apply, CancellationToken cancellationToken = default)
    {
        var penalties = new TakerListAccess("Penalties", gameClient.GetPenaltyTakersAsync, gameClient.SendPenaltyStepAsync);
        return ChangeAsync([penalties], playerIds, apply, cancellationToken);
    }

    private async Task<Result<SetPieceTakersChange>> ChangeAsync(
        IReadOnlyList<TakerListAccess> lists, IReadOnlyList<int> wanted, bool apply, CancellationToken cancellationToken)
    {
        if (wanted.Distinct().Count() != wanted.Count)
        {
            return Fail("A player is listed twice.");
        }

        if (wanted.Count > MaxTakers)
        {
            return Fail($"Give at most {MaxTakers} takers.");
        }

        try
        {
            var squad = await gameClient.GetSquadAsync(cancellationToken);
            var unknown = wanted.Where(id => !squad.ContainsKey(id)).ToList();

            if (unknown.Count > 0)
            {
                return Fail($"No first-team player has id {string.Join(", ", unknown)} (see get_squad).");
            }

            var change = new SetPieceTakersChange { Applied = apply };

            foreach (var access in lists)
            {
                var current = await access.ReadAsync(cancellationToken);

                // A player the squad doesn't have (gone on loan, say) can't be named to the game, so can't be moved.
                if (current.FirstOrDefault(taker => taker.PlayerId is null) is { } stranger)
                {
                    return Fail($"{stranger.Name} is among the {access.Name} takers but not in the first-team squad: remove him in the game first.");
                }

                var listChange = new TakerListChange
                {
                    List = access.Name,
                    From = current,
                    To = wanted.Select(id => new SetPieceTaker { PlayerId = id, Name = squad[id] }).ToList()
                };

                change.Lists.Add(listChange);

                if (!apply)
                {
                    listChange.Steps = TakerListPlanner.Plan(Ids(current), wanted).Select(step => Describe(step, squad)).ToList();
                    continue;
                }

                await ApplyAsync(access, listChange, wanted, squad, change.Notes, cancellationToken);
            }

            if (apply)
            {
                change.Done = change.Lists.All(list => list.Done == true);
            }
            else if (change.Lists.All(list => list.Steps.Count == 0))
            {
                change.Notes.Add("Nothing to change: the game already has these takers in this order.");
            }

            return Result.Ok(change);
        }
        catch (GameRejectedException exception)
        {
            return Fail($"The game didn't take it ({exception.Message}).");
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SetPieceTakersChange>(new GameUnavailableError(exception.Message));
        }

        static Result<SetPieceTakersChange> Fail(string message) =>
            Result.Fail<SetPieceTakersChange>(new ValidationError("playerIds", [message]));
    }

    // One step at a time, each planned from the list as the game shows it then, so a step the game handles its own way
    // (an add landing elsewhere than the end) can't throw the rest off. A step that leaves the list as it was stops it.
    private async Task ApplyAsync(
        TakerListAccess access, TakerListChange listChange, IReadOnlyList<int> wanted, Dictionary<int, string> squad,
        List<string> notes, CancellationToken cancellationToken)
    {
        var current = listChange.From;

        for (var sent = 0; sent < MaxSteps; sent++)
        {
            var plan = TakerListPlanner.Plan(Ids(current), wanted);

            if (plan.Count == 0)
            {
                break;
            }

            var step = plan[0];
            await access.SendAsync(step, cancellationToken);
            listChange.Steps.Add(Describe(step, squad));
            await Task.Delay(StepPause, cancellationToken);

            var after = await access.ReadAsync(cancellationToken);

            if (Ids(after).SequenceEqual(Ids(current)))
            {
                notes.Add($"{access.Name}: the game didn't take '{Describe(step, squad)}', so the rest wasn't sent.");
                current = after;
                break;
            }

            current = after;
        }

        listChange.After = current;
        listChange.Done = Ids(current).SequenceEqual(wanted);
    }

    private static List<int> Ids(IEnumerable<SetPieceTaker> takers) => takers.Select(taker => taker.PlayerId ?? 0).ToList();

    private static string Describe(TakerStep step, Dictionary<int, string> squad)
    {
        var name = squad.GetValueOrDefault(step.PlayerId, $"player {step.PlayerId}");

        return step.Action switch
        {
            TakerAction.Add => $"Add {name}",
            TakerAction.Remove => $"Remove {name} ({Ordinal(step.Place)})",
            _ => $"Move {name} from {Ordinal(step.Place)} to {Ordinal(step.ToPlace)}"
        };
    }

    private static string Ordinal(int place)
    {
        var number = place + 1;
        var suffix = (number % 100) is 11 or 12 or 13 ? "th" : (number % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };
        return $"{number}{suffix}";
    }

    private sealed record TakerListAccess(
        string Name,
        Func<CancellationToken, Task<List<SetPieceTaker>>> ReadAsync,
        Func<TakerStep, CancellationToken, Task> SendAsync);
}
