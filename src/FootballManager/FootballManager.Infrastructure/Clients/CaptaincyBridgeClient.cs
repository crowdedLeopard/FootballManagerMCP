using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Scouting;

namespace FootballManager.Infrastructure.Clients;

// The club captain and vice-captain: read from the user's team, changed through the team's own "Change Captain" and
// "Change Vice Captain" menus (game.Action for the team), whose entries are the squad's players. Each entry sends its
// own event with the payload the game built for it; the menu's confirmation dialog is the game asking the user first.
internal sealed class CaptaincyBridgeClient(GameBridge bridge) : ICaptaincyGameClient
{
    public async Task<Captaincy> GetCaptaincyAsync(CancellationToken cancellationToken = default)
    {
        var values = (await bridge.GetRecordAsync<Dictionary<string, JsonElement>>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props(CaptaincyConstants.Properties), cancellationToken)).Values;

        return new Captaincy
        {
            Captain = Player(values, CaptaincyConstants.CaptainId, CaptaincyConstants.CaptainName),
            ViceCaptain = Player(values, CaptaincyConstants.ViceCaptainId, CaptaincyConstants.ViceCaptainName)
        };
    }

    public async Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default)
    {
        var squad = await bridge.GetSquadAsync<Dictionary<string, JsonElement>>([GameConstants.UniqueId, GameConstants.Name], cancellationToken);
        var players = new Dictionary<int, string>();

        foreach (var player in squad.Items.Select(item => item.Values))
        {
            if (player.TryGetValue(GameConstants.UniqueId, out var id) && id.ValueKind == JsonValueKind.Number &&
                player.TryGetValue(GameConstants.Name, out var name) && name.ValueKind == JsonValueKind.String)
            {
                players[id.GetInt32()] = name.GetString()!.Trim();
            }
        }

        return players;
    }

    public async Task<List<CaptaincyChoice>> GetChoicesAsync(bool vice, CancellationToken cancellationToken = default)
    {
        var menu = await bridge.GetRecordAsync<BridgeMenuDto>(OnMenu(vice).Props([ScoutingConstants.MenuItems]), cancellationToken);
        var entries = menu.Values.Items.FirstOrDefault()?.ChildList ?? [];

        return entries.Select((entry, index) =>
            {
                var text = entry.Text ?? entry.RowData?.Text ?? string.Empty;
                return new CaptaincyChoice
                {
                    Index = index,
                    Name = Strip(text),
                    Event = entry.Event ?? entry.RowData?.Event ?? 0,
                    Selected = text.EndsWith(CaptaincyConstants.Selected, StringComparison.Ordinal),
                    Unavailable = text.EndsWith(CaptaincyConstants.Unavailable, StringComparison.Ordinal) || entry.Disabled == true,
                    Warning = (entry.ActionData ?? entry.RowData?.ActionData)?.ConfirmationDialogData?.Description
                };
            })
            .Where(choice => choice.Name.Length > 0)
            .ToList();
    }

    public Task PickAsync(bool vice, CaptaincyChoice choice, CancellationToken cancellationToken = default)
    {
        if (choice.Event == 0)
        {
            throw new ArgumentException($"The menu's entry for {choice.Name} sends nothing.", nameof(choice));
        }

        var payload = $"@{ScoutingConstants.MenuItems}[0].ChildList.{choice.Index.ToString(CultureInfo.InvariantCulture)}.ActionData";

        return bridge.WriteAsync<JsonElement>(
            OnMenu(vice).ToWrite("/native",
                ("event", choice.Event.ToString(CultureInfo.InvariantCulture)), ("field", $"Data:{payload}"), ("template", "none")),
            cancellationToken);
    }

    private static BridgeQuery OnMenu(bool vice)
    {
        return BridgeQuery.FromGame()
            .Base(ScoutingConstants.Action)
            .Context(ScoutingConstants.ActionId, vice ? CaptaincyConstants.ViceCaptainAction : CaptaincyConstants.CaptainAction)
            .RefList(ScoutingConstants.Records, GameConstants.HumanRoot, CaptaincyConstants.Team)
            .WithHumanAndTeam();
    }

    // "Danny Sullivan (Selected)" is Danny Sullivan.
    private static string Strip(string text)
    {
        foreach (var mark in new[] { CaptaincyConstants.Selected, CaptaincyConstants.Unavailable })
        {
            if (text.EndsWith(mark, StringComparison.Ordinal))
            {
                return text[..^mark.Length].Trim();
            }
        }

        return text.Trim();
    }

    private static CaptaincyPlayer? Player(Dictionary<string, JsonElement> values, string id, string name)
    {
        var text = values.TryGetValue(name, out var n) && n.ValueKind == JsonValueKind.String ? n.GetString()?.Trim() : null;

        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        return new CaptaincyPlayer
        {
            PlayerId = values.TryGetValue(id, out var i) && i.ValueKind == JsonValueKind.Number ? i.GetInt32() : null,
            Name = text
        };
    }
}
