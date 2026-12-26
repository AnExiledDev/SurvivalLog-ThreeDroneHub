namespace ThreeDroneHub.Core;

/// <summary>Where the second Abandoned Drone goes, and when.</summary>
public static class SchoolDrone
{
    /// <summary>The Abandoned School.</summary>
    public const int School = 1002;

    /// <summary>The Abandoned Drone, the item a workbench turns into a drone.</summary>
    public const int Item = 9044;

    /// <summary>The Junk Box that held the second drone before the Winter update.</summary>
    public const int JunkBox = 67042;

    /// <summary>The Cardboard Box that holds the first one, used when the Junk Box is full.</summary>
    public const int CardboardBox = 9181;

    /// <summary>Marks the loop's drone as placed. Tags start over with each loop, like the school's loot.</summary>
    public const string PlacedTag = "EXILED_ThreeDroneHub_SchoolDrone";

    /// <summary>Saves on the Autumn Rules still have both drones, and cat saves have no hub.</summary>
    public static bool IsDue(bool isOn, bool isWinterSave, bool isCatSave, int place, bool isPlaced) =>
        isOn && isWinterSave && !isCatSave && place == School && !isPlaced;
}
