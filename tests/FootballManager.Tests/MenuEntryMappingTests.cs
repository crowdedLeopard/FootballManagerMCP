using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Dtos.Scouting;
using Mapster;

namespace FootballManager.Tests;

public class MenuEntryMappingTests
{
    private static readonly TypeAdapterConfig Config = Configured();

    // A player's transfer status while he's listed at his own request, as the game sends it: the option in force is
    // ticked in its RowData, and the wrapper beside the RowData greys it out.
    [Fact]
    public void A_wrapped_entry_keeps_its_tick_and_the_wrappers_greying_out()
    {
        var item = new BridgeMenuItemDto
        {
            Text = "Transfer Status",
            Event = 0,
            ChildList =
            [
                new BridgeMenuItemDto { Disabled = true, RowData = new BridgeMenuItemDto { Text = "Transfer listed", Event = 44, Ticked = true } },
                new BridgeMenuItemDto { Disabled = false, RowData = new BridgeMenuItemDto { Text = "No status set", Event = 44, Ticked = false } }
            ]
        };

        var entry = item.Adapt<MenuEntry>(Config);

        Assert.Equal("Transfer listed", entry.Children[0].Label);
        Assert.True(entry.Children[0].IsTicked);
        Assert.False(entry.Children[0].CanRun);
        Assert.False(entry.Children[1].IsTicked);
        Assert.True(entry.Children[1].CanRun);
    }

    private static TypeAdapterConfig Configured()
    {
        var config = new TypeAdapterConfig();
        new Infrastructure.Mappings.MappingConfig().Register(config);
        return config;
    }
}
