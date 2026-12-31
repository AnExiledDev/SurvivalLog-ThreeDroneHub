using BepInEx;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using HarmonyLib;
using ThreeDroneHub.Adapters;

namespace ThreeDroneHub;

[BepInPlugin(Guid, "Three Drone Hub", Version)]
[BepInDependency(ToolkitGuid, ">=0.19.0")]
public sealed class Plugin : BasePlugin
{
    private const string Guid = "com.dev.survivallog.threedronehub";
    private const string Version = "0.1.1";
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";

    public override void Load()
    {
        var threePads = Config.Bind("Hub", "ThreePads", true,
            "When true, the Drone Control Hub is the old one with three pads. When false, it has two pads. Only changes saves on the Winter Rules, since the hub always has three pads on the Autumn Rules. Takes effect the next time a save or a place loads.\n" +
            "设为 true 时，无人机中控台恢复为有三个机位的旧版。设为 false 时为两个机位。只影响冬季规则的存档，秋季规则的中控台一直是三个机位。下次读档或进入地点时生效。");
        var schoolDrone = Config.Bind("Drones", "SecondSchoolDrone", true,
            "When true, the Abandoned School has a second Abandoned Drone, like it did before the Winter update. It is in a Junk Box there, once per loop. You need it to fill the third pad. Only changes saves on the Winter Rules. Takes effect the next time you go to the school.\n" +
            "设为 true 时，废弃学校里会有第二架废弃无人机，和冬季更新之前一样。它在那里的一个杂物箱中，每次轮回一架。要用上第三个机位就需要它。只影响冬季规则的存档。下次前往学校时生效。");

        Log.LogInfo($"===== Three Drone Hub {Version} started");
        HubHooks.Apply(new PatchKit(new Harmony(Guid), Write), Write);
        LiveSettings.Watch(() => HubHooks.Use(threePads.Value, schoolDrone.Value), threePads, schoolDrone);
    }

    // A hook that could not go in is an error, so the Mod Manager can show the mod may need an update.
    private void Write(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogInfo(message);
    }
}
