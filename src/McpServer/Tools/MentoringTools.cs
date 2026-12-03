using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MentoringTools
{
    [McpServerTool(Name = "get_mentoring_groups")]
    [Description("Get the user's first-team mentoring groups from their running Football Manager 27 save, read live " +
                 "from the game. Read-only. Returns the most players a group can hold (maxGroupSize) and each group " +
                 "(id, name) with its members: player id, name, age, influence (the squad hierarchy standing, e.g. " +
                 "'Team Leader', 'Highly Influential Player', 'Influential Player', 'Others'), mentoringEffect (the " +
                 "game's value for him in the group: 0 for the senior members seen so far, 1-3 for younger members " +
                 "it influences), social group, personality and leadership (1-20). Mentoring passes the senior " +
                 "players' personality traits and some hidden attributes to the younger ones, so a group works best " +
                 "led by influential players with a good personality. Fails with a 503 when the game isn't running " +
                 "or no save is loaded.")]
    public static async Task<string> GetMentoringGroups(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/mentoring");
        return await response.ReadContentOrError();
    }
}
