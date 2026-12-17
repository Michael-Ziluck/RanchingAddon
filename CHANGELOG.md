# Changelog

## 3.0.3

- Add growth bonuses and hover percentages for moose calves, lox calves, piglets and wolf cubs. Each species has its own growth factor (default 2 at skill 100) and hover threshold (default 30).

## 3.0.2 - 2026-10-06

- Separate the ownership clock from growth calculations and name the calculation limits explicitly.
- Reuse the nearest player's network component during a growth update.
- Add simulated growth and hover hook checks, plus clock and transpiler boundary tests.
- Include every check project in dependency updates.
- Maintainer confirmed the current build works as intended in game.

## 3.0.1

- Add skill-gated incubation percentage and remaining time to chicken and Asksvin egg hover text.
- Display stacked and inactive egg states without changing incubation speed or network data.
- Use each species' existing Growth Info Level Requirement for both juvenile growth and egg information.
- Test egg species selection, timer boundaries, stack status, and the installed egg-hover patch target.

## 3.0.0

- Rename the package, assembly, and display name to RanchingAddon. Remove the old chick addon before installing this replacement.
- Add skill-scaled Asksvin hatchling maturation and growth percentage on hover, with separate synchronized settings.
- Retain the plugin/config identity, chick settings, and saved chick growth bonuses.
- Require original Ranching 1.1.9; document its existing Asksvin support without duplicating its benefits.
- Add species/hover checks, actual game-IL patch checks, and a Gale test checklist.
- Keep publishing disabled pending in-game verification.

## 2.0.1

- Use `RanchingChickAddon` for the README title while retaining the existing Thunderstore listing.
- Move build, package, and publishing scripts into `ci` and normalize `tests/checks`.
- Restore checksum-pinned ServerSync at build time instead of storing the dependency DLL in Git.
- Add repository sponsorship links and automatic dependency update checks.

## 2.0.0

- Formally target Valheim 1.0; compiled and checked against 1.0.16.
- Require BepInExPack Valheim 5.4.2350.
- Add GitHub Actions builds and automatic publication of new versions from main.
- Add Hexium publishing scaffolding, disabled until DocZee is approved.
- Keep plugin IDs and configuration files stable for existing installations.
- Update bundled ServerSync to v1.20, compiled for Valheim 1.0.

## 1.0.0

- Standalone add-on for original Ranching, using plugin ID `com.ziluck.valheim.ranchingchickaddon`.
- Configurable, skill-scaled chick growth within 10 metres of a player.
- Configurable skill requirement for growth percentage on hover.
- Owner-only bonus accumulation and host-synchronized configuration.
- Detect the earlier experimental Ranching fork to avoid duplicate growth effects.
- Include a build-and-package script for Thunderstore.
