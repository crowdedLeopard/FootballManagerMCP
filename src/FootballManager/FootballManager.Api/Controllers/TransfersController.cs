using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.Transfers;
using FootballManager.Api.Responses.Transfers;
using FootballManager.Application.Services;
using FootballManager.Domain.Scouting;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class TransfersController(ITransferStatusService transferStatusService) : ControllerBase
{
    /// <summary>
    /// Sets the transfer status and/or loan status of players of the user's club, through each player's own
    /// "Transfer" menu in the game; only with apply=true and the dry run's count of players (expectedPlayers).
    /// </summary>
    [HttpPost("status")]
    public async Task<Results<Ok<TransferStatusChangesResponse>, BadRequest, NotFound, ProblemHttpResult>> SetStatusAsync(
        [FromBody] SetTransferStatusRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await transferStatusService.SetAsync(
            request.PlayerIds, request.TransferStatus, request.LoanStatus, request.ExpectedPlayers, apply, cancellationToken);

        return result.ToGetResult<TransferStatusChanges, TransferStatusChangesResponse>(c => c.Adapt<TransferStatusChangesResponse>());
    }
}
