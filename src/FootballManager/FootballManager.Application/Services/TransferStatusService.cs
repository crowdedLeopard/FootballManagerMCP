using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Scouting;

namespace FootballManager.Application.Services;

public interface ITransferStatusService
{
    /// <summary>
    /// Sets the transfer status and/or the loan status of players of the user's club, through each player's own
    /// "Transfer" menu in the game, as the user would one by one. A null status is left as it is. Only when
    /// <paramref name="apply"/> is set.
    /// </summary>
    /// <param name="expectedPlayers">
    /// Needed to apply: how many players the dry run listed, as the user agreed to it. Nothing is sent when the plan no
    /// longer has that many.
    /// </param>
    Task<Result<TransferStatusChanges>> SetAsync(
        IReadOnlyList<int> playerIds,
        TransferListing? transfer,
        LoanListing? loan,
        int? expectedPlayers,
        bool apply,
        CancellationToken cancellationToken = default);
}

// The statuses go through the player's "Transfer" menu, which the game offers on its own club's players only (not on a
// player here on loan). Its "Transfer Status" sub-menu holds Transfer listed and No status set, its "Loan Status" one
// Available for loan, No status set and Unavailable for loan, in that order, each ticking the option in force. The
// sub-menus are told apart by their size, not their place: a "Set Transfer Status" entry (a dialog) comes first for
// some players and not for others. The game greys an option out where it won't take it, such as the transfer status of
// a player listed at his own request.
public class TransferStatusService(IScoutingEditorGameClient editor) : ITransferStatusService
{
    // About a second each to send: fifty stay well within a tool call.
    public const int MaxPlayers = 50;

    private const PlayerMenuAction Action = PlayerMenuAction.SetTransferStatus;
    private const int TransferOptions = 2;
    private const int LoanOptions = 3;

    // The menu shows a change a frame or more after it's sent.
    private const int StateChecks = 5;
    private static readonly TimeSpan StatePoll = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan RetryPause = TimeSpan.FromSeconds(1);

    private sealed record Part(bool IsLoan, int Option);

    private sealed record Plan(
        List<MenuEntry>? Menu,
        List<Part> Parts,
        List<List<int>> Paths,
        TransferListing? TransferBefore,
        LoanListing? LoanBefore,
        string? Skip);

    public async Task<Result<TransferStatusChanges>> SetAsync(
        IReadOnlyList<int> playerIds,
        TransferListing? transfer,
        LoanListing? loan,
        int? expectedPlayers,
        bool apply,
        CancellationToken cancellationToken = default)
    {
        var ids = playerIds.Distinct().ToList();
        var errors = Check(ids, transfer, loan, expectedPlayers, apply);

        if (errors.Count > 0)
        {
            return Result.Fail<TransferStatusChanges>(errors);
        }

        try
        {
            var found = await editor.FindPlayersAsync(ids, cancellationToken);
            var players = ids.Where(found.ContainsKey).Select(id => found[id]).ToList();
            var changes = new TransferStatusChanges
            {
                Applied = apply,
                Transfer = transfer,
                Loan = loan,
                NotFound = ids.Where(id => !found.ContainsKey(id)).ToList()
            };

            var plans = await PlayerMenus.AFewAtATimeAsync(players, PlayerMenus.MenusAtOnce,
                player => PlanAsync(player, transfer, loan, cancellationToken), cancellationToken);
            var planned = new List<(ScoutedPlayer Player, List<Part> Parts)>();

            foreach (var (player, plan) in players.Zip(plans))
            {
                if (plan.Skip is { } reason)
                {
                    changes.Skipped.Add(PlayerMenus.Skip(player, reason));
                    continue;
                }

                var picked = PlayerMenus.ConfirmationOf(plan.Menu!, plan.Paths[0]);

                if (picked.IsWarning)
                {
                    changes.Skipped.Add(PlayerMenus.Skip(player, $"the game warns against it: {picked.Text}"));
                    continue;
                }

                planned.Add((player, plan.Parts));
                changes.Players.Add(new PlayerTransferStatusChange
                {
                    PlayerId = player.Id,
                    PlayerName = player.Name,
                    Choices = plan.Paths.Select(path => PlayerMenus.Label(plan.Menu!, path)).ToList(),
                    Confirmation = picked.Text,
                    TransferBefore = plan.TransferBefore,
                    LoanBefore = plan.LoanBefore,
                    TransferAfter = transfer ?? plan.TransferBefore,
                    LoanAfter = loan ?? plan.LoanBefore
                });
            }

            if (apply)
            {
                if (expectedPlayers != planned.Count)
                {
                    return Result.Fail<TransferStatusChanges>(new ValidationError("expectedPlayers",
                        [$"The user agreed to {expectedPlayers} players, but {planned.Count} would be changed now. " +
                         "Nothing was sent: run the dry run again and show the user the new plan."]));
                }

                await SendAsync(changes, planned, cancellationToken);
            }

            return Result.Ok(changes);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<TransferStatusChanges>(new GameUnavailableError(exception.Message));
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<TransferStatusChanges>(new ValidationError("game", [exception.Message]));
        }
    }

    private static List<IError> Check(List<int> ids, TransferListing? transfer, LoanListing? loan, int? expectedPlayers, bool apply)
    {
        var errors = new List<IError>();

        if (ids.Count == 0)
        {
            errors.Add(new ValidationError("playerIds", ["List the players."]));
        }
        else if (ids.Count > MaxPlayers)
        {
            errors.Add(new ValidationError("playerIds", [$"At most {MaxPlayers} players at a time (asked: {ids.Count}); split them up."]));
        }

        if (transfer is null && loan is null)
        {
            errors.Add(new ValidationError("transferStatus", ["Say what to set: a transfer status, a loan status, or both."]));
        }

        if (apply && expectedPlayers is null)
        {
            errors.Add(new ValidationError("expectedPlayers",
                ["Applying needs expectedPlayers: the number of players the dry run listed, which the user agreed to."]));
        }

        return errors;
    }

    // What his menu shows now and the entries that would take him to the statuses asked, or why he's left out.
    private async Task<Plan> PlanAsync(ScoutedPlayer player, TransferListing? transfer, LoanListing? loan, CancellationToken cancellationToken)
    {
        if (await editor.GetMenuAsync(player.Id, Action, cancellationToken) is not { Count: > 0 } menu)
        {
            return Skipped("the game offers no transfer status for him: he isn't one of the club's own players, or he's here on loan");
        }

        var transferMenu = SubMenu(menu, TransferOptions);
        var loanMenu = SubMenu(menu, LoanOptions);
        var transferBefore = transferMenu is { } t ? TransferOf(Ticked(menu[t])) : null;
        var loanBefore = loanMenu is { } l ? LoanOf(Ticked(menu[l])) : null;

        Plan Skipped(string reason) => new(null, [], [], null, null, reason);

        var parts = new List<Part>();

        if (transfer is { } wantedTransfer && transferBefore != wantedTransfer)
        {
            if (transferMenu is null)
            {
                return Skipped("his Transfer menu in the game has no Transfer Status entry");
            }

            parts.Add(new Part(false, TransferOption(wantedTransfer)));
        }

        if (loan is { } wantedLoan && loanBefore != wantedLoan)
        {
            if (loanMenu is null)
            {
                return Skipped("his Transfer menu in the game has no Loan Status entry");
            }

            parts.Add(new Part(true, LoanOption(wantedLoan)));
        }

        if (parts.Count == 0)
        {
            return Skipped($"already as asked ({Describe(transferBefore, loanBefore)})");
        }

        var paths = parts.Select(part => PathOf(menu, part)!).ToList();

        foreach (var path in paths)
        {
            var entry = PlayerMenus.Entry(menu, path);

            if (!entry.CanRun)
            {
                return Skipped($"the game greys out '{PlayerMenus.Label(menu, path)}' for him " +
                               "(it does for the transfer status of a player listed at his own request)");
            }
        }

        return new Plan(menu, parts, paths, transferBefore, loanBefore, null);
    }

    // Sends each player's entries in turn, reading his menu again before each (it can change shape once a status has
    // changed), then reads his statuses back. The first refusal would likely come again for the rest: the run stops
    // there and says so, keeping what was already sent.
    private async Task SendAsync(
        TransferStatusChanges changes, List<(ScoutedPlayer Player, List<Part> Parts)> planned, CancellationToken cancellationToken)
    {
        for (var i = 0; i < planned.Count; i++)
        {
            var (player, parts) = planned[i];
            var change = changes.Players[i];

            try
            {
                foreach (var part in parts)
                {
                    await RunAsync(player.Id, part, cancellationToken);
                }

                change.Applied = true;
                var (transferAfter, loanAfter) = await StatusAfterAsync(player.Id, changes.Transfer, changes.Loan, cancellationToken);
                change.TransferAfter = transferAfter;
                change.LoanAfter = loanAfter;

                if (changes.Transfer is { } transfer && transferAfter != transfer || changes.Loan is { } loan && loanAfter != loan)
                {
                    changes.Notes.Add($"The game still shows {player.Name} as {Describe(transferAfter, loanAfter)} after the change was sent.");
                }
            }
            catch (Exception exception) when (exception is GameRejectedException or GameUnavailableException)
            {
                var why = exception is GameRejectedException ? "refused it" : "stopped answering";
                changes.Notes.Add($"The game {why} for {player.Name}: {exception.Message} The run stopped there; " +
                                  $"{changes.Players.Count - i} players weren't changed" +
                                  (exception is GameUnavailableException ? $", and whether {player.Name} was isn't known." : "."));
                changes.Players.RemoveRange(i, changes.Players.Count - i);
                return;
            }
        }
    }

    // Runs the entry from the menu as it is now, and once more after a pause if the game didn't take it, unless it took
    // after all.
    private async Task RunAsync(int playerId, Part part, CancellationToken cancellationToken)
    {
        try
        {
            await editor.RunMenuEntryAsync(playerId, Action, await CurrentPathAsync(playerId, part, cancellationToken), cancellationToken);
        }
        catch (GameRejectedException)
        {
            await Task.Delay(RetryPause, cancellationToken);

            if (await TickedAsync(playerId, part, cancellationToken) == part.Option)
            {
                return;
            }

            await editor.RunMenuEntryAsync(playerId, Action, await CurrentPathAsync(playerId, part, cancellationToken), cancellationToken);
        }
    }

    private async Task<List<int>> CurrentPathAsync(int playerId, Part part, CancellationToken cancellationToken)
    {
        var menu = await editor.GetMenuAsync(playerId, Action, cancellationToken);

        return (menu is null ? null : PathOf(menu, part))
               ?? throw new GameRejectedException("his Transfer menu no longer has the entry.");
    }

    private async Task<int?> TickedAsync(int playerId, Part part, CancellationToken cancellationToken)
    {
        var menu = await editor.GetMenuAsync(playerId, Action, cancellationToken);
        return menu is not null && SubMenu(menu, part.IsLoan ? LoanOptions : TransferOptions) is { } index ? Ticked(menu[index]) : null;
    }

    // His statuses once the menu shows the ones asked, or as it last showed him.
    private async Task<(TransferListing? Transfer, LoanListing? Loan)> StatusAfterAsync(
        int playerId, TransferListing? transfer, LoanListing? loan, CancellationToken cancellationToken)
    {
        (TransferListing? Transfer, LoanListing? Loan) status = (null, null);

        for (var check = 0; check < StateChecks; check++)
        {
            var menu = await editor.GetMenuAsync(playerId, Action, cancellationToken);

            if (menu is not null)
            {
                status = (
                    SubMenu(menu, TransferOptions) is { } t ? TransferOf(Ticked(menu[t])) : null,
                    SubMenu(menu, LoanOptions) is { } l ? LoanOf(Ticked(menu[l])) : null);

                if ((transfer is null || status.Transfer == transfer) && (loan is null || status.Loan == loan))
                {
                    return status;
                }
            }

            await Task.Delay(StatePoll, cancellationToken);
        }

        return status;
    }

    private static List<int>? PathOf(List<MenuEntry> menu, Part part)
    {
        return SubMenu(menu, part.IsLoan ? LoanOptions : TransferOptions) is { } index ? [index, part.Option] : null;
    }

    // The top entry whose options are this many: the transfer status's two or the loan status's three. "Transfer Offer
    // Options" has a dozen, "Set Transfer Status" none.
    internal static int? SubMenu(List<MenuEntry> menu, int options)
    {
        var index = menu.FindIndex(entry => entry.Children.Count == options);
        return index < 0 ? null : index;
    }

    private static int? Ticked(MenuEntry subMenu)
    {
        var index = subMenu.Children.FindIndex(option => option.IsTicked);
        return index < 0 ? null : index;
    }

    private static int TransferOption(TransferListing status) => status == TransferListing.Listed ? 0 : 1;

    private static int LoanOption(LoanListing status) => status switch
    {
        LoanListing.Available => 0,
        LoanListing.Unavailable => 2,
        _ => 1
    };

    private static TransferListing? TransferOf(int? option) => option switch
    {
        0 => TransferListing.Listed,
        1 => TransferListing.None,
        _ => null
    };

    private static LoanListing? LoanOf(int? option) => option switch
    {
        0 => LoanListing.Available,
        1 => LoanListing.None,
        2 => LoanListing.Unavailable,
        _ => null
    };

    private static string Describe(TransferListing? transfer, LoanListing? loan)
    {
        return $"transfer status {transfer?.ToString() ?? "unknown"}, loan status {loan?.ToString() ?? "unknown"}";
    }
}
