using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Mentoring;
using NSubstitute;

namespace FootballManager.Tests;

public class MentoringServiceTests
{
    private const int Sullivan = 1;
    private const int Bedford = 2;
    private const int Myers = 3;
    private const int Hewitt = 4;
    private const int Seager = 5;

    private readonly IMentoringGameClient _game = Substitute.For<IMentoringGameClient>();
    private readonly MentoringService _mentoring;

    public MentoringServiceTests()
    {
        _mentoring = new MentoringService(_game);
        _game.GetGroupsAsync(Arg.Any<CancellationToken>()).Returns(Groups((Sullivan, Bedford, Myers), (Hewitt, null, null)));
        _game.GetSquadAsync(Arg.Any<CancellationToken>()).Returns(new Dictionary<int, string>
        {
            [Sullivan] = "Sullivan", [Bedford] = "Bedford", [Myers] = "Myers", [Hewitt] = "Hewitt", [Seager] = "Seager"
        });
    }

    [Fact]
    public async Task Nothing_to_change_is_refused_without_asking_the_game()
    {
        var result = await _mentoring.SetGroupAsync(1, [], [], apply: false);

        Assert.True(result.IsFailed);
        await _game.DidNotReceiveWithAnyArgs().GetGroupsAsync(default);
    }

    [Fact]
    public async Task The_dry_run_plans_a_swap_and_sends_nothing()
    {
        var change = (await _mentoring.SetGroupAsync(1, [Seager], [Myers], apply: false)).Value;

        Assert.Equal([Sullivan, Bedford, Myers], change.MembersFrom.Select(m => m.PlayerId));
        Assert.Equal([Sullivan, Bedford, Seager], change.MembersTo.Select(m => m.PlayerId));
        Assert.Equal("Seager", Assert.Single(change.Added).Name);
        Assert.Equal(Myers, Assert.Single(change.Removed).PlayerId);
        Assert.Null(change.Done);
        await _game.DidNotReceiveWithAnyArgs().SetMembersAsync(default, default!);
    }

    [Fact]
    public async Task Going_over_the_group_size_is_refused()
    {
        var result = await _mentoring.SetGroupAsync(1, [Seager], [], apply: false);

        Assert.True(result.IsFailed);
    }

    [Fact]
    public async Task A_player_in_another_group_is_refused()
    {
        var result = await _mentoring.SetGroupAsync(1, [Hewitt], [Myers], apply: false);

        Assert.True(result.IsFailed);
    }

    [Fact]
    public async Task Removing_a_player_not_in_the_group_is_refused()
    {
        var result = await _mentoring.SetGroupAsync(2, [], [Myers], apply: false);

        Assert.True(result.IsFailed);
    }

    [Fact]
    public async Task Applying_sends_the_whole_new_member_list_and_reads_it_back()
    {
        _game.GetGroupsAsync(Arg.Any<CancellationToken>())
            .Returns(Groups((Sullivan, Bedford, Myers), (Hewitt, null, null)), Groups((Sullivan, Bedford, Seager), (Hewitt, null, null)));

        var change = (await _mentoring.SetGroupAsync(1, [Seager], [Myers], apply: true)).Value;

        await _game.Received(1).SetMembersAsync(1, Arg.Is<IReadOnlyList<int>>(ids => ids.SequenceEqual(new[] { Sullivan, Bedford, Seager })), Arg.Any<CancellationToken>());
        Assert.True(change.Done);
    }

    private static MentoringGroups Groups((int A, int? B, int? C) first, (int A, int? B, int? C) second)
    {
        return new MentoringGroups
        {
            MaxGroupSize = 3,
            Groups = [Group(1, first), Group(2, second)]
        };

        static MentoringGroup Group(int id, (int A, int? B, int? C) members) => new()
        {
            Id = id,
            Name = $"Mentoring Group {id}",
            Members = new[] { members.A, members.B, members.C }
                .OfType<int>()
                .Select(player => new MentoringMember { PlayerId = player, Name = $"P{player}" })
                .ToList()
        };
    }
}
