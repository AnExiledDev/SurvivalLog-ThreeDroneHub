namespace ThreeDroneHub.Core;

/// <summary>What the hub's row in the furniture table says: which model it uses, and which line describes it.</summary>
public readonly record struct HubLook(string Model, string Description);

/// <summary>
/// Picks what the Drone Control Hub's row should say. The model decides how many pads the hub has: the game still has
/// pad positions for both, two on the current one and three on the old one. The row's normal values are remembered the
/// first time they are seen, so turning the setting off puts them back.
/// </summary>
public sealed class HubRow
{
    public static readonly HubLook ThreePads = new("P_DroneConsole_001", "ConstantText_Text_DroneHub_Des_Legacy");

    private HubLook? _normal;

    /// <summary>What to write to the row, or null when it is already right.</summary>
    public HubLook? Change(HubLook now, bool wantThreePads)
    {
        var isThreePads = now.Model == ThreePads.Model;

        if (!isThreePads) _normal = now;

        if (wantThreePads) return isThreePads ? null : ThreePads;

        return isThreePads ? _normal : null;
    }
}
