# RanchingAddon

Your **Ranching** skill speeds up growth for chicks, Asksvin hatchlings, moose calves, lox calves, piglets and wolf cubs. Hover over a juvenile to see its growth percentage.

[Source and build instructions on GitHub](https://github.com/Michael-Ziluck/RanchingAddon)

## Features

- The nearest player within 10 metres supplies the Ranching skill for growth. Defaults give 2x speed at Ranching 100 and 1.5x at 50.
- Each species has its own growth factor and hover threshold. By default you can see growth at Ranching 30.
- Incubating eggs show percentage and time remaining; stacked and inactive eggs show their status. Egg incubation speed is unchanged.
- Saved bonus growth age, with owner-only updates and no bonus for time spent unloaded.
- Host/server-synchronized configuration, locked to admins by default.

Original Ranching already applies taming speed/XP, calming, increased tamed-creature slaughter drops/XP, hunger information, breeding information, and offspring level bonuses to Asksvin. This addon uses those existing benefits without multiplying them twice. Configure them in Ranching's own settings.

Egg incubation speed and adult animals are unaffected. Chicken and Asksvin eggs show incubation percentage and time remaining at the corresponding species' hover level, or a stacked/inactive status. Existing chick settings and saved bonus growth are preserved.

## Requirements and upgrading

Requires **original Smoothbrain Ranching 1.1.9 or later** and BepInExPack Valheim 5.4.2350. Install both mods on **every participating client and the host/dedicated server** so creature ownership can move safely between peers.

**Thunderstore users must install Ranching 1.1.9 manually before this addon.** Thunderstore only has Ranching 1.1.6, which this addon cannot load with. Download Ranching 1.1.9 from [Hexium](https://valheim.hexium.gg/mods/Smoothbrain/Ranching) and install its `BepInEx` folder into the same game or mod-manager profile. Keep only one Ranching DLL. The Hexium package installs this dependency automatically.

**RanchingAddon replaces RanchingChickAddon / Ranching_Chick_Addon. Remove the old addon before installing this package.** Do not use the earlier experimental Ranching fork or install duplicate copies of Ranching.

The configuration filename stays `BepInEx/config/com.ziluck.valheim.ranchingchickaddon.cfg` so your existing settings carry over. The `Chicks`, `Asksvin`, `Moose`, `Lox`, `Boar` and `Wolf` sections each have a growth factor (1-10) and a `Growth Info Level Requirement` (0-100). Set the factor to 1 to stop earning bonus age. Set the level to 0 to hide progress for that species.

## Recommended optional dependency

[shudnal ConfigurationManager](https://thunderstore.io/c/valheim/p/shudnal/ConfigurationManager/) lets you edit the settings in-game. It is optional; the mod also works with the configuration file alone.

## Compatibility and testing

Targets Valheim 1.0, built against 1.0.32. Automated checks cover growth calculations, simulated hooks, and actual game IL. See the [test checklist](https://github.com/Michael-Ziluck/RanchingAddon/blob/main/docs/testing.md).

If you'd like to support ongoing modding work, [Ko-fi](https://ko-fi.com/doczee) is available.

## Check out my other mods

- [HenEggPickup](https://thunderstore.io/c/valheim/p/DocZee/HenEggPickup/) - automatically collects chicken eggs once enough adult hens are nearby.
- [AnimalFeedGuard](https://thunderstore.io/c/valheim/p/DocZee/AnimalFeedGuard/) - keeps animal feed on the ground near tamed animals instead of letting automatic pickup collect it.
