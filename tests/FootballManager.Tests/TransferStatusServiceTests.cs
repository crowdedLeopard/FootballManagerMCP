using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Scouting;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class TransferStatusServiceTests
{
    private const PlayerMenuAction Action = PlayerMenuAction.SetTransferStatus;

    private readonly IScoutingEditorGameClient _editor = Substitute.For<IScoutingEditorGameClient>();
    private readonly TransferStatusService _transfers;

    public TransferStatusServiceTests()
    {
        _transfers = new TransferStatusService(_editor);
    }

    [Fact]
    public async Task A_status_must_be_asked_for()
    {
        var result = await _transfers.SetAsync([1], transfer: null, loan: null, expectedPlayers: null, apply: false);

        Assert.True(result.IsFailed);
        await _editor.DidNotReceiveWithAnyArgs().FindPlayersAsync(default!);
    }

    [Fact]
    public async Task Applying_needs_the_count_the_user_agreed_to()
    {
        var result = await _transfers.SetAsync([1], TransferListing.Listed, null, expectedPlayers: null, apply: true);

        Assert.True(result.IsFailed);
        await _editor.DidNotReceiveWithAnyArgs().FindPlayersAsync(default!);
    }

    [Fact]
    public async Task The_dry_run_plans_the_entries_and_reports_the_statuses_now()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1));

        var changes = (await _transfers.SetAsync([1], TransferListing.Listed, LoanListing.Available, null, apply: false)).Value;

        var player = Assert.Single(changes.Players);
        Assert.Equal(["Transfer Status > Transfer listed", "Loan Status > Available for loan"], player.Choices);
        Assert.Equal(TransferListing.None, player.TransferBefore);
        Assert.Equal(LoanListing.None, player.LoanBefore);
        Assert.Equal(TransferListing.Listed, player.TransferAfter);
        Assert.Equal(LoanListing.Available, player.LoanAfter);
        Assert.False(player.Applied);
        await _editor.DidNotReceiveWithAnyArgs().RunMenuEntryAsync(default, default, default!);
    }

    // The "Set Transfer Status" dialog entry comes first for some players only: the sub-menus are found by their size.
    [Fact]
    public async Task The_sub_menus_are_found_with_or_without_the_dialog_entry()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1, withDialog: false));

        var changes = (await _transfers.SetAsync([1], null, LoanListing.Unavailable, null, apply: false)).Value;

        Assert.Equal(["Loan Status > Unavailable for loan"], Assert.Single(changes.Players).Choices);
    }

    [Fact]
    public async Task Players_already_as_asked_are_skipped()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 0, loan: 1));

        var changes = (await _transfers.SetAsync([1], TransferListing.Listed, LoanListing.None, null, apply: false)).Value;

        Assert.Empty(changes.Players);
        Assert.Contains("already as asked", Assert.Single(changes.Skipped).Reason);
    }

    [Fact]
    public async Task A_player_without_the_menu_is_skipped_as_not_the_clubs_own()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns((List<MenuEntry>?)null);

        var changes = (await _transfers.SetAsync([1], TransferListing.Listed, null, null, apply: false)).Value;

        Assert.Contains("isn't one of the club's own players", Assert.Single(changes.Skipped).Reason);
    }

    // A player listed at his own request: the game greys out his transfer status.
    [Fact]
    public async Task A_greyed_out_entry_is_skipped()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 0, loan: 0, transferLocked: true));

        var changes = (await _transfers.SetAsync([1], TransferListing.None, null, null, apply: false)).Value;

        Assert.Contains("greys out", Assert.Single(changes.Skipped).Reason);
    }

    [Fact]
    public async Task Nothing_is_sent_when_the_plan_no_longer_has_the_agreed_count()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1));

        var result = await _transfers.SetAsync([1], TransferListing.Listed, null, expectedPlayers: 2, apply: true);

        Assert.True(result.IsFailed);
        await _editor.DidNotReceiveWithAnyArgs().RunMenuEntryAsync(default, default, default!);
    }

    [Fact]
    public async Task Applying_sends_each_entry_and_reads_the_statuses_back()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>())
            .Returns(Menu(transfer: 1, loan: 1), Menu(transfer: 1, loan: 1), Menu(transfer: 0, loan: 1), Menu(transfer: 0, loan: 0));

        var changes = (await _transfers.SetAsync([1], TransferListing.Listed, LoanListing.Available, 1, apply: true)).Value;

        await _editor.Received(1).RunMenuEntryAsync(1, Action,
            Arg.Is<IReadOnlyList<int>>(entry => entry.SequenceEqual(new[] { 1, 0 })), Arg.Any<CancellationToken>());
        await _editor.Received(1).RunMenuEntryAsync(1, Action,
            Arg.Is<IReadOnlyList<int>>(entry => entry.SequenceEqual(new[] { 2, 0 })), Arg.Any<CancellationToken>());
        var player = Assert.Single(changes.Players);
        Assert.True(player.Applied);
        Assert.Equal(TransferListing.Listed, player.TransferAfter);
        Assert.Equal(LoanListing.Available, player.LoanAfter);
        Assert.Empty(changes.Notes);
    }

    [Fact]
    public async Task A_game_that_stops_answering_keeps_the_record_of_what_was_sent()
    {
        Players(1, 2);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1), Menu(transfer: 1, loan: 1), Menu(transfer: 0, loan: 1));
        _editor.GetMenuAsync(2, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1));
        _editor.RunMenuEntryAsync(2, Action, Arg.Any<IReadOnlyList<int>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new GameUnavailableException("gone"));

        var changes = (await _transfers.SetAsync([1, 2], TransferListing.Listed, null, 2, apply: true)).Value;

        Assert.Equal(1, Assert.Single(changes.Players).PlayerId);
        Assert.Contains("stopped answering", Assert.Single(changes.Notes));
    }

    [Fact]
    public async Task Ids_no_list_holds_come_back_as_not_found()
    {
        Players(1);
        _editor.GetMenuAsync(1, Action, Arg.Any<CancellationToken>()).Returns(Menu(transfer: 1, loan: 1));

        var changes = (await _transfers.SetAsync([1, 99], TransferListing.Listed, null, null, apply: false)).Value;

        Assert.Equal([99], changes.NotFound);
    }

    private void Players(params int[] ids)
    {
        _editor.FindPlayersAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>())
            .Returns(ids.ToDictionary(id => id, id => new ScoutedPlayer { Id = id, Name = $"Player {id}" }));
    }

    // The game's Transfer menu on a player of the club, as read live: an optional dialog entry, the transfer status's
    // two options, the loan status's three, and the offer options. transfer and loan are the ticked options' indexes.
    private static List<MenuEntry> Menu(int transfer, int loan, bool withDialog = true, bool transferLocked = false)
    {
        var menu = new List<MenuEntry>();

        if (withDialog)
        {
            menu.Add(new MenuEntry { Label = "Set Transfer Status" });
        }

        menu.Add(SubMenu("Transfer Status", transfer, !transferLocked, "Transfer listed", "No status set"));
        menu.Add(SubMenu("Loan Status", loan, true, "Available for loan", "No status set", "Unavailable for loan"));
        menu.Add(SubMenu("Transfer Offer Options", 0, true,
            Enumerable.Range(0, 13).Select(i => $"Offer option {i}").ToArray()));

        return menu;
    }

    private static MenuEntry SubMenu(string label, int ticked, bool canRun, params string[] options)
    {
        return new MenuEntry
        {
            Label = label,
            Children = options.Select((option, i) => new MenuEntry
            {
                Label = option,
                CanRun = canRun,
                IsTicked = i == ticked,
                Confirmation = "Are you sure you want to change the transfer status of Player?"
            }).ToList()
        };
    }
}
