using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.Battle.Show;
using ThreeDroneHub.Core;

namespace ThreeDroneHub.Adapters;

/// <summary>
/// The hub's row is changed as a save or a place starts loading (AgentModelManager.AddRes_Config_BattleAgent, called once
/// per load before the game reads any furniture model). Changing it later would leave the hub standing with one model and
/// the pads of the other. The school drone goes in right after the game puts in its own missing items
/// (AgentManager.BackfillLegacyGuidanceItems), when the boxes are there. Every hook fails soft.
/// </summary>
internal static class HubHooks
{
    private const int DroneHub = 9080;

    private static readonly HubRow Row = new();

    private static PatchKit? _hooks;
    private static Action<string> _log = _ => { };
    private static bool _wantThreePads;
    private static bool _wantSchoolDrone;

    public static void Apply(PatchKit hooks, Action<string> log)
    {
        _hooks = hooks;
        _log = log;

        hooks.Patch(typeof(HubHooks), typeof(AgentModelManager), nameof(AgentModelManager.AddRes_Config_BattleAgent),
            prefix: nameof(BeforeFurnitureLoads), done: "hooked the furniture load", consequence: "the Drone Control Hub keeps two pads");
        hooks.Patch(typeof(HubHooks), typeof(AgentManager), nameof(AgentManager.BackfillLegacyGuidanceItems),
            postfix: nameof(AfterMissingItemsAdded), done: "hooked the school's boxes", consequence: "the Abandoned School has no second drone");
    }

    public static void Use(bool threePads, bool schoolDrone)
    {
        _wantThreePads = threePads;
        _wantSchoolDrone = schoolDrone;
    }

    private static void BeforeFurnitureLoads()
    {
        try
        {
            var rows = GameSingleton.Existing<ConfigManager>()?._Config_Furniture_Dict;

            if (rows == null || !rows.TryGetValue(DroneHub, out var row) || row == null) return;
            if (Row.Change(new HubLook(row._ResName_k__BackingField, row._Des_k__BackingField), _wantThreePads) is not { } look) return;

            row._ResName_k__BackingField = look.Model;
            row._Des_k__BackingField = look.Description;
            _log(_wantThreePads ? "the Drone Control Hub has three pads" : "the Drone Control Hub is back to two pads");
        }
        catch (Exception ex)
        {
            _hooks?.Fail("changing the Drone Control Hub", ex);
        }
    }

    private static void AfterMissingItemsAdded(AgentManager __instance, GameSaveData __0)
    {
        try
        {
            if (!_wantSchoolDrone || __0 == null) return;

            var world = GameSingleton.Existing<BattleLogicWorld>();

            if (world?._TagManager is not { } tags || world._ItemManager is not { } items) return;
            if (!SchoolDrone.IsDue(_wantSchoolDrone, GameKey.IsCurrentWinterSave, GameKey.IsCatEpisodeSave(__0), __0.InitChapterId, tags.HasTag(SchoolDrone.PlacedTag))) return;
            if (!Place(__instance, items, SchoolDrone.JunkBox) && !Place(__instance, items, SchoolDrone.CardboardBox))
            {
                _log("no box at the Abandoned School has room for the second drone, trying again on the next visit");

                return;
            }

            var placed = new Il2CppSystem.Collections.Generic.List<string>();

            placed.Add(SchoolDrone.PlacedTag);
            tags.AddTags(placed);
            _log("put the second Abandoned Drone in the Abandoned School");
        }
        catch (Exception ex)
        {
            _hooks?.Fail("putting the second drone in the Abandoned School", ex);
        }
    }

    private static bool Place(AgentManager agents, ItemManager items, int box)
    {
        var rows = GameSingleton.Existing<ConfigManager>()?._Config_Furniture_Dict;
        var boxes = agents.GetFurnituresByConfigId(box);

        if (rows == null || boxes == null || !rows.TryGetValue(box, out var row) || row == null) return false;

        foreach (var furniture in boxes)
        {
            if (furniture != null && AgentManager.TryPlaceBackfillItem(items, furniture, row, SchoolDrone.Item)) return true;
        }

        return false;
    }
}
