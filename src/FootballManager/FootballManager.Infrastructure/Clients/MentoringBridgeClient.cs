using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Mentoring;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Clients;

// The user's mentoring groups through the plugin's generic reads: the groups, then each group's players. A group's
// members change as the game's group editor confirms them: one EventFmxEditMentoringGroup on the group, carrying its
// whole new member list (each player as his record, passed in as a ref context).
internal sealed class MentoringBridgeClient(GameBridge bridge) : IMentoringGameClient
{
    public async Task<MentoringGroups> GetGroupsAsync(CancellationToken cancellationToken = default)
    {
        var groups = await bridge.GetListAsync<Dictionary<string, JsonElement>>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(MentoringConstants.Groups).Props(MentoringConstants.GroupProperties),
            cancellationToken,
            gapsExpected: true);

        var result = new MentoringGroups();
        var index = 0;

        foreach (var group in groups.Items.Select(item => item.Values))
        {
            var players = await bridge.GetListAsync<Dictionary<string, JsonElement>>(
                BridgeQuery.FromHuman().WithHumanAndTeam().List(MentoringConstants.Players(index)).Props(MentoringConstants.PlayerProperties),
                cancellationToken,
                gapsExpected: true);

            result.MaxGroupSize ??= Int(group, MentoringConstants.MaxSize);
            result.Groups.Add(new MentoringGroup
            {
                Id = Int(group, MentoringConstants.Id) ?? index + 1,
                Name = Text(group, MentoringConstants.Name) ?? $"Group {index + 1}",
                Members = players.Items
                    .Select(item => item.Values)
                    .Select(player => new MentoringMember
                    {
                        PlayerId = Int(player, MentoringConstants.Id),
                        Name = Text(player, MentoringConstants.Name) ?? string.Empty,
                        Age = Int(player, MentoringConstants.Age),
                        Influence = Text(player, MentoringConstants.Influence),
                        MentoringEffect = Int(player, MentoringConstants.Effect),
                        SocialGroup = Text(player, MentoringConstants.SocialGroup)?.Trim('(', ')', ' '),
                        Personality = Text(player, MentoringConstants.Personality),
                        Leadership = Int(player, MentoringConstants.Leadership)
                    })
                    .Where(member => member.Name.Length > 0)
                    .ToList()
            });

            index++;
        }

        return result;
    }

    public async Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default)
    {
        var squad = await bridge.GetSquadAsync<Dictionary<string, JsonElement>>([MentoringConstants.Id, MentoringConstants.Name], cancellationToken);
        var players = new Dictionary<int, string>();

        foreach (var player in squad.Items.Select(item => item.Values))
        {
            if (Int(player, MentoringConstants.Id) is { } id && Text(player, MentoringConstants.Name) is { } name)
            {
                players[id] = name;
            }
        }

        return players;
    }

    public Task SetMembersAsync(int groupId, IReadOnlyList<int> playerIds, CancellationToken cancellationToken = default)
    {
        var query = BridgeQuery.FromHuman().Base(MentoringConstants.Group(groupId)).WithHumanAndTeam();
        var members = new List<string>();

        for (var i = 0; i < playerIds.Count; i++)
        {
            var context = $"{MentoringConstants.MemberContext}{i}";
            query.Ref(context, MentoringConstants.SquadPlayer(playerIds[i]));
            members.Add($"%{context}");
        }

        return bridge.WriteAsync<JsonElement>(
            query.ToWrite("/native",
                ("event", MentoringConstants.EditEvent),
                ("data", JsonSerializer.Serialize(members)),
                ("template", "none")),
            cancellationToken);
    }

    // Numbers, also as the text some attributes come as ("14").
    private static int? Int(Dictionary<string, JsonElement> values, string key)
    {
        if (!values.TryGetValue(key, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetInt32(out var number) => number,
            JsonValueKind.String when int.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) => parsed,
            _ => null
        };
    }

    private static string? Text(Dictionary<string, JsonElement> values, string key)
    {
        return values.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.String &&
               value.GetString() is { } text && !string.IsNullOrWhiteSpace(text)
            ? text.Trim()
            : null;
    }
}
