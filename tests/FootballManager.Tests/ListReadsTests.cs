using FootballManager.Application.Exceptions;
using FootballManager.Infrastructure.Clients;

namespace FootballManager.Tests;

public class ListReadsTests
{
    // A focus the game no longer holds under its id fails its read; the squad and the other lists still answer.
    [Fact]
    public async Task A_list_the_game_cant_read_is_passed_over()
    {
        var reads = await ListReads.SkippingUnansweredAsync<string>(
        [
            Task.FromResult("squad"),
            Task.FromException<string>(new GameUnavailableException("No item of 'ScoutingInfo.RecruitmentFocusesList' has UniqueId '13'")),
            Task.FromResult("shortlist")
        ]);

        Assert.Equal(["squad", null, "shortlist"], reads);
    }

    [Fact]
    public async Task When_no_list_answers_the_game_is_out_of_reach()
    {
        await Assert.ThrowsAsync<GameUnavailableException>(() => ListReads.SkippingUnansweredAsync<string>(
        [
            Task.FromException<string>(new GameUnavailableException("not running")),
            Task.FromException<string>(new GameUnavailableException("not running"))
        ]));
    }

    [Fact]
    public async Task Other_failures_pass_through()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => ListReads.SkippingUnansweredAsync<string>(
        [
            Task.FromResult("squad"),
            Task.FromException<string>(new InvalidOperationException("bug"))
        ]));
    }
}
