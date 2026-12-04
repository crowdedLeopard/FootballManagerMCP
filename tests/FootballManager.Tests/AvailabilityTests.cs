using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using FootballManager.Domain.Tactics.Editing;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Dtos.Players;
using NSubstitute;

namespace FootballManager.Tests;

public class AvailabilityTests
{
    private const string Club = "Holywell Town";

    private readonly ITacticEditorGameClient _game = Substitute.For<ITacticEditorGameClient>();
    private readonly TacticEditingService _editing;

    public AvailabilityTests()
    {
        _game.GetOptionsAsync(Arg.Any<CancellationToken>()).Returns(new TacticOptions { ActiveSlot = 1 });
        _game.GetTacticAsync(Arg.Any<CancellationToken>()).Returns(_ => Tactic());
        _editing = new TacticEditingService(_game);
    }

    [Fact]
    public void A_player_loaned_out_is_unavailable_with_the_club_and_date()
    {
        var availability = SquadBridgeClient.AvailabilityOf(new BridgePlayerDto
        {
            LoanClub = "Lowestoft", LoanedFrom = Club, LoanStart = "2026-09-01", LoanEnd = "2027-05-01"
        }, Club);

        Assert.False(availability.Available);
        Assert.Equal("Lowestoft", availability.LoanOut?.Club);
        Assert.Equal(["On loan at Lowestoft until 2027-05-01"], availability.Reasons);
    }

    [Fact]
    public void A_player_loaned_in_stays_available()
    {
        var availability = SquadBridgeClient.AvailabilityOf(new BridgePlayerDto { LoanClub = Club, LoanedFrom = "Wrexham" }, Club);

        Assert.True(availability.Available);
        Assert.Equal("Wrexham", availability.LoanIn?.Club);
        Assert.Null(availability.LoanOut);
    }

    [Fact]
    public void Injuries_and_active_bans_are_reasons_but_spent_bans_are_not()
    {
        var availability = SquadBridgeClient.AvailabilityOf(new BridgePlayerDto
        {
            IsInjured = true,
            InjuryDescription = "A fractured collarbone",
            Bans =
            [
                new BridgeBanDto { Name = "8 bookings from ban", BanIsActive = false },
                new BridgeBanDto { BanScopeString = "League", Name = "Red card", BanIsActive = true }
            ]
        }, Club);

        Assert.False(availability.Available);
        Assert.Equal(["Injured: A fractured collarbone", "Banned: League, Red card"], availability.Reasons);
    }


    [Fact]
    public void A_ban_shown_in_two_competitions_is_listed_once_without_repeating_its_reason()
    {
        var ban = new BridgeBanDto { BanScopeString = "Welsh", Name = "Banned for one Welsh match (5 yellow cards)", Reason = "5 yellow cards", BanIsActive = true };
        var availability = SquadBridgeClient.AvailabilityOf(new BridgePlayerDto { Bans = [ban, ban] }, Club);

        Assert.Equal(["Banned: Welsh, Banned for one Welsh match (5 yellow cards)"], availability.Reasons);
    }
    [Fact]
    public async Task A_player_on_loan_is_refused_in_the_lineup_and_on_the_bench()
    {
        var lineup = Enumerable.Range(1, 10).Append(15).Select(id => new LineupChange { PlayerId = id }).ToList();
        var result = await _editing.SetTacticAsync(new TacticChanges { Slot = 1, Lineup = lineup, Bench = [15, 16] }, apply: false);

        Assert.True(result.IsFailed);
        var messages = result.Errors.OfType<ValidationError>().SelectMany(error => error.ErrorMessages).ToList();
        Assert.Contains(messages, message => message.Contains("Player 15 is on loan at Lowestoft"));
    }

    [Fact]
    public async Task An_injured_pick_is_allowed_but_flagged()
    {
        var edit = (await _editing.SetTacticAsync(new TacticChanges { Slot = 1, Bench = [12, 16] }, apply: false)).Value;

        Assert.Contains(edit.Notes, note => note.StartsWith("Player 16 is unavailable: Injured"));
    }

    // Players 1-11 start; 15 is on loan at Lowestoft, 16 is injured.
    private static EditableTactic Tactic()
    {
        return new EditableTactic
        {
            ActiveSlot = 1,
            Slots = [1, 2, 3],
            Lineup = Enumerable.Range(0, 11).Select(index => new EditableSlot { Index = index, PlayerId = index + 1, PlayerName = $"Player {index + 1}" }).ToList(),
            Bench = Enumerable.Range(11, 7).Select(index => new BenchPlace { Index = index }).ToList(),
            Squad = Enumerable.Range(1, 20).ToDictionary(id => id, id => $"Player {id}"),
            Availability = new Dictionary<int, PlayerAvailability>
            {
                [15] = new() { Available = false, LoanOut = new PlayerLoan { Club = "Lowestoft" }, Reasons = ["On loan at Lowestoft"] },
                [16] = new() { Available = false, Injury = "A twisted ankle", Reasons = ["Injured: A twisted ankle"] }
            }
        };
    }
}
