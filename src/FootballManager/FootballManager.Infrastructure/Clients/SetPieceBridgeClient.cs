using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Tactics.SetPieces;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.SetPieces;

namespace FootballManager.Infrastructure.Clients;

// Set-piece takers in the active tactic: read from its set-piece record with the takers screen's contexts, changed
// with the events that screen and the penalties screen send for each button (add, remove, move up or down), aimed at
// the same record. The game's lists name players by database index; the squad maps those to the players' ids.
internal sealed class SetPieceBridgeClient(GameBridge bridge) : ISetPieceGameClient
{
    // The squad, once per request: by id, its name and database index.
    private Dictionary<int, (string Name, int Index)>? _squad;

    public async Task<SetPieceTakers> GetTakersAsync(CancellationToken cancellationToken = default)
    {
        var squad = await SquadAsync(cancellationToken);
        var takers = new SetPieceTakers();

        foreach (var side in new[] { SetPieceSide.Left, SetPieceSide.Right })
        {
            // One read per side, across every value of the screen's dropdown.
            var answers = await bridge.GetListAsync<BridgeSetPieceValuesDto>(
                OnTactic()
                    .Each(SetPieceConstants.TypeContext, 0, 6)
                    .Context(SetPieceConstants.SideContext, (long)SetPieceConstants.SideValue(side))
                    .Context(SetPieceConstants.ScenarioContext, (long)SetPieceConstants.Attacking)
                    .Props([SetPieceConstants.TakersForSide]),
                cancellationToken);

            foreach (var kind in Enum.GetValues<SetPieceKind>())
            {
                var data = answers.Items
                    .Select(item => item.Values.TakersForSide)
                    .FirstOrDefault(value => value?.SetPieceType == SetPieceConstants.DropdownValue(kind));

                takers.Lists.Add(new SetPieceTakerList { Kind = kind, Side = side, Takers = Takers(data?.SetPieceTakerList, squad) });
            }
        }

        takers.PenaltyTakers = Takers(await ReadPenaltiesAsync(cancellationToken), squad);
        return takers;
    }

    public async Task<List<SetPieceTaker>> GetTakerListAsync(SetPieceKind kind, SetPieceSide side, CancellationToken cancellationToken = default)
    {
        var squad = await SquadAsync(cancellationToken);
        return Takers((await ReadSideAsync(kind, side, cancellationToken)).SetPieceTakerList, squad);
    }

    public async Task<List<SetPieceTaker>> GetPenaltyTakersAsync(CancellationToken cancellationToken = default)
    {
        var squad = await SquadAsync(cancellationToken);
        return Takers(await ReadPenaltiesAsync(cancellationToken), squad);
    }

    public async Task<Dictionary<int, string>> GetSquadAsync(CancellationToken cancellationToken = default)
    {
        return (await SquadAsync(cancellationToken)).ToDictionary(player => player.Key, player => player.Value.Name);
    }

    public async Task SendTakerStepAsync(SetPieceKind kind, SetPieceSide side, TakerStep step, CancellationToken cancellationToken = default)
    {
        var squad = await SquadAsync(cancellationToken);
        var type = (await ReadSideAsync(kind, side, cancellationToken)).SetPieceTacticalType;
        var sideValue = SetPieceConstants.SideValue(side);

        var (name, data) = step.Action switch
        {
            TakerAction.Add => (
                side == SetPieceSide.Left ? SetPieceConstants.AddLeft : SetPieceConstants.AddRight,
                (object)new[] { Row(type, SetPieceConstants.AddedSide, Index(squad, step.PlayerId)) }),
            TakerAction.Remove => (SetPieceConstants.Remove, Row(type, sideValue, step.Place)),
            _ => (SetPieceConstants.Move, new Dictionary<string, object>
            {
                ["Element"] = Row(type, sideValue, step.Place),
                ["ElementIndex"] = step.ToPlace
            })
        };

        await SendAsync(name, step.PlayerId, data, cancellationToken);
    }

    public Task SendPenaltyStepAsync(TakerStep step, CancellationToken cancellationToken = default)
    {
        var (name, data) = step.Action switch
        {
            TakerAction.Add => (SetPieceConstants.AddPenalty, (object)new[] { Player }),
            TakerAction.Remove => (SetPieceConstants.RemovePenalty, PenaltyRow(step.Place)),
            _ => (SetPieceConstants.MovePenalty, new Dictionary<string, object>
            {
                ["Element"] = PenaltyRow(step.Place),
                ["ElementIndex"] = step.ToPlace
            })
        };

        return SendAsync(name, step.PlayerId, data, cancellationToken);
    }

    // The player, as the plugin builds the event's record from the context resolved for him.
    private const string Player = "%" + SetPieceConstants.PlayerContext;

    // A taker row as the events carry it. The side is the game's unsigned number ("u:" for the plugin).
    private static Dictionary<string, object> Row(int type, int side, int index) => new()
    {
        ["SetPieceType"] = type,
        ["SetPieceSide"] = $"u:{side.ToString(CultureInfo.InvariantCulture)}",
        ["Index"] = index,
        ["player"] = Player
    };

    private static Dictionary<string, object> PenaltyRow(int index) => new() { ["Index"] = index, ["player"] = Player };

    private Task SendAsync(string eventName, int playerId, object data, CancellationToken cancellationToken)
    {
        var query = BridgeQuery.FromHuman()
            .Base(SetPieceConstants.Record)
            .Context(TacticConstants.TacticFlag, true)
            .WithHumanAndTeam()
            .Ref(SetPieceConstants.PlayerContext, $"{TacticConstants.SquadPath}[{GameConstants.UniqueId}={playerId.ToString(CultureInfo.InvariantCulture)}]");

        return bridge.WriteAsync<JsonElement>(
            query.ToWrite("/native", ("event", eventName), ("data", JsonSerializer.Serialize(data)), ("template", "none")),
            cancellationToken);
    }

    private async Task<BridgeTakersForSideDto> ReadSideAsync(SetPieceKind kind, SetPieceSide side, CancellationToken cancellationToken)
    {
        var answer = await bridge.GetRecordAsync<BridgeSetPieceValuesDto>(
            OnTactic()
                .Context(SetPieceConstants.TypeContext, (long)SetPieceConstants.DropdownValue(kind))
                .Context(SetPieceConstants.SideContext, (long)SetPieceConstants.SideValue(side))
                .Context(SetPieceConstants.ScenarioContext, (long)SetPieceConstants.Attacking)
                .Props([SetPieceConstants.TakersForSide]),
            cancellationToken);

        return answer.Values.TakersForSide
               ?? throw new GameUnavailableException($"The game didn't send the {kind} takers ({side}) in time.");
    }

    private async Task<List<BridgeSetPieceTakerDto>?> ReadPenaltiesAsync(CancellationToken cancellationToken)
    {
        var answer = await bridge.GetRecordAsync<BridgeSetPieceValuesDto>(
            OnTactic().Props([SetPieceConstants.PenaltyTakers]), cancellationToken);

        return answer.Values.PenaltyTakers;
    }

    private static BridgeQuery OnTactic()
    {
        return BridgeQuery.FromHuman().Base(TacticConstants.Tactic).Context(TacticConstants.TacticFlag, true).WithHumanAndTeam();
    }

    private async Task<Dictionary<int, (string Name, int Index)>> SquadAsync(CancellationToken cancellationToken)
    {
        if (_squad is not null)
        {
            return _squad;
        }

        var squad = await bridge.GetSquadAsync<Dictionary<string, JsonElement>>([GameConstants.UniqueId, GameConstants.Name], cancellationToken);
        _squad = [];

        foreach (var item in squad.Items)
        {
            if (item.Source?.Index is { } index &&
                item.Values.TryGetValue(GameConstants.UniqueId, out var id) && id.ValueKind == JsonValueKind.Number &&
                item.Values.TryGetValue(GameConstants.Name, out var name) && name.ValueKind == JsonValueKind.String)
            {
                _squad[id.GetInt32()] = (name.GetString()!.Trim(), index);
            }
        }

        return _squad;
    }

    private static int Index(Dictionary<int, (string Name, int Index)> squad, int playerId)
    {
        return squad.TryGetValue(playerId, out var player)
            ? player.Index
            : throw new ArgumentException($"No first-team player has id {playerId}.", nameof(playerId));
    }

    // In the list's order; a player the squad doesn't have keeps his place, with no id.
    private static List<SetPieceTaker> Takers(List<BridgeSetPieceTakerDto>? rows, Dictionary<int, (string Name, int Index)> squad)
    {
        return (rows ?? [])
            .OrderBy(row => row.Index)
            .Select(row =>
            {
                var match = squad.FirstOrDefault(player => player.Value.Index == row.Player?.Index);
                return match.Value.Name is null
                    ? new SetPieceTaker { Name = $"(not in the squad, database index {row.Player?.Index})" }
                    : new SetPieceTaker { PlayerId = match.Key, Name = match.Value.Name };
            })
            .ToList();
    }
}
