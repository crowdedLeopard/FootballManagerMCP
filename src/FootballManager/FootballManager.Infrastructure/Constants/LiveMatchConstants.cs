namespace FootballManager.Infrastructure.Constants;

// The game's property paths for the match being played, as its match screen binds them. The root binding "Match" is
// there only while a match is open; its record carries both the fixture's numbers and the live ones (the "Match..."
// properties follow the engine as it plays).
internal static class LiveMatchConstants
{
    public const string Root = "Match";

    // The plugin's answer when the root isn't bound, i.e. no match is open.
    public const string NoRootMessage = "No root binding named";

    // The match (contexts: the user's manager and team, which the human-side properties need).
    public const string HomeTeamName = "MatchHomeTeamName";
    public const string AwayTeamName = "MatchAwayTeamName";
    public const string HomeScore = "MatchHomeScore";
    public const string AwayScore = "MatchAwayScore";
    public const string Time = "MatchTime";
    public const string PlaybackTime = "MatchPlaybackTime";
    public const string Period = "MatchStatePeriod";
    public const string HasFinalResult = "HasFinalResult";
    public const string IsHomeTeamHuman = "IsHomeTeamHuman";
    public const string InvolvesHumanTeam = "InvolvesHumanTeam";
    public const string Competition = "Competition.Name";
    public const string PerformanceSummary = "MatchMomentum.PerformanceSummary";

    public static readonly string[] Header =
    [
        HomeTeamName, AwayTeamName, HomeScore, AwayScore, Time, PlaybackTime, Period, HasFinalResult, IsHomeTeamHuman,
        InvolvesHumanTeam, Competition, PerformanceSummary
    ];

    // One side's numbers (context isHomeTeam): the match stats record, as a finished match has it, and possession
    // over the last five minutes.
    public const string LastFiveMinutesPossession = "MatchLastFiveMinutesPossession";

    public static readonly string[] Side = [MatchConstants.TeamStats, LastFiveMinutesPossession];

    // One side's matchday squad, starters and substitutes, as player match stats records (the same record a finished
    // match keeps), with the position each holds now as a mask (PositionMasks).
    public const string HomePlayers = "MatchHomeTeamPlayers";
    public const string AwayPlayers = "MatchAwayTeamPlayers";
    public const string PlayerName = "Player." + GameConstants.Name;
    public const string PlayerId = "Player." + GameConstants.UniqueId;
    public const string Position = "Position";

    // Both sides' match players, each item an id with its record under "player": condition, rating, body language.
    public const string MatchPlayers = "MatchPlayers";
    public const string StatePlayerId = "player.Player." + GameConstants.UniqueId;
    public const string StateSquadNumber = "player.SquadNumber";
    public const string StateCondition = "player.Condition";
    public const string StateConditionText = "player.ConditionString";
    public const string StateRating = "player.MatchRating";
    public const string StateBodyLanguage = "player.BodyLanguage.InteractionBodyLanguageString";
    public const string StateSubbedOn = "player.MatchWasSubbedOn";
    public const string StateMinuteOn = "player.CameOnMinute";
    public const string StateMinuteOff = "player.CameOffMinute";
    public const string StateInjury = "player.MatchInjuryType";
    public const string StateRedCard = "player.RedCardedInMatch";

    public static readonly string[] PlayerState =
    [
        StatePlayerId, StateSquadNumber, StateCondition, StateConditionText, StateRating, StateBodyLanguage, StateSubbedOn,
        StateMinuteOn, StateMinuteOff, StateInjury, StateRedCard
    ];

    // The match's incidents, oldest first (context ShowAllEventTypes): goals and missed penalties among them, with
    // their side (0 home, 1 away), minute, player and, for a goal, the assister. The live list numbers its types its own
    // way (not as a finished match's list does): seen so far 1 a goal, 4 a missed penalty and 38 a yellow card (FM 27.1.1).
    public const string Incidents = "Incidents";
    public const string IncidentCode = "IncidentType";
    public const string IncidentSide = "TeamSelectionIndex";
    public const string IncidentMinute = "TimeString";
    public const string IncidentPlayer = "Player." + GameConstants.Name;
    public const string IncidentSecondPlayer = "Player2." + GameConstants.Name;

    public static readonly string[] IncidentProps = [IncidentCode, IncidentSide, IncidentMinute, IncidentPlayer, IncidentSecondPlayer];

    public static readonly IReadOnlyDictionary<int, string> IncidentNames = new Dictionary<int, string>
    {
        [1] = "Goal",
        [4] = "Missed Penalty",
        [38] = "Yellow Card"
    };

    // One side's incidents as the match screen names them in the game's display language (context isHomeTeam),
    // a player's several in one item ("25, 35"). Seen answering for the home side only, so it only names the codes
    // the list above uses, where it can.
    public const string NamedIncidents = "TeamIncidents";
    public const string NamedIncidentType = "IncidentType";
    public const string NamedIncidentMinutes = "MatchTime";

    public static readonly string[] NamedIncidentProps = [NamedIncidentType, NamedIncidentMinutes, IncidentPlayer];

    // The dugout's timeline for the user's team (context team): staff advice and scores from other grounds.
    public const string Dugout = "MatchDugoutTimelineEvents";
    public const string DugoutText = "Text";
    public const string DugoutMinute = "PropertyValue.AnalysisFeedbackMinute";

    public static readonly string[] DugoutProps = [DugoutText, DugoutMinute];
}
