using System.ComponentModel;
using System.Net.Http.Json;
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

    [McpServerTool(Name = "set_mentoring_group")]
    [Description("Add players to and/or remove players from one of the user's mentoring groups in their running game, " +
                 "as confirming the game's group editor does. Checked first: the group must exist, a removed player " +
                 "must be in it, an added player must be in the first-team squad and in no other group (remove him " +
                 "from that one first), and the group can't go over the game's maximum size or be left empty. By " +
                 "default a dry run: it shows the group's members now (membersFrom), after (membersTo), and who is " +
                 "added and removed, changing nothing. Only call again with apply=true once the user has agreed; the " +
                 "answer then says whether the group read back holds exactly the new members (done). To move a player " +
                 "between groups, remove him from one, then add him to the other. Creating, renaming and deleting " +
                 "groups isn't supported. Refused while a match is being played.")]
    public static async Task<string> SetMentoringGroup(
        IHttpClientFactory httpFactory,
        [Description("The group's id, as get_mentoring_groups lists it (1, 2, ...).")]
        int groupId,
        [Description("Player ids to add, as get_squad or get_mentoring_groups list them.")]
        int[]? add = null,
        [Description("Player ids to remove.")]
        int[]? remove = null,
        [Description("False (the default) only checks and plans. True makes the change: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/mentoring/groups/{groupId}?apply={apply.ToString().ToLowerInvariant()}",
            new { add = add ?? [], remove = remove ?? [] });
        return await response.ReadContentOrError();
    }
}
