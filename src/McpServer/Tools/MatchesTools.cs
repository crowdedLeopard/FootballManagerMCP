using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MatchesTools
{
    [McpServerTool(Name = "get_matches")]
    [Description("Get the user's season so far from their running Football Manager 27 save, read live from the game. " +
                 "Returns the record over competitive matches (played, won, drawn, lost, goals and xG for and " +
                 "against), overall and split home/away; every match played in date order; and the next few fixtures. " +
                 "Each match reads from the user's side: date, competition, venue, opponent and their current league " +
                 "position, outcome, goals, xG, possession, shots and shots on target for and against, and the shape " +
                 "the user's team lined up in with the ball (e.g. '4-2-2-2'), which tells which of their tactics was " +
                 "used. Use get_match for one game in depth. Competition names and league positions are in the game's " +
                 "display language. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetMatches(
        IHttpClientFactory httpFactory,
        [Description("Also list friendlies among the matches played. They never count in the record.")]
        bool includeFriendlies = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches?includeFriendlies={includeFriendlies.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_live_match")]
    [Description("Read the match the user is playing in Football Manager 27 right now, live from the match engine, " +
                 "while it is on (also at half-time and full-time, until they leave the match). Read-only: it " +
                 "changes nothing in the game. From the user's side: score (goalsFor/goalsAgainst), the engine's " +
                 "clock (matchTime) and the clock of what the user is watching (playbackTime, which can trail the " +
                 "engine by a few seconds to a minute, so a goal may show here just before they see it), period " +
                 "(e.g. FirstHalf, HalfTime, SecondHalf), possession over the last five minutes, the game's one-line " +
                 "performance summary, both teams' numbers so far (as get_match gives them: xG, shots, possession, " +
                 "chances, passes, PPDA, tackles, headers, cards, average rating), the match's incidents in order " +
                 "(goals with scorer and assister, missed penalties; an incident the game gives no name for comes " +
                 "as 'Unknown' with its code; cards and substitutions are on the players), the dugout timeline (the assistant's and analyst's advice with its minute, and scores " +
                 "from other grounds), and every player in both matchday squads: position now (on the pitch only), " +
                 "rating, condition in percent with the game's word for it, body language, cards, injury, who came " +
                 "on or went off and when; the user's players also carry their numbers so far (as in get_match). " +
                 "Use it to advise on substitutions, tired or booked players, shouts and tactical changes during a " +
                 "match; get_tactics gives the tactic itself. Call it again for fresh numbers: each call is a " +
                 "snapshot. Fails with a 503 when the game isn't running or no match is open.")]
    public static async Task<string> GetLiveMatch(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/matches/live");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_match")]
    [Description("Get one of the user's matches in depth: the summary (as in get_matches), both teams' numbers (xG, " +
                 "possession, shots, chances created, crosses, passes, progressive and final-third passes, PPDA, " +
                 "tackles, headers, offsides, cards, average rating), both sides' goals with minute, scorer and " +
                 "assister (kind 'Penalty' or 'OwnGoal' when it is one; an own goal counts for the side it was scored " +
                 "for, its scorer is the player who put it into his own net), red cards with minute and player, a " +
                 "penalty shoot-out kick by kick, the player of the match, the user's substitutions (minute, who came " +
                 "off and on, the slot's position, injuries), and the user's players who took part: rating, when a " +
                 "substitute came on and when a player went off (injured, or sent off at his red card's minute), cards, " +
                 "position and role in and out of possession, and their numbers (goals, assists, xG, xA, shots, key " +
                 "passes, clear-cut chances, passes, dribbles, crosses, tackles, interceptions, possession won and " +
                 "lost, aerial duels, distance). For the last five matches it also gives 'analysis', the game's own " +
                 "post-match findings (in its display language). The game keeps no record of tactical changes made " +
                 "during a match: 'lineupRearranged' true says only that it moved starters to other slots (a change of " +
                 "shape, or players swapping places); positions are those the players started in, and a substitute's " +
                 "those of the player he replaced. So ask the user what they changed during the match before judging " +
                 "a tactic on its numbers. Nothing says who replaced whom either: substitutions are paired by minute, " +
                 "and when several were made in the same minute and the slots can't tell them apart they're marked " +
                 "'uncertain' (the players are right, the pairing may not be) and give no position. A substitute who " +
                 "came on and went off again is traced when only one fits, else his minute on is left out. The game " +
                 "doesn't link a player's slots in the two phases either: out-of-possession positions are paired with " +
                 "the starters so that the eleven move least, which matches the tactic's own links. An upcoming match " +
                 "returns just its summary. Roles come as keys (the game's English identifiers, as set_tactic takes " +
                 "them) and names in the game's display language; the name is missing for a player in a position he " +
                 "can't play.")]
    public static async Task<string> GetMatch(
        IHttpClientFactory httpFactory,
        [Description("The match date as yyyy-MM-dd, as get_matches lists it.")]
        string date)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches/{Uri.EscapeDataString(date)}");
        return await response.ReadContentOrError();
    }
}
