# Changelog

All notable changes to Better Traders Guild will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!-- Entries are short one-liners ready to paste as Steam Workshop change notes: what changed for the player, no rationale, no def names, no sub-bullets. -->

## [Unreleased]

### Added

- A setting, on by default, that makes Traders Guild settlement maps larger so a big gravship has room to land beside the platform.

### Fixed

- A defeated garrison can no longer call in a reinforcement raid in the moment after its defeat.
- The smuggler's den map is larger, so a big gravship has room to land beside the platform.
- The smuggler's den now only appears beside Traders Guild settlements that are in space, not ones another mod places in the atmosphere or on the ground.
- A Traders Guild settlement that another mod places on the ground keeps its ground base instead of generating as an orbital platform.

## [1.3.4] - 2026-11-18

### Fixed

- The Exiled Traders scenario now lets you choose a starting gravship under Vanilla Gravship Expanded.
- The scenario editor parts and the force claim button can now be translated.

### Changed

- Settings, scenario, quest and Workshop text reworded to read more like vanilla, in every language.

## [1.3.3] - 2026-10-29

### Changed

- Smaller download: developer comments stripped from the shipped XML, and images losslessly recompressed.

## [1.3.2] - 2026-10-27

### Fixed

- The dev-mode Spawn world object tool now works in orbit and asks which faction owns a spawned settlement, instead of creating an ownerless one that floods the log with errors.

## [1.3.1] - 2026-10-18

### Changed

- The mod preview image shows the RimWorld 1.7 badge.

## [1.3.0] - 2026-10-16

### Added

- RimWorld 1.7 support.
- Settings sliders cap how many stacks and how much wealth a cargo vault spawns; the rest stays in the trade inventory.
- Under Vanilla Gravship Expanded 2, a hackable salvager dropship sits parked at the smuggler's den.

### Changed

- The smuggler's den vault reward icon shows the open hatch, which reads better at quest-dialog size.
- Mid-tier guild defenders wear the combat vacsuit under Vanilla Gravship Expanded 2.
- Crew quarters outfit stands show finer wardrobes, with prestige and modded armor sets when available.
- The settings window's reset button uses the game's own Restore defaults label.

### Fixed

- The smuggler's den reward icon no longer goes blank after switching language without restarting the game.
- Defender percentage sliders round to the nearest step instead of truncating.

## [1.2.0] - 2026-09-12

### Added

- Vanilla Gravship Expanded 2 support, layering BTG's fittings onto its Traders Guild station.
- A working guild shuttle under VGE2.
- "Spacer-tier defenders" setting to restore vanilla defender gear and garrisons.
- Commissioned cargo vault textures by IcingWithCheeseCake.

### Fixed

- Outfit-stand apparel now faction-coloured for Workshop installs of Vanilla Expanded Framework.
- Civilians no longer drop carried infants while escaping a raid.
- A hostile Traders Guild now offers the smuggler's den quest at the normal rate.

### Changed

- Settings reorganised; VGE2-inert options greyed out.
- Translations updated for all nine languages.

## [1.1.1] - 2026-08-22

### Fixed

- Fixed a red startup error ("Failed to find PawnsArrivalModeDef named CWTL_ChooseWhereToLand") and broken landing-spot attacks for players also running Choose Where To Land. BTG's compatibility patches for other mods (CWTL, HAR, VREA) were applied before defs loaded, which could run the target mod's initialization too early; they now apply after def load. (#2)

## [1.1.0] - 2026-08-22

### Added

**Entrenched settlement defenders** (new AI, opt-out in settings)

- Defenders hold the structure instead of wandering off or auto-fleeing
- They forage food from pallets, crops, paste valves and VNPE dispensers, and hack out of a locked room rather than starve
- They rest when safe, self-tend when critical, and head to the medbay when they can't
- They call in food resupply or reinforcement raids on the comms console
- They hunt intruders, roam when idle, and abandon ship once defeated

**Sheltering civilians** (new nursery AI)

- Non-combatants shelter in the nursery, tucking in and feeding the infants
- They flee by shuttle or pod when the shelter breaks, carrying every infant out
- The caretaker covers the retreat with a masterwork shield belt (and a silvered unique knife with Unique Melee Weapons)
- Children take over the nursery when no adult is left

**Worker mech behaviour**

- Cleansweepers clean their own room
- Paramedics rescue, tend and feed casualties, longjumping to reach them
- Agrihands farm the greenhouse and plant flowers in empty pots
- Idle lifters and fabricors park dormant; all settlement mechs are named

**Smuggler's Den quest**

- A new 3-star quest with a hackable cargo vault, offered even while the Guild is hostile (for goodwill only)
- Aged floors and red corridor lighting set it apart

**Localization**

- Machine-assisted Simplified Chinese, Traditional Chinese, Japanese, Korean, Russian, German, Spanish, French and Brazilian Portuguese, plus localized Workshop pages

**Other**

- Garrison surrenders at a configurable share of security incapacitated (default 80%) instead of a total wipe

### Changed

- Mod settings regrouped by activity, with vanilla-value tags and finer sliders
- Room pets spawn faction-split: dogs Guild, cats factionless
- Decorative plant pots become VGE faux plants when installed

### Fixed

- Settlements no longer count as defeated while defenders or worker mechs still stand
- Defenders no longer path through vacuum or hack out through the airlock
- Many nursery fixes: infant hypothermia, starving sealed in, dropped mid-feed, caretakers competing
- Closed the pod and shuttle attack bypass on Guild settlements
- Cargo vault fixes: stock saving, relock UI by gravship, unforbidden goods, correct defense ownership
- Life support power setting now applies; landing pad pipes connect reliably
- Settings and defs reapply correctly after a mid-session language switch
- Reflection lookups verified at startup, so RimWorld API drift is reported instead of failing silently

### Removed

- Orca Shuttle integration (its texture overflowed the landing pad)
- Salvagers raid boost setting

## [1.0.8] - 2026-06-24

### Fixed

- Caravans now clone each space layer definition rather than reusing the first one seen
- Attack gizmo labels now match case-insensitively
- Fixed world-map performance issue from uncached friendly tile lookups in WorldComponent

## [1.0.7] - 2026-04-10

### Fixed

- Trade request quest gizmo ("Fulfill trade request") now correctly completes the quest instead of opening the regular trade dialog

## [1.0.6] - 2026-04-04

### Added

- Odyssey DLC icon on Preview.png
- Pod launcher fuel tanks are now filled in pod launch bay

### Fixed

- Fully charge batteries in control center server rack subroom
- Prevent player mechs from charging at hostile faction rechargers
- Contract nursery subroom rect for civilian spawning
- Show trader faction hostility reason in trade-blocked messages
- Use trader faction for trade permission checks at TG settlements

### Changed

- Consolidate trade dialog and pod iteration logic into shared helpers

## [1.0.5] - 2026-03-24

### Fixed

- Prevent Empire relation fix dialog from incorrectly appearing in new games where the player becomes hostile with the Empire through normal gameplay

## [1.0.4] - 2026-03-24

### Fixed

- Fix Empire being permanently hostile when using BTG scenarios with Royalty DLC active. Existing saves show a one-time dialog to reset relations
- Fix wallAttachment buildings not being cleared from corridor perimeter zones during settlement generation

## [1.0.3] - 2026-03-19

### Added

- Dynamic item pool discovery for armory, weapons, and books

### Fixed

- Defend against HAR outfit stand crashes during settlement generation
- Downgrade room placement failure from error to warning during BTG generation
- Clone orbit LayerDef instead of constructing from scratch
- Exclude life support units and wall lamps from corridor decoration

## [1.0.2] - 2026-03-18

### Added

- Randomly unlock ~50% of crew quarters subroom doors

### Changed

- Use CollarShirt instead of BasicShirt for crew quarters

### Fixed

- Filter out orbital traders whose faction is absent from the world
- Add Inherit=False to Citizen apparelRequired patch

## [1.0.1] - 2026-03-17

### Added

- Crew quarters shambler apparel tinted with faction color

### Fixed

- Checkpoint barricades blocking corridor airlock reserved zone
- ToolCabinets prefab disabled; re-enabled with conditional VFE Production patch
- Null player faction during world generation when using Layered Atmosphere and Orbit mod

## [1.0.0] - 2025-03-14

### Added

- Trade request quests from Traders Guild orbital settlements
- Independent Traders and Exiled Traders custom scenarios
- Scenario editor UI for all custom ScenParts
- VE Framework faction color tinting for spawned apparel
- Mod icon for loading screen
- Guaranteed SilverInlay trait on crew quarters unique weapons

### Changed

- Swapped airlock blast door and vacuum barrier placement to improve combat fairness
- Extracted translatable strings to language files for localization
- Moved armory outfit stand painting to PrefabDef colorDef system
- Switched trade request quest to use vanilla QuestPart

### Fixed

- Validate negotiator exists before opening trade dialog at TG settlements
- Trade request quest selection weight too low to appear reliably
- Missing MayRequire attributes for Biotech and Royalty DLC content
- Missing SilverInlay weapon trait definition and erroneous Biotech requirement on GoldInlay
- Spawned animal beds using Steel instead of Cloth

## [0.2.0-beta.1] - 2025-01-31

### Added

- Localization support with full English language files
- Custom map generation system with 18 specialized room types and 66 prefabs
- Cargo vault system linking trade inventory to physical hackable cargo
- Autocannon defenses at settlement perimeter exits
- Mech spawning with Lord system for settlement defense
- Transport room, expanded crew quarters with enclosed bedroom subrooms
- Mess hall expansion with larger layout and double dining tables
- Prefab density scaling and freestanding furniture placement
- Cargo vault relock system with auto-cleanup for hatches
- Trade inventory preservation after settlement defeat
- Workshop room enhancements with materials, safety equipment, and atmosphere
- Configurable Life Support Unit power output
- Room filth scatter for lived-in atmosphere
- Sentry drone spawning with configurable count

### Changed

- Overhauled trader rotation system with deterministic virtual schedules
- Expanded trader pool from 4 base types to all orbital traders, including mod-added
- Overhauled mod settings UI with expanded configuration options
- Extended trader rotation interval range to 5-60 days (was 5-30)
- Reorganized Defs directory structure for maintainability
- Centralized DefRefs system with DefOf classes
- Renamed cargo hold to cargo vault throughout
- Refined stock management to prevent mid-visit regeneration

### Fixed

- Space tile caravan crashes when pathing to orbital settlements
- DLC gating for mod integration content (Anomaly, VE Framework)
- Cargo vault edge cases during settlement defeat
- Wall overwriting door in CommandersBedroom prefab
- Landing pad pipes not connecting to actual structure walls
- Middle strip wall and exclusion zone calculations in crew quarters subroom packing
- Room generation parameter balance issues
- PlantPot RoomPartDef missing stuffDef causing MakeThing errors

## [0.1.0-alpha.2] - 2025-11-09

### Fixed

- Gift transport pods can now reach Traders Guild settlements even when hostile, preserving vanilla behavior for repairing relations
- Corrected invalid floor type in BTG_OrbitalNursery.xml (`CarpetBlueLight` → `CarpetBluePastel`)

## [0.1.0-alpha.1] - 2025-11-06

### Added

- Peaceful settlement visits to Traders Guild orbital bases (requires Neutral or better relations)
- Signal jammer bypass for friendly Traders Guild settlements
- "Visit for Trade" world map gizmos on friendly settlements
- Caravan pathing to space-layer settlements
- Dynamic trader rotation system with 4 orbital trader types (Bulk Goods, Combat Supplier, Exotic Goods, Pirate Merchant)
- Settlement-specific rotation schedules with configurable interval (5-30 days)
- Docked vessel display on world map inspection
- Custom settlement layout system with 18 room types and 10 prefabs

### Known Issues

- Settlement generation is WIP

[1.3.4]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.3.4
[1.3.3]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.3.3
[1.3.2]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.3.2
[1.3.1]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.3.1
[1.3.0]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.3.0
[1.2.0]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.2.0
[1.1.1]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.1.1
[1.1.0]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.1.0
[1.0.8]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.8
[1.0.7]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.7
[1.0.6]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.6
[1.0.5]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.5
[1.0.4]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.4
[1.0.3]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.3
[1.0.2]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.2
[1.0.1]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.1
[1.0.0]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v1.0.0
[0.2.0-beta.1]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v0.2.0-beta.1
[0.1.0-alpha.2]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v0.1.0-alpha.2
[0.1.0-alpha.1]: https://github.com/sam-hunt/BetterTradersGuild/releases/tag/v0.1.0-alpha.1
