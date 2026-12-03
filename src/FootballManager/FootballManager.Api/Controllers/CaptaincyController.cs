using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.Captaincy;
using FootballManager.Api.Responses.Captaincy;
using FootballManager.Application.Services;
using FootballManager.Domain.Teams;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class CaptaincyController(ICaptaincyService captaincyService) : ControllerBase
{
    /// <summary>The user's club captain and vice-captain, read live from the game.</summary>
    [HttpGet]
    public async Task<Results<Ok<CaptaincyResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await captaincyService.GetCaptaincyAsync(cancellationToken);
        return result.ToGetResult<Captaincy, CaptaincyResponse>(captaincy => captaincy.Adapt<CaptaincyResponse>());
    }

    /// <summary>
    /// Makes a player the club captain (or vice-captain), as the team's "Change Captain" menu does; a dry run, with the
    /// game's own warning, unless apply=true, the captaincy read back once changed.
    /// </summary>
    [HttpPut]
    public async Task<Results<Ok<CaptaincyChangeResponse>, BadRequest, NotFound, ProblemHttpResult>> SetAsync(
        [FromBody] SetCaptainRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await captaincyService.SetAsync(request.PlayerId, request.Vice, apply, cancellationToken);
        return result.ToGetResult<CaptaincyChange, CaptaincyChangeResponse>(change => change.Adapt<CaptaincyChangeResponse>());
    }
}
