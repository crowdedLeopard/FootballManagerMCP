using FootballManager.Domain.Tactics.SetPieces;

namespace FootballManager.Infrastructure.Constants;

// The active tactic's set-piece record (Team.Tactic.SetPiece) and the events its takers and penalties screens send.
internal static class SetPieceConstants
{
    public const string Record = TacticConstants.Tactic + ".SetPiece";

    // Read under the tactic, with the takers screen's contexts: its set-piece type dropdown's value, the side (0 left,
    // 1 right) and the scenario (attacking).
    public const string TakersForSide = "SetPiece.SetPieceTakerDataForSide";
    public const string PenaltyTakers = "SetPiece.SetPiecePenaltyTakersList";

    public const string TypeContext = "SetPieceType";
    public const string SideContext = "SetPiecePitchSide";
    public const string ScenarioContext = "SetPieceScenario";
    public const int Attacking = 1;

    // The screen's dropdown values. Its three throw-in thirds (6 defensive, 5 middle, 2 attacking) show one list.
    public static int DropdownValue(SetPieceKind kind) => kind switch
    {
        SetPieceKind.Corners => 0,
        SetPieceKind.FreeKicksShootingRange => 1,
        SetPieceKind.FreeKicksWide => 3,
        SetPieceKind.FreeKicksDeep => 4,
        SetPieceKind.ThrowIns => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
    };

    public static int SideValue(SetPieceSide side) => side switch
    {
        SetPieceSide.Left => 0,
        SetPieceSide.Right => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A taker list is the left or the right one.")
    };

    // The takers screen's events. Their records name the set piece by its tactical type (the list's
    // SetPieceTacticalType: 5 corners, 6-8 free kicks, 9 throw-ins), not the dropdown's value. "Add to Left/Right
    // Footers" sends a list of picks marked side 2, each with the player's database index as its Index; the others
    // send the row, its Index being the player's place (from 0).
    public const string AddLeft = "EventFmxAddSetPieceLeftFooter";
    public const string AddRight = "EventFmxAddSetPieceRightFooter";
    public const string Remove = "EventFmxSetPieceTakerRemoveFromList";
    public const string Move = "EventFmxSetPieceTakerMove";
    public const int AddedSide = 2;

    // The penalties screen's: "Add to Penalty Takers Area" sends the players, the others the row (place and player).
    public const string AddPenalty = "EventFmxAddPenaltyTakersToArea";
    public const string RemovePenalty = "EventFmxSetPiecePenaltyCandidatesRemove";
    public const string MovePenalty = "EventFmxSetPiecePenaltyCandidatesMove";

    // The player a step names, passed as a context resolved from the squad (and written "%P" in the event's record).
    public const string PlayerContext = "P";
}
