using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class CaptaincyTools
{
    [McpServerTool(Name = "get_captains")]
    [Description("Get the user's club captain and vice-captain (player id and name) from their running Football " +
                 "Manager 27 save. Read-only. When the captain is injured or not playing, the vice-captain leads the " +
                 "team in his place. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetCaptains(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/captaincy");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "set_captain")]
    [Description("Make a player the club captain, or the vice-captain, in the user's running game, as the team's " +
                 "'Change Captain' / 'Change Vice Captain' menu does. This is the permanent club captaincy: replacing a " +
                 "captain can upset him and the squad, and the game's own confirmation text comes back as 'warning'. " +
                 "By default a dry run: it shows who holds the role (from), the pick (to) and that warning, changing " +
                 "nothing. Only call again with apply=true once the user has seen the warning and agreed; the answer " +
                 "then says whether the game shows the change (done). A player the menu marks unavailable (out on " +
                 "loan) is refused. Refused while a match is being played.")]
    public static async Task<string> SetCaptain(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, as get_squad lists him.")]
        int playerId,
        [Description("True to make him vice-captain instead of captain.")]
        bool vice = false,
        [Description("False (the default) only checks and shows the game's warning. True makes the change: only once " +
                     "the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/captaincy?apply={apply.ToString().ToLowerInvariant()}",
            new { playerId, vice });
        return await response.ReadContentOrError();
    }
}
