using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.SetPieces;
using FootballManager.Api.Responses.SetPieces;
using FootballManager.Application.Services;
using FootballManager.Domain.Tactics.SetPieces;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/set-pieces")]
public class SetPiecesController(ISetPieceService setPieceService) : ControllerBase
{
    /// <summary>Who takes the team's corners, free kicks, throw-ins and penalties in the active tactic, read live from the game.</summary>
    [HttpGet]
    public async Task<Results<Ok<SetPieceTakersResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await setPieceService.GetTakersAsync(cancellationToken);
        return result.ToGetResult<SetPieceTakers, SetPieceTakersResponse>(takers => takers.Adapt<SetPieceTakersResponse>());
    }

    /// <summary>
    /// Sets a set piece's takers from one side, or both, first choice first; a dry run with the planned steps unless
    /// apply=true, each list read back once changed.
    /// </summary>
    [HttpPut("takers")]
    public async Task<Results<Ok<SetPieceTakersChangeResponse>, BadRequest, NotFound, ProblemHttpResult>> SetTakersAsync(
        [FromBody] SetSetPieceTakersRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await setPieceService.SetTakersAsync(request.Kind, request.Side, request.PlayerIds, apply, cancellationToken);
        return result.ToGetResult<SetPieceTakersChange, SetPieceTakersChangeResponse>(change => change.Adapt<SetPieceTakersChangeResponse>());
    }

    /// <summary>Sets the penalty takers, first choice first, as the takers endpoint does.</summary>
    [HttpPut("penalties")]
    public async Task<Results<Ok<SetPieceTakersChangeResponse>, BadRequest, NotFound, ProblemHttpResult>> SetPenaltyTakersAsync(
        [FromBody] SetPenaltyTakersRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await setPieceService.SetPenaltyTakersAsync(request.PlayerIds, apply, cancellationToken);
        return result.ToGetResult<SetPieceTakersChange, SetPieceTakersChangeResponse>(change => change.Adapt<SetPieceTakersChangeResponse>());
    }
}
