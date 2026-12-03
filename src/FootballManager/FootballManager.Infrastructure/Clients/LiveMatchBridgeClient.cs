using System.Reflection;
using System.Text.Json.Serialization;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Matches;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the match open in the game through the MCPFM plugin's generic /get, from the record the match screen binds as
// "Match". Nothing here changes the game, and the plugin needs nothing new: the match screen's own properties carry
// the score, clock, both teams' numbers and every player's condition and rating as the engine plays.
internal sealed class LiveMatchBridgeClient(GameBridge bridge) : ILiveMatchGameClient
{
    // A squad's player rows read every field of the player stats DTO by its own name, plus who and where.
    private static readonly string[] PlayerProps = typeof(BridgeLivePlayerDto)
        .GetProperties()
        .Where(property => property.CanWrite)
        .Select(property => property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name)
        .ToArray();

    public async Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default)
    {
        BridgeLiveMatchDto header;

        try
        {
            header = (await bridge.GetRecordAsync<BridgeLiveMatchDto>(
                BridgeQuery.FromLiveMatch().WithHumanAndTeam().Props(LiveMatchConstants.Header), cancellationToken)).Values;
        }
        catch (GameUnavailableException exception) when (exception.Message.Contains(LiveMatchConstants.NoRootMessage))
        {
            return null;
        }

        // A match the user only watches is read from the home side.
        var isHome = header.InvolvesHumanTeam == false || header.IsHomeTeamHuman != false;

        var ours = SideAsync(isHome, cancellationToken);
        var theirs = SideAsync(!isHome, cancellationToken);
        var ourPlayers = PlayersAsync(isHome, cancellationToken);
        var theirPlayers = PlayersAsync(!isHome, cancellationToken);
        var states = StatesAsync(cancellationToken);
        var incidents = IncidentsAsync(cancellationToken);
        var homeNames = NamedIncidentsAsync(isHome: true, cancellationToken);
        var awayNames = NamedIncidentsAsync(isHome: false, cancellationToken);
        var dugout = DugoutAsync(cancellationToken);

        await Task.WhenAll(ours, theirs, ourPlayers, theirPlayers, states, incidents, homeNames, awayNames, dugout);

        var stateById = (await states)
            .Where(state => state.Id is not null)
            .GroupBy(state => state.Id!.Value)
            .ToDictionary(group => group.Key, group => group.First());

        return new LiveMatch
        {
            TeamName = (isHome ? header.HomeTeamName : header.AwayTeamName) ?? string.Empty,
            Opponent = (isHome ? header.AwayTeamName : header.HomeTeamName) ?? string.Empty,
            Competition = header.Competition,
            Venue = isHome ? Venue.Home : Venue.Away,
            GoalsFor = isHome ? header.HomeScore : header.AwayScore,
            GoalsAgainst = isHome ? header.AwayScore : header.HomeScore,
            MatchTime = header.Time,
            PlaybackTime = header.PlaybackTime,
            Period = header.Period,
            IsFinished = header.HasFinalResult == true,
            PossessionLastFiveMinutes = (await ours).LastFiveMinutesPossession,
            PerformanceSummary = string.IsNullOrWhiteSpace(header.PerformanceSummary) ? null : header.PerformanceSummary,
            TeamStats = (await ours).Stats.Adapt<TeamMatchStats?>(),
            OpponentStats = (await theirs).Stats.Adapt<TeamMatchStats?>(),
            Incidents = Incidents(await incidents, [.. await homeNames, .. await awayNames], isHome),
            Dugout = (await dugout)
                .Where(note => !string.IsNullOrWhiteSpace(note.Text))
                .Select(note => new DugoutNote { Minute = note.Minute, Text = note.Text!.Trim() })
                .ToList(),
            Players = (await ourPlayers).Select(player => Player(player, stateById, withStats: true)).ToList(),
            OpponentPlayers = (await theirPlayers).Select(player => Player(player, stateById, withStats: false)).ToList()
        };
    }

    private async Task<BridgeLiveSideDto> SideAsync(bool isHome, CancellationToken cancellationToken)
    {
        var side = await bridge.GetRecordAsync<BridgeLiveSideDto>(
            BridgeQuery.FromLiveMatch().Context(MatchConstants.IsHomeTeam, isHome).Props(LiveMatchConstants.Side),
            cancellationToken);

        return side.Values;
    }

    private async Task<List<BridgeLivePlayerDto>> PlayersAsync(bool isHome, CancellationToken cancellationToken)
    {
        var players = await bridge.GetListAsync<BridgeLivePlayerDto>(
            BridgeQuery.FromLiveMatch()
                .List(isHome ? LiveMatchConstants.HomePlayers : LiveMatchConstants.AwayPlayers)
                .Props(PlayerProps),
            cancellationToken,
            gapsExpected: true);

        return players.Items.Select(item => item.Values).ToList();
    }

    private async Task<List<BridgeMatchPlayerStateDto>> StatesAsync(CancellationToken cancellationToken)
    {
        var states = await bridge.GetListAsync<BridgeMatchPlayerStateDto>(
            BridgeQuery.FromLiveMatch().List(LiveMatchConstants.MatchPlayers).Props(LiveMatchConstants.PlayerState),
            cancellationToken,
            gapsExpected: true);

        return states.Items.Select(item => item.Values).ToList();
    }

    private async Task<List<BridgeLiveIncidentDto>> IncidentsAsync(CancellationToken cancellationToken)
    {
        var incidents = await bridge.GetListAsync<BridgeLiveIncidentDto>(
            BridgeQuery.FromLiveMatch()
                .Context(MatchConstants.ShowAllEventTypes, true)
                .List(LiveMatchConstants.Incidents)
                .Props(LiveMatchConstants.IncidentProps),
            cancellationToken,
            gapsExpected: true);

        return incidents.Items.Select(item => item.Values).ToList();
    }

    private async Task<List<BridgeNamedIncidentDto>> NamedIncidentsAsync(bool isHome, CancellationToken cancellationToken)
    {
        var incidents = await bridge.GetListAsync<BridgeNamedIncidentDto>(
            BridgeQuery.FromLiveMatch()
                .Context(MatchConstants.IsHomeTeam, isHome)
                .List(LiveMatchConstants.NamedIncidents)
                .Props(LiveMatchConstants.NamedIncidentProps),
            cancellationToken,
            gapsExpected: true);

        return incidents.Items.Select(item => item.Values).ToList();
    }

    private async Task<List<BridgeDugoutEventDto>> DugoutAsync(CancellationToken cancellationToken)
    {
        var events = await bridge.GetListAsync<BridgeDugoutEventDto>(
            BridgeQuery.FromLiveMatch().WithHumanAndTeam().List(LiveMatchConstants.Dugout).Props(LiveMatchConstants.DugoutProps),
            cancellationToken,
            gapsExpected: true);

        return events.Items.Select(item => item.Values).ToList();
    }

    // Each incident named by its code: the codes seen so far, else the match screen's name for an incident of the same
    // player and minute, else left unknown with its code.
    private static List<LiveMatchIncident> Incidents(
        List<BridgeLiveIncidentDto> incidents, List<BridgeNamedIncidentDto> named, bool isHome)
    {
        var namesByCode = new Dictionary<int, string>(LiveMatchConstants.IncidentNames);

        foreach (var incident in incidents.Where(i => i.Code is { } code && !namesByCode.ContainsKey(code)))
        {
            var minute = Minute(incident.Minute);
            var match = named.FirstOrDefault(n =>
                n.Player == incident.Player && !string.IsNullOrWhiteSpace(n.Type) &&
                (n.Minutes ?? "").Split(',').Select(m => m.Trim()).Contains(minute));

            if (match is not null)
            {
                namesByCode[incident.Code!.Value] = match.Type!;
            }
        }

        return incidents
            .Select(incident =>
            {
                var name = incident.Code is { } code ? namesByCode.GetValueOrDefault(code) : null;

                return new LiveMatchIncident
                {
                    Type = name ?? "Unknown",
                    Code = name is null ? incident.Code : null,
                    IsOurs = incident.Side == (isHome ? 0 : 1),
                    Minute = incident.Minute,
                    Player = incident.Player,
                    SecondPlayer = incident.SecondPlayer == incident.Player ? null : incident.SecondPlayer
                };
            })
            .ToList();
    }

    // "90+2'" as the named list writes it: "90+2".
    private static string Minute(string? minute)
    {
        return (minute ?? "").Trim().TrimEnd('\'', '’').Trim();
    }

    private static LiveMatchPlayer Player(
        BridgeLivePlayerDto player, IReadOnlyDictionary<int, BridgeMatchPlayerStateDto> states, bool withStats)
    {
        var state = player.Id is { } id ? states.GetValueOrDefault(id) : null;
        var onPitch = player.PlayerTeamSelectionIndex is >= 0;
        var cameOn = state?.SubbedOn == true;
        var minuteOff = state?.MinuteOff is > 0 ? state.MinuteOff : null;
        var played = onPitch || cameOn || minuteOff is not null;

        return new LiveMatchPlayer
        {
            PlayerId = player.Id,
            Name = player.Name,
            SquadNumber = state?.SquadNumber,
            Position = onPitch && player.PositionMask is { } mask ? PositionMasks.ToPosition(mask) : null,
            OnPitch = onPitch,
            CameOnAsSubstitute = cameOn,
            MinuteOn = cameOn && state?.MinuteOn is > 0 ? state.MinuteOn : null,
            MinuteOff = minuteOff,
            Rating = !played ? null : state?.Rating is > 0 ? state.Rating : player.TotalRating is > 0 ? player.TotalRating : null,
            Condition = state?.Condition,
            ConditionText = state?.ConditionText,
            BodyLanguage = played ? state?.BodyLanguage : null,
            YellowCard = player.YellowCardedInMatch == true,
            RedCard = player.RedCardedInMatch == true || state?.RedCard == true,
            Injured = state?.InjuryType is > 0,
            Stats = withStats && played ? player.Adapt<BridgePlayerMatchStatsDto>().Adapt<PlayerMatchStats>() : null
        };
    }
}
