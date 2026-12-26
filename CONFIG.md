# Three Drone Hub settings

Settings live in `BepInEx\config\com.dev.survivallog.threedronehub.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. You don't need to restart the game after changing one on the Mods screen. Delete the file to get the defaults back.

Both settings only change saves on the Winter Rules. On the Autumn Rules, the hub and the school already work the old way.

## Hub

| Setting | Default | What it does |
| --- | --- | --- |
| `ThreePads` | `true` | The Drone Control Hub is the old one with three pads. When `false`, it has two pads. Takes effect the next time a save or a place loads. |

If you turn it off with three drones parked, the game moves the third drone to a free pad. If there is none, it packs the drone back into a Drone Package and leaves it in the entryway. Anything the drone was carrying is dropped on the ground.

## Drones

| Setting | Default | What it does |
| --- | --- | --- |
| `SecondSchoolDrone` | `true` | The Abandoned School has a second Abandoned Drone, in a Junk Box, once per loop. Takes effect the next time you go to the school. |

If the Junk Box is full, the drone goes in the Cardboard Box that holds the first one. If that is full too, the mod tries again on your next visit.
