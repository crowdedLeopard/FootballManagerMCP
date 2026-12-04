using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Tactics.SetPieces;
using NSubstitute;

namespace FootballManager.Tests;

public class SetPieceServiceTests
{
    private const int Edwards = 1;
    private const int Bibby = 2;
    private const int Winslade = 3;
    private const int Hewitt = 4;

    private readonly ISetPieceGameClient _game = Substitute.For<ISetPieceGameClient>();
    private readonly SetPieceService _setPieces;

    public SetPieceServiceTests()
    {
        _setPieces = new SetPieceService(_game);
        _game.GetSquadAsync(Arg.Any<CancellationToken>()).Returns(new Dictionary<int, string>
        {
            [Edwards] = "Edwards", [Bibby] = "Bibby", [Winslade] = "Winslade", [Hewitt] = "Hewitt"
        });
    }

    [Fact]
    public void The_plan_removes_from_the_bottom_adds_at_the_end_then_moves_up_one_place_at_a_time()
    {
        var steps = TakerListPlanner.Plan([Bibby, Winslade, Edwards], [Edwards, Hewitt, Bibby]);

        Assert.Equal(
        [
            new TakerStep(TakerAction.Remove, Winslade, 1, 1),
            new TakerStep(TakerAction.Add, Hewitt, 2, 2),
            new TakerStep(TakerAction.Move, Edwards, 1, 0),
            new TakerStep(TakerAction.Move, Hewitt, 2, 1)
        ], steps);
    }

    [Fact]
    public void A_list_already_as_wanted_needs_no_steps()
    {
        Assert.Empty(TakerListPlanner.Plan([Edwards, Bibby], [Edwards, Bibby]));
    }

    [Fact]
    public async Task The_dry_run_plans_both_sides_and_sends_nothing()
    {
        _game.GetTakerListAsync(SetPieceKind.Corners, Arg.Any<SetPieceSide>(), Arg.Any<CancellationToken>())
            .Returns(Takers(Bibby, Edwards));

        var change = (await _setPieces.SetTakersAsync(SetPieceKind.Corners, SetPieceSide.Both, [Edwards, Bibby], apply: false)).Value;

        Assert.Equal(["Corners, Left", "Corners, Right"], change.Lists.Select(list => list.List));
        Assert.All(change.Lists, list => Assert.Equal(["Move Edwards from 2nd to 1st"], list.Steps));
        Assert.Null(change.Done);
        await _game.DidNotReceiveWithAnyArgs().SendTakerStepAsync(default, default, default!, default);
    }

    [Fact]
    public async Task A_player_given_twice_or_outside_the_squad_is_refused()
    {
        Assert.True((await _setPieces.SetPenaltyTakersAsync([Edwards, Edwards], apply: false)).IsFailed);
        Assert.True((await _setPieces.SetPenaltyTakersAsync([99], apply: false)).IsFailed);
    }

    [Fact]
    public async Task Applying_sends_each_step_and_reads_the_list_back()
    {
        _game.GetPenaltyTakersAsync(Arg.Any<CancellationToken>())
            .Returns(Takers(Bibby, Edwards), Takers(Bibby, Edwards, Winslade), Takers(Bibby, Winslade, Edwards), Takers(Winslade, Bibby, Edwards));

        var change = (await _setPieces.SetPenaltyTakersAsync([Winslade, Bibby, Edwards], apply: true)).Value;

        Assert.Equal(["Add Winslade", "Move Winslade from 3rd to 2nd", "Move Winslade from 2nd to 1st"], change.Lists[0].Steps);
        Assert.True(change.Done);
        await _game.Received(3).SendPenaltyStepAsync(Arg.Any<TakerStep>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_step_the_game_ignores_stops_the_list()
    {
        _game.GetPenaltyTakersAsync(Arg.Any<CancellationToken>()).Returns(Takers(Bibby));

        var change = (await _setPieces.SetPenaltyTakersAsync([Bibby, Edwards], apply: true)).Value;

        Assert.False(change.Done);
        Assert.Single(change.Notes);
        await _game.Received(1).SendPenaltyStepAsync(Arg.Any<TakerStep>(), Arg.Any<CancellationToken>());
    }

    private static List<SetPieceTaker> Takers(params int[] ids)
    {
        return ids.Select(id => new SetPieceTaker { PlayerId = id, Name = $"P{id}" }).ToList();
    }
}
