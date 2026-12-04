using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class SquadTools
{
    [McpServerTool(Name = "get_squad")]
    [Description("Get the user's first-team squad from their running Football Manager 27 save, read live from the game. " +
                 "For each player: FM id, name, age, positions, best role, personality, morale, condition (%, absent " +
                 "while injured), match sharpness (%), injury status, average rating this season, and the statuses the " +
                 "game shows for them (its status icons), each with the game's English key, label and details: " +
                 "injuries and fitness tests, TransferListed, PlayerWaitingOnPromiseForHappiness (with the promise), " +
                 "Wanted (the clubs watching them), AvailableForReserveTeam, reactions to press conferences and team " +
                 "talks, needing a rest, language courses, and so on. Players on trial at the club are in the squad " +
                 "too, with trialUntil, the day their trial ends (end_trials lets them go). Every player has availability: " +
                 "available (false when out on loan, injured or serving a ban) with the reasons, loanOut (the club he is on " +
                 "loan at and the dates; such a player CAN NOT be picked, so never put him in an XI or on the bench), loanIn " +
                 "(his parent club, for players here on loan), injury and injuryReturn, and active bans. Optionally each " +
                 "player's visible attributes (1-20), grouped as technical, mental, physical and goalkeeping; a range " +
                 "like '11-14' means scouting is incomplete. Text values (positions, roles, morale, personality) are in " +
                 "the game's display language. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetSquad(
        IHttpClientFactory httpFactory,
        [Description("Include every player's visible attributes. A much larger answer (around 20 KB for a full squad), " +
                     "so only ask for it when attributes matter, e.g. picking a lineup or judging a player.")]
        bool includeAttributes = false,
        [Description("Include hidden data: personality attributes (professionalism, ambition, loyalty, pressure, " +
                     "temperament, ...) and current/potential ability. FM keeps these hidden on purpose and seeing them " +
                     "changes how the game is played, so you MUST ask the user and get their explicit agreement before " +
                     "setting this to true. Without FM's In-Game Editor the game masks them: they come back null and " +
                     "hiddenDataMasked is true.")]
        bool includeHidden = false,
        [Description("Include each player's numbers this season, all competitive matches together: appearances, " +
                     "minutes, goals, assists, xG, non-penalty xG, xG overperformance (goals minus xG; below zero means " +
                     "finishing below the chances' worth), xG per shot (chance quality), xA, shots per 90, shots on " +
                     "target, key passes, chances created and pass completion.")]
        bool includeStats = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}" +
                    $"&includeStats={includeStats.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/squad?{query}");
        return await response.ReadContentOrError();
    }
}
