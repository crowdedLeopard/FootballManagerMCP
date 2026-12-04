using FootballManager.Application.Interfaces;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the squad through the MCPFM plugin. Which paths make up a player lives here, so new fields never need a plugin
// release.
internal sealed class SquadBridgeClient(GameBridge bridge, GameVocabulary vocabulary) : ISquadGameClient
{
    public async Task<Squad> GetSquadAsync(
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        CancellationToken cancellationToken = default)
    {
        var human = await bridge.GetRecordAsync<BridgeHumanDto>(
            BridgeQuery.FromHuman().Props([GameConstants.TeamName]), cancellationToken);

        var statusKeys = vocabulary.StatusKeysAsync(cancellationToken);
        var squad = await bridge.GetSquadAsync<BridgePlayerDto>(
            PlayerPaths(attributes, includeAbility, includeStats), cancellationToken);

        var teamName = human.Values.TeamName ?? string.Empty;
        var dtos = squad.Items.Select(p => p.Values).ToList();
        var players = dtos
            .BuildAdapter()
            .AddParameters(MappingConfig.StatusKeysParameter, await statusKeys)
            .AdaptToType<List<Player>>();

        for (var i = 0; i < players.Count; i++)
        {
            players[i].Availability = AvailabilityOf(dtos[i], teamName);
        }

        return new Squad { TeamName = teamName, Players = players };
    }

    // The squad lists players out on loan too: they play for LoanClub, on loan from the user's club.
    internal static PlayerAvailability AvailabilityOf(BridgePlayerDto player, string teamName)
    {
        var availability = new PlayerAvailability();
        var loanedFrom = Clean(player.LoanedFrom);
        var loanClub = Clean(player.LoanClub);

        if (loanedFrom is not null && loanClub is not null && string.Equals(loanedFrom, teamName, StringComparison.OrdinalIgnoreCase))
        {
            availability.LoanOut = new PlayerLoan { Club = loanClub, From = Clean(player.LoanStart), Until = Clean(player.LoanEnd) };
            availability.Reasons.Add($"On loan at {loanClub}" + (availability.LoanOut.Until is { } until ? $" until {until}" : ""));
        }
        else if (loanedFrom is not null && !string.Equals(loanedFrom, teamName, StringComparison.OrdinalIgnoreCase))
        {
            availability.LoanIn = new PlayerLoan { Club = loanedFrom, From = Clean(player.LoanStart), Until = Clean(player.LoanEnd) };
        }

        if (player.IsInjured == true)
        {
            availability.Injury = Clean(player.InjuryDescription) ?? "Injured";
            availability.InjuryReturn = Clean(player.InjuryReturn);
            availability.Reasons.Add($"Injured: {availability.Injury}" + (availability.InjuryReturn is { } back ? $" ({back})" : ""));
        }

        foreach (var ban in player.Bans ?? [])
        {
            if (ban.BanIsActive != true)
            {
                continue;
            }

            // The game words a ban as "Banned for one Welsh match (5 yellow cards)", with the reason again on its own.
            var name = Clean(ban.Name);
            var reason = Clean(ban.Reason);
            var parts = new[] { Clean(ban.BanScopeString), name, reason is not null && name?.Contains(reason, StringComparison.OrdinalIgnoreCase) == true ? null : reason };
            var text = string.Join(", ", parts.OfType<string>().Where(t => t != "N/A"));
            text = text.Length > 0 ? text : "Banned";

            // One ban can show in several competitions' rows.
            if (!availability.Bans.Contains(text))
            {
                availability.Bans.Add(text);
                availability.Reasons.Add($"Banned: {text}");
            }
        }

        availability.Available = availability.Reasons.Count == 0;
        return availability;
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static List<string> PlayerPaths(
        IReadOnlyCollection<AttributeDefinition> attributes, bool includeAbility, bool includeStats)
    {
        var paths = new List<string>(GameConstants.PlayerBasics) { GameConstants.TrialIsValid, GameConstants.TrialEndDate };
        paths.AddRange(GameConstants.PlayerAvailability);

        foreach (var attribute in attributes)
        {
            paths.Add(GameConstants.AttributeMin(attribute));
            paths.Add(GameConstants.AttributeMax(attribute));
        }

        if (includeAbility)
        {
            paths.Add(GameConstants.CurrentAbility);
            paths.Add(GameConstants.PotentialAbility);
        }

        if (includeStats)
        {
            paths.AddRange(GameConstants.PlayerSeasonStats);
        }

        return paths;
    }
}
