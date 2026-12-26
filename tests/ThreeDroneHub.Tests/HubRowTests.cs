using ThreeDroneHub.Core;
using Xunit;

namespace ThreeDroneHub.Tests;

public class HubRowTests
{
    private static readonly HubLook TwoPads = new("P_DroneConsole_002", "Furniture_Des_9080");

    [Fact]
    public void Turned_on_the_hub_gets_the_old_model_and_its_description()
    {
        var change = new HubRow().Change(TwoPads, wantThreePads: true);

        Assert.Equal(new HubLook("P_DroneConsole_001", "ConstantText_Text_DroneHub_Des_Legacy"), change);
    }

    [Fact]
    public void A_hub_that_already_has_three_pads_is_left_alone()
    {
        Assert.Null(new HubRow().Change(HubRow.ThreePads, wantThreePads: true));
    }

    [Fact]
    public void Turned_off_from_the_start_nothing_changes()
    {
        Assert.Null(new HubRow().Change(TwoPads, wantThreePads: false));
    }

    [Fact]
    public void Turned_off_later_the_row_goes_back_to_what_the_game_had()
    {
        var row = new HubRow();
        var changed = row.Change(TwoPads, wantThreePads: true)!.Value;

        Assert.Equal(TwoPads, row.Change(changed, wantThreePads: false));
    }

    [Fact]
    public void After_the_game_reloads_its_tables_the_hub_is_changed_again()
    {
        var row = new HubRow();
        row.Change(TwoPads, wantThreePads: true);
        var reloaded = new HubLook("P_DroneConsole_003", "Furniture_Des_New");

        Assert.Equal(HubRow.ThreePads, row.Change(reloaded, wantThreePads: true));
        Assert.Equal(reloaded, row.Change(HubRow.ThreePads, wantThreePads: false));
    }

    [Fact]
    public void A_game_that_ships_three_pads_itself_is_left_alone_when_turned_off()
    {
        Assert.Null(new HubRow().Change(HubRow.ThreePads, wantThreePads: false));
    }
}
