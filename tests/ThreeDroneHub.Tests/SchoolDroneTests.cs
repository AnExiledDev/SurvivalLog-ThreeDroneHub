using ThreeDroneHub.Core;
using Xunit;

namespace ThreeDroneHub.Tests;

public class SchoolDroneTests
{
    private const int HardwareStore = 1000;

    [Fact]
    public void The_drone_is_due_on_a_winter_visit_to_the_school()
    {
        Assert.True(SchoolDrone.IsDue(isOn: true, isWinterSave: true, isCatSave: false, SchoolDrone.School, isPlaced: false));
    }

    [Theory]
    [InlineData(false, true, false, SchoolDrone.School, false)] // turned off
    [InlineData(true, false, false, SchoolDrone.School, false)] // Autumn Rules already have both drones
    [InlineData(true, true, true, SchoolDrone.School, false)]   // cat save
    [InlineData(true, true, false, HardwareStore, false)]       // somewhere else
    [InlineData(true, true, false, SchoolDrone.School, true)]   // this loop's drone was placed before
    public void The_drone_is_not_due(bool isOn, bool isWinterSave, bool isCatSave, int place, bool isPlaced)
    {
        Assert.False(SchoolDrone.IsDue(isOn, isWinterSave, isCatSave, place, isPlaced));
    }
}
