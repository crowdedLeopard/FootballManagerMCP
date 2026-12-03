using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.Staff;
using FootballManager.Api.Responses.Staff;
using FootballManager.Application.Services;
using FootballManager.Domain.Staff;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class StaffController(IStaffService staffService) : ControllerBase
{
    /// <summary>The user's club staff, read live from the game: members with their roles and attributes, the board's
    /// limits per department and the open vacancies.</summary>
    [HttpGet]
    public async Task<Results<Ok<ClubStaffResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await staffService.GetStaffAsync(cancellationToken);
        return result.ToGetResult<ClubStaff, ClubStaffResponse>(staff => staff.Adapt<ClubStaffResponse>());
    }

    /// <summary>
    /// Runs the game's staff search for a role, replacing the filter its staff search screen held, and returns the best
    /// staff it found for the role. Checks the request first; runs only with apply=true.
    /// </summary>
    [HttpPut("search")]
    public async Task<Results<Ok<StaffSearchResponse>, BadRequest, NotFound, ProblemHttpResult>> SearchAsync(
        [FromBody] SearchStaffRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var criteria = new StaffSearchCriteria
        {
            Role = request.Role,
            UnemployedOnly = request.UnemployedOnly,
            MaxAge = request.MaxAge,
            MinRoleRating = request.MinRoleRating,
            MinAttributes = request.MinAttributes ?? [],
            Limit = request.Limit ?? 20
        };

        var result = await staffService.SearchAsync(criteria, apply, cancellationToken);
        return result.ToGetResult<StaffSearchResult, StaffSearchResponse>(search => search.Adapt<StaffSearchResponse>());
    }

    /// <summary>
    /// Puts staff from the staff search's results on the game's staff shortlist, as their "Add To Staff Shortlist" menu
    /// does; a dry run unless apply=true, each read back once sent.
    /// </summary>
    [HttpPut("shortlist")]
    public async Task<Results<Ok<StaffShortlistResponse>, BadRequest, NotFound, ProblemHttpResult>> ShortlistAsync(
        [FromBody] ShortlistStaffRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await staffService.ShortlistAsync(request.StaffIds, request.Duration, apply, cancellationToken);
        return result.ToGetResult<StaffShortlistResult, StaffShortlistResponse>(shortlist => shortlist.Adapt<StaffShortlistResponse>());
    }
}
