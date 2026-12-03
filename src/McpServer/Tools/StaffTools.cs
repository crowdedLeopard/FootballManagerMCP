using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class StaffTools
{
    [McpServerTool(Name = "get_staff")]
    [Description("Get the user's club staff from their running Football Manager 27 save, read live from the game. " +
                 "Read-only. Returns the total, the game's line on open positions, and per department (Coaching, " +
                 "Medical, Recruitment) how many staff the club has, the board's limit (maxAllowed; a count at or over " +
                 "it means the board won't allow another hire there) and the vacancies the staff screen lists (e.g. " +
                 "'Director of Football'). Then every staff member (board members and the user's manager included): " +
                 "id, name, age, job, club, nation, roles (each role the game rates him for, 2-20 as its staff role " +
                 "stars, relative to staff at the club's level, best first) and attributes (1-20): Attacking, " +
                 "Defending, Fitness, Goalkeeping, Tactical, Technical, WorkingWithYoungsters (coaching); Adaptability, " +
                 "Determination, ManManagement, Motivating (mental); JudgingPlayerAbility, JudgingPlayerPotential, " +
                 "JudgingStaffAbility, Negotiating, TacticalKnowledge, DataAnalysis (knowledge); Physiotherapy, " +
                 "SportsScience (medical). Staff responsibilities (who handles training, contracts, ...) aren't read. " +
                 "The weekly Staffing Advice in get_inbox names the hires the assistant recommends. Fails with a 503 " +
                 "when the game isn't running or no save is loaded.")]
    public static async Task<string> GetStaff(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/staff");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "search_staff")]
    [Description("Find staff for a role over the whole game database with the game's staff search (its staff search " +
                 "screen), in the user's running game, and return the best for the role. By default a dry run: it " +
                 "checks the request and changes nothing. Running it (apply=true) replaces the filter the user's staff " +
                 "search screen holds, so only do that once the user has agreed. The game's search is filtered by role " +
                 "(and, with unemployedOnly, staff without a club); up to its first 400 results are read and checked " +
                 "against maxAge, minRoleRating and minAttributes here, then sorted by the role's rating. Each comes " +
                 "as get_staff gives a staff member (club and job now, roles with ratings, attributes); ratings are " +
                 "the game's role stars relative to the user's club. The answer has found (the game's count), checked " +
                 "and matching. Staff at other clubs need an approach (compensation may be due); those without a club " +
                 "can be offered a contract. Check get_staff for the board's limits first. Refused while a match is " +
                 "being played.")]
    public static async Task<string> SearchStaff(
        IHttpClientFactory httpFactory,
        [Description("The role: Manager, AssistantManager, HeadOfYouthDevelopment, Coach, GoalkeepingCoach, " +
                     "SetPieceCoach, FitnessCoach, HeadPerformanceAnalyst, PerformanceAnalyst, DirectorOfFootball, " +
                     "TechnicalDirector, Scout, RecruitmentAnalyst, LoanManager, Physio, SportsScientist.")]
        string role,
        [Description("Only staff without a club, free to sign. Without it the game's list of everyone who fits the " +
                     "role can run to thousands, of which only the first 400 are checked.")]
        bool unemployedOnly = false,
        [Description("The oldest age.")]
        int? maxAge = null,
        [Description("The lowest rating (2-20) in the role.")]
        int? minRoleRating = null,
        [Description("Lowest attribute values, by the names get_staff uses, e.g. {\"JudgingPlayerAbility\": 10, " +
                     "\"Negotiating\": 8}.")]
        Dictionary<string, int>? minAttributes = null,
        [Description("At most this many staff in the answer (1-50), 20 by default.")]
        int? limit = null,
        [Description("False (the default) only checks. True runs the search in the game, replacing the staff search " +
                     "screen's filter: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/staff/search?apply={apply.ToString().ToLowerInvariant()}",
            new { role, unemployedOnly, maxAge, minRoleRating, minAttributes, limit });
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "shortlist_staff")]
    [Description("Put staff on the user's staff shortlist in their running game, as each one's 'Add To Staff " +
                 "Shortlist' menu does. Each must be among the results of the game's staff search, so run " +
                 "search_staff (apply=true) for their role first; one not found there comes back 'not found' with a " +
                 "note. By default a dry run: each comes back 'planned', 'already shortlisted', 'not found' or 'not " +
                 "offered', changing nothing. Only call again with apply=true once the user has agreed; each is then " +
                 "'added' (read back on the shortlist) or 'not added'. Refused while a match is being played.")]
    public static async Task<string> ShortlistStaff(
        IHttpClientFactory httpFactory,
        [Description("Staff ids, as search_staff lists them (1-10).")]
        int[] staffIds,
        [Description("How long to keep them on the shortlist, as the game's menu words it: 'Indefinitely' (the " +
                     "default), '1 Month', '3 Months', '6 Months', '1 Year'.")]
        string? duration = null,
        [Description("False (the default) only checks. True adds them: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/staff/shortlist?apply={apply.ToString().ToLowerInvariant()}",
            new { staffIds, duration });
        return await response.ReadContentOrError();
    }
}
