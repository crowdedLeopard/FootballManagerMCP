using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Mentoring;

namespace FootballManager.Application.Services;

public interface IMentoringService
{
    Task<Result<MentoringGroups>> GetGroupsAsync(CancellationToken cancellationToken = default);
}

public class MentoringService(IMentoringGameClient gameClient) : IMentoringService
{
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
}
