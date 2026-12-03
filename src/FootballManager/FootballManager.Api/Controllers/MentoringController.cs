using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Mentoring;
using FootballManager.Application.Services;
using FootballManager.Domain.Mentoring;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class MentoringController(IMentoringService mentoringService) : ControllerBase
{
    /// <summary>The user's mentoring groups, read live from the game, with each member's standing in the squad.</summary>
    [HttpGet]
    public async Task<Results<Ok<MentoringGroupsResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await mentoringService.GetGroupsAsync(cancellationToken);
        return result.ToGetResult<MentoringGroups, MentoringGroupsResponse>(groups => groups.Adapt<MentoringGroupsResponse>());
    }
}
