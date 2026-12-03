using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Matches;

namespace FootballManager.Application.Services;

public interface ILiveMatchService
{
    Task<Result<LiveMatch>> GetLiveMatchAsync(CancellationToken cancellationToken = default);
}

public class LiveMatchService(ILiveMatchGameClient gameClient) : ILiveMatchService
{
    public const string NoMatchMessage =
        "No match is open in the game right now. Start or continue one of the user's matches, then ask again.";

    public async Task<Result<LiveMatch>> GetLiveMatchAsync(CancellationToken cancellationToken = default)
    {
        LiveMatch? match;

        try
        {
            match = await gameClient.GetLiveMatchAsync(cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<LiveMatch>(new GameUnavailableError(exception.Message));
        }

        // Said as unavailable rather than not found, so the reason reaches whoever asked.
        return match is null ? Result.Fail<LiveMatch>(new GameUnavailableError(NoMatchMessage)) : Result.Ok(match);
    }
}
