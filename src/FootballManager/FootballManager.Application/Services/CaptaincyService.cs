using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Teams;

namespace FootballManager.Application.Services;

public interface ICaptaincyService
{
    Task<Result<Captaincy>> GetCaptaincyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Makes a player the club captain (or vice-captain), as the game's "Change Captain" menu does: checks the pick and,
    /// with <paramref name="apply"/>, makes it and reads the captaincy back.
    /// </summary>
    Task<Result<CaptaincyChange>> SetAsync(int playerId, bool vice, bool apply, CancellationToken cancellationToken = default);
}

public class CaptaincyService(ICaptaincyGameClient gameClient) : ICaptaincyService
{
    private const int ReadBacks = 3;
    private static readonly TimeSpan ReadBackPause = TimeSpan.FromMilliseconds(400);

    public async Task<Result<Captaincy>> GetCaptaincyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetCaptaincyAsync(cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<Captaincy>(new GameUnavailableError(exception.Message));
        }
    }

    public async Task<Result<CaptaincyChange>> SetAsync(int playerId, bool vice, bool apply, CancellationToken cancellationToken = default)
    {
        try
        {
            var squad = await gameClient.GetSquadAsync(cancellationToken);

            if (!squad.TryGetValue(playerId, out var name))
            {
                return Fail($"No first-team player has id {playerId} (see get_squad).");
            }

            var now = await gameClient.GetCaptaincyAsync(cancellationToken);
            var current = vice ? now.ViceCaptain : now.Captain;
            var other = vice ? now.Captain : now.ViceCaptain;
            var change = new CaptaincyChange
            {
                Applied = apply,
                Role = vice ? "ViceCaptain" : "Captain",
                From = current,
                To = new CaptaincyPlayer { PlayerId = playerId, Name = name }
            };

            if (current?.PlayerId == playerId)
            {
                change.Notes.Add($"{name} already is the {Label(vice)}.");
                return Result.Ok(change);
            }

            var choices = await gameClient.GetChoicesAsync(vice, cancellationToken);
            var matches = choices.Where(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0)
            {
                return Fail($"The game doesn't offer {name} as {Label(vice)}; it offers {string.Join(", ", choices.Where(c => !c.Unavailable).Select(c => c.Name))}.");
            }

            if (matches.Count > 1)
            {
                return Fail($"Two players called {name} are offered; change it in the game.");
            }

            var choice = matches[0];

            if (choice.Unavailable)
            {
                return Fail($"The game marks {name} unavailable for the {Label(vice)} role (out on loan, say).");
            }

            change.Warning = choice.Warning;

            if (other?.PlayerId == playerId)
            {
                change.Notes.Add($"{name} is the {Label(!vice)} now; the game decides who takes that role over.");
            }

            if (!apply)
            {
                return Result.Ok(change);
            }

            await gameClient.PickAsync(vice, choice, cancellationToken);

            for (var read = 0; read < ReadBacks; read++)
            {
                await Task.Delay(ReadBackPause, cancellationToken);
                var after = await gameClient.GetCaptaincyAsync(cancellationToken);
                change.Done = (vice ? after.ViceCaptain : after.Captain)?.PlayerId == playerId;

                if (change.Done == true)
                {
                    break;
                }
            }

            return Result.Ok(change);
        }
        catch (GameRejectedException exception)
        {
            return Fail($"The game didn't take it ({exception.Message}).");
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<CaptaincyChange>(new GameUnavailableError(exception.Message));
        }

        static Result<CaptaincyChange> Fail(string message) => Result.Fail<CaptaincyChange>(new ValidationError("playerId", [message]));
    }

    private static string Label(bool vice) => vice ? "vice-captain" : "captain";
}
