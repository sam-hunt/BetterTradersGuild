# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Better Traders Guild** is a RimWorld 1.6 and 1.7 mod that expands player interactions with the Traders Guild faction. Requires Odyssey DLC and Harmony.

**Key Features:**

- Peaceful shuttle caravan trading visits to orbital settlements when relations are good
- Dynamic orbital trader rotation system with deterministic schedules per settlement
- Custom settlement generation with specialized room types and focus on sense of inhabitation
- Hackable cargo vault system linking trade inventory to physical cargo

## Build Commands

```bash
# Build the mod (outputs to 1.6/Assemblies/ AND atomically redeploys to the RimWorld Mods folder)
dotnet build BetterTradersGuild.sln -c Release

# Build only the main project (also triggers the deploy)
dotnet build Source/1.6/BetterTradersGuild.csproj

# Run tests
dotnet test Tests/1.6/BetterTradersGuild.Tests.csproj

# Clean build artifacts
dotnet clean BetterTradersGuild.sln

# Stage the mod into an arbitrary folder (used by CI; same manifest as the local deploy)
dotnet build Source/1.6/BetterTradersGuild.csproj -c Release \
  -t:StageMod -p:StageDir=/path/to/output/BetterTradersGuild
```

The build compiles against the `Krafs.Rimworld.Ref` NuGet package (pinned to the final 1.6 build, `1.6.4871`) everywhere, locally and in CI; the local RimWorld install is never referenced, only deployed to and decompiled. The install path (auto-detected on Windows/Linux/Mac including WSL targeting a Windows install, or `RIMWORLD_PATH`) decides only whether the build deploys, gated on the game's `Mods/` folder existing so it works on the 1.6 Unity layout and the flat 1.7 Waylith layout alike. The same net472 DLL and the one `1.6/` content tree run on both versions: the 1.7 runtime redirects every `UnityEngine*`/`Unity.*` assembly reference onto its `UnityStubs.dll` with lax binding, and `LoadFolders.xml` lists the same roots under `<v1.6>` and `<v1.7>`. For API inspection (monodis, ilspycmd), the local install is the source of truth, but its assembly is whichever Steam branch is installed (now 1.7), so a decompile-verified call path recorded against 1.6 should say which version it was verified on, and say so again if a re-verification on 1.7 differs. The `rimworld-logs` skill has the per-version paths.

### Deployment

The repo lives in `~/dev/BetterTradersGuild`, separate from the RimWorld Mods folder. Every local build redeploys automatically and atomically — there is no separate clean step to remember.

- **Single source of truth:** what ships is the `_ModFiles` ItemGroup in the `StageMod` target (`Source/1.6/BetterTradersGuild.csproj`) — the only place to edit the manifest. It whitelists by file type per content folder (`About`, `Assemblies`, `Defs`, `Patches`, `Languages`, plus `Textures`/`Sounds` if ever added), matched at the root, under any version folder, and (for `Defs`/`Patches`/`Languages`) under gated compat load roots (`<version>/Mods/<Mod Name>/`, see LoadFolders.xml), so a new content folder of an existing type deploys automatically and only a brand-new file type needs a new line. Only game-loaded types are listed (e.g. `.xml`), so stray dev notes (`README.md`, `RESEARCH.md`) never ship. After the copy it rewrites every staged `.xml` without its comments (the inline `StripXmlComments` task beside it); the repo files are untouched, and everything that reads XML from disk (the checker, the probe, the tests) reads the repo, while the smoke test boots the stripped copy. The Steam upload is this same local deploy, so it ships stripped too.
- **Self-cleaning:** `StageMod` wipes `$(StageDir)` and recopies from source, so renamed/deleted files never linger. The post-build `DeployToModFolder` target calls it with `StageDir = $RIMWORLD_PATH/Mods/BetterTradersGuild` (only when a local RimWorld install is detected).
- **CI reuses the same target:** `.github/workflows/release.yml` invokes `StageMod` with `-p:StageDir=<release dir>` instead of its own `cp` list, so the release zip can't drift from the local deploy. Triggers on `v*.*.*` tags.
- **Release candidates:** the tag scheme includes `X.Y.Z-rc.N` candidates (the `v*.*.*` glob matches them), which are CHANGELOG-less and Workshop-less, with the suffix only in `modVersion` and `AssemblyInformationalVersion`; `release.yml` treats any suffixed tag as a prerelease to match. `/release` (tracked in `.claude/skills/`) encodes the scheme, so change the two together.
- **Stop hook (`.claude/hooks/sync-mod.sh`, tracked):** after each turn, rebuilds+redeploys only when mod source/content actually changed (doc-only turns are a fast no-op) and on failure exits 2 with the errors on stderr, which Claude Code feeds back to the agent so the turn continues; a second failure in the same turn (`stop_hook_active`) only warns, so it cannot loop. Mechanism details are in the script's own header. The hook is tracked and wired by the tracked `.claude/settings.json`; the script is byte-identical across the mod family and derives the solution, project folder and mod name itself, so change it in the RimworldModTemplate and copy it verbatim, never per repo. It logs to `$TMPDIR/BetterTradersGuild-build.log` and bails when no RimWorld install is found, so CI and contributors without the game are unaffected. Its `find` watch list must cover every content root `StageMod` ships (root, any version folder, and the compat roots `Mods/` and `*/Mods/`), or edits under a missed root silently stop redeploying.

**WSL Setup:** Requires `RIMWORLD_PATH` env var in `~/.bashrc` pointing to the Windows RimWorld install (e.g., `/mnt/c/Program Files (x86)/Steam/steamapps/common/RimWorld`). The test suite's 1.6 runtime assemblies come from `~/.local/share/RimWorld-1.6/Managed` by default, or `RIMWORLD_MANAGED_1_6` (see Testing).

## Architecture

### Entry Point

`Source/1.6/Core/ModInitializer.cs` holds the settings accessor, the shared Harmony instance, and the settings-driven def writes. `Harmony.PatchAll()` runs from the Mod subclass constructor (`Core/ModSettings.cs`); all def-derived startup work runs per play-data load via `BTGStartup.Run` (see the per-load startup bullet below).

**Settings Access:** `BetterTradersGuildMod.Settings` provides global access to mod configuration.

### Key Patterns

**Harmony Patching:** All patches use `[HarmonyPatch]` attributes for automatic discovery. Patches are organized by target class in subdirectories under `Patches/`. Most are Postfix patches that check `TradersGuildHelper.IsTradersGuildSettlement()` before modifying behavior.

**Prefix discipline:** Prefer Postfix. A Prefix should only set flags or pre-align state, returning void/true. Skipping the original (`return false`) is a mod-compat hazard — other mods' transpilers and the original's side effects silently die with it — so before writing one, check whether an additive Postfix can express the change (vanilla's condition being a strict subset of ours is what made the den defeat check postfix-able). When a skip is genuinely unavoidable because vanilla's effect must not happen (e.g. `TryDestroyStock` while a settlement map is loaded), scope it tightly to BTG-owned defs/state and preserve any vanilla effects other patches may rely on.

**Patches targeting other mods' methods:** must NOT ride the ctor-time `PatchAll` — applying a detour compiles the target, which runs its declaring type's static ctor before any defs exist, permanently breaking cctors that resolve defs inline (the v1.1.0 `CWTL_ChooseWhereToLand` incident). Gate the class's `Prepare` on `DeferredModPatches.PassActive` and add it to `DeferredModPatches.DeferredPatchClasses` (`Core/`), which applies them once per process from `BTGStartup.Run` after defs load.

**Private patch targets:** resolve via a cached `AccessTools.Method` with `[HarmonyPrepare]`/`[HarmonyTargetMethod]`, never a string-named attribute: on API drift, Prepare skips just that one patch instead of `PatchAll` throwing and aborting every later patch, and a `VerifyPatched()` hook wired into `ReflectionVerification.VerifyAll()` reports the drift at startup (example: `SiteCheckAllEnemiesDefeated`).

**Namespace Convention:** Use `*Patches` suffix for patch namespaces to avoid RimWorld type conflicts (e.g., `SettlementPatches`, `CaravanPatches`).

**DefOf Constants:** Static `[DefOf]` classes in `DefRefs/` provide compile-time safety for XML definitions (e.g., `Factions.TradersGuild`, `LayoutRooms.CommandersQuarters`).

**Per-load startup:** an in-process play-data reload (mid-session language switch) replaces every def instance, but type initializers never re-run — so startup def-writes and def-instance caches must not live in `[StaticConstructorOnStartup]` classes (textures are the exception: the attribute stays so the first `ContentFinder` call is on the main thread, but a BTG-shipped texture must sit behind a getter that re-resolves on Unity-null (`== null`, never `??`), because the reload destroys mod textures and the initializer never re-runs; vanilla-path textures persist and can stay plain statics; example: `Reward_CargoClaim.Icon` in `QuestNode_BTG_SmugglersDen_Rewards.cs`). All def-derived/def-mutating startup work therefore lives in `BTGStartup.Run` (which must stay idempotent), invoked once per load from `Patches/StaticConstructorOnStartupUtility/StaticConstructorOnStartupUtilityCallAll.cs` — its header carries the verified load ordering and the traps in full. New lazy caches of def instances get an `InvalidateCache()` called from `Run()`.

**Room Contents Workers:** Each room type has a `RoomContents_[RoomName].cs` file that handles specialized furniture and pawn spawning using `Prefab` definitions.

**Comments:** In `Source/`, use plain `//` comments only — do **not** write XML doc comments (`///`, `<summary>`, `<param>`, etc.); nothing consumes them there, so they add ceremony without benefit. `Tests/` is exempt: XML doc comments are fine there (they read cleanly on the test helpers and are the most likely place to adopt a tool that parses them).

**Warnings are build errors:** Every compiler and analyzer (Roslynator, Microsoft.Unity.Analyzers) warning fails the build via `TreatWarningsAsErrors` in the csproj(s), locally, in the Stop hook and in CI. Severities in `.editorconfig` at `warning` block the build; `suggestion` is IDE-only. Fix the code, not the severity, unless the rule is wrong for this domain.

**No `?.`/`??`/`??=` on Unity objects:** Never use null propagation or null coalescing on receivers deriving from `UnityEngine.Object` (`Material`, `Texture`, `RenderTexture`, `GameObject`, ...). Unity overloads `==` so destroyed objects compare equal to null; `?.` bypasses the overload with a raw reference check and then throws `MissingReferenceException` on the member access. Use explicit `== null`/`!= null` guards for those types. Verse types (`Thing`, `Pawn`, `ThingComp`, defs) are plain classes where `?.` is fine. Enforced at build time by UNT0007/UNT0008/UNT0023 (Microsoft.Unity.Analyzers). Corollary: never bulk-apply Roslynator's RCS1146 (use conditional access) fixer to Unity-typed receivers; see the note in `.editorconfig`.

### Reflection Verification

BTG reaches private RimWorld members and optional-mod APIs by string-named reflection. To catch API drift at startup instead of as a silent runtime failure (the `lifeSupportUnitPowerOutput` bug), every reflection dependency is self-checked when the game loads. Pattern ported from the sister mod `UniqueWeaponsUnbound`.

- **Single trigger, not a registry:** `ReflectionVerification.VerifyAll()` (`Core/`) runs once per play-data load from `BTGStartup.Run()`. Each looked-up member name still lives in exactly **one** owner — `VerifyAll()` only triggers the checks, so nothing is declared twice or can drift apart.
- **Base-game lookups (Pattern A):** the owning class caches its `FieldInfo`/`MethodInfo` in `static readonly` fields and exposes `public static void VerifyReflection()`, which `Log.Error`s a message naming the member, the user-visible consequence, and "RimWorld API may have changed." Shared base-game members live in single owners under `Helpers/Reflection/` (`TraderTrackerReflection`, `CompHackableReflection`, `RefuelableReflection`); single-consumer ones verify in-place. Every runtime caller still null-guards, so a missing member degrades to a no-op rather than throwing.
- **Optional-mod integrations (Pattern B):** dedicated classes under `Integrations/` (`HARIntegration`, `VEPipesIntegration`) resolve their type/members in a `try/catch` static ctor, expose `static bool Available`, and `Log.Warning` **only when the mod is detected present but a member failed to resolve** (silent when the mod isn't installed). `VerifyAll()` forces each static ctor via `_ = X.Available;`. Exception: `UMWIntegration` holds def *instances*, which a play-data reload replaces, so it resolves in an idempotent `Resolve()` that `VerifyAll()` calls every load instead of a static ctor.
- **Mod-active checks from C#:** always `ModDetection.IsActive(packageId)` (`Integrations/`), never `ModsConfig.IsActive(string)`: the latter is an exact match on the stored ids, and when a packageId is installed both locally and from the Workshop, the Workshop copy is stored with a `_steam` postfix, so the exact match misses it whenever that copy is the active one (the 2026-09-12 vanished-VGE2-notes bug, hit with dev copies installed beside the subscribed builds; a Workshop-only install keeps the plain id, decompile-verified in `ModLister.TryAddMod` on 1.6 and 1.7). The engine's own `MayRequire`/`IfModActive` gates are postfix-tolerant, so XML never had the problem.
- **Adding a new reflection site:** put the lookup in the relevant owner (or a new `Helpers/Reflection/` / `Integrations/` class), add its `VerifyReflection()`/`Available`, and call it from `VerifyAll()`. Note: checks must run against the real game DLL — the `Krafs.Rimworld.Ref` package strips private members, so they can't be unit-tested.

### Map Generation Architecture

BTG uses a declarative, XML-driven approach for custom map generation.

**BTG MapGeneratorDefs:**

| Def                          | Purpose                          | Parent              |
| ---------------------------- | -------------------------------- | ------------------- |
| `BTG_SettlementMapGenerator` | TradersGuild orbital settlements | `SpaceMapGenerator` |
| `BTG_CargoVaultMapGenerator` | Cargo vault pocket maps          | `SpaceMapGenerator` |

**BTG GenSteps (Settlement Pipeline, roughly in order):**

| GenStep                     | Purpose                                                      |
| --------------------------- | ------------------------------------------------------------ |
| `BTG_SettlementPlatform`    | Core structure via `GenStep_OrbitalPlatform` with BTG layout |
| `BTG_SwapPlatformCannons_VGE2` | Under VGE2 only: 2 of the 4 inert corner `GaussCannon`s become faction-owned `VGE_EnemyGaussCannon`s (also in the den pipeline; a factionless turret can never target, so the claim is the point) |
| `BTG_PlaceWallConduitsAndPipes` | HiddenConduit + VE hidden pipes under every wall/door in `SpawnRect`, after room fill (VGE2 pipeline uses the conduits-only `BTG_PlaceWallConduits`; must precede `BTG_ExtendLandingPadPipes`) |
| `BTG_PrimePipeNetworks`     | Fill VE tanks, close/unclaim valves (BTG pipelines only)     |
| `BTG_SpawnEntranceDefences` | Spawn autocannons flanking perimeter entrances               |
| `BTG_ReplaceTerrain`        | Replace AncientTile → MetalTile                              |
| `BTG_PaintTerrain`          | Paint terrain with BTG_OrbitalSteel color                    |
| `BTG_ExtendLandingPadPipes` | Extend VE pipes to landing pads (graceful no-op if no VE)    |
| `BTG_SetWallLampColor`      | Set WallLamp glow to white/blue                              |
| `BTG_SowPlantGrowers`       | Sow every empty grower: room defs' `PlantGrowerRulesExtension` rules first, then map defaults (also in the den and VGE2 pipelines) |
| `BTG_StockOutfitStands`     | Dress every empty outfit stand: room defs' `OutfitStandRuleExtension` rule first, then the map default (also in the den and VGE2 pipelines) |
| `BTG_SettlementPawnsLoot`   | Pawn spawning (loot disabled via `lootMarketValue: 0~0`)     |
| `BTG_SettlementPawnsNoLoot` | VGE2 pipeline only: the unmodified vanilla worker with `lootMarketValue: 0~0` (vanilla lord and points roll, no floor loot) |
| `BTG_SpawnSentryDrones`     | Spawn additional sentry drones (uses ModSettings)            |

**Swapping MapGeneratorDef:** Patch `Settlement.MapGeneratorDef` property getter (not `MapParent` - `Settlement` overrides it).

### Trader Rotation and Cargo Vault Stock

Both subsystems carry non-obvious ordering and lifecycle contracts (virtual rotation schedules,
stock/dialog desync, defeat-time stock handoff). The full write-up lives in
`Source/1.6/Patches/Settlement/CLAUDE.md`, which loads automatically when working in that
directory. Read it before touching `MapComponents/SettlementStockCache.cs` or
`RoomContents/CargoHoldVault/CargoVaultHelper.cs` too, since those collaborate from outside it.

### Testing

**Integration smoke test (pre-release):** `python3 Scripts/integration-smoke-test.py` (game closed) boots RimWorld once on a pinned list of BTG + all five integration mods (HAR, VEF, VREA, CWTL, UMW), then classifies every Player.log error by origin and fails on anything attributed to BTG or an integration seam. Run it before every release — conditional integration patches never execute on the normal dev modlist, so this is the only automated coverage they get (born from the v1.1.0 CWTL incident). Thin shim over the shared engine in `l10n/smoke/`.

XUnit tests in `Tests/1.6/` validate spatial algorithms (placement calculators, subroom packing). Tests use ASCII diagram visualization for room layouts. Run with `dotnet test Tests/1.6/BetterTradersGuild.Tests.csproj`. The release skill runs the suite and a Release build as its first gate.

**Excluded Test Files:** `Tests/Tools/RegenerateDiagrams.cs` (utility), `Tests/Helpers/DiagramGeneratorTests.cs` - excluded via `<Compile Remove="..." />`.

Run tests natively from WSL — never build from the Windows toolchain: it corrupts the WSL-side incremental state (shared `obj/` seen under different path roots). The test csproj copies the game's real 1.6 runtime DLLs beside the test DLL so tests may load Verse types (see the Assembly-CSharp-firstpass comment there — mono resolves field types eagerly where the Windows CLR is lazy); `OutputPath` is Release-gated so Debug `dotnet test` builds can't overwrite the shipped DLL in `1.6/Assemblies`. It resolves their folder in order: `RIMWORLD_MANAGED_1_6`, then a 1.6 install's `<Data>/Managed/`, then the frozen copy at `~/.local/share/RimWorld-1.6/Managed` (its README.txt records provenance). A 1.7 install has no 1.6 assemblies at all, so on 1.7 the frozen copy is the only source; without one the build still succeeds on the Krafs fallback but every test that loads a Verse type fails with `TypeLoadException`, and that fallback run overwrites any real DLLs an earlier build had copied into the test bin.

### Localization

English is the source of truth: `1.6/Languages/English/Keyed/BTG.xml` (`BTG_` prefix) plus a real DefInjected surface under `1.6/Languages/English/DefInjected/<DefType>/`. This mod's facts and coined-term glossaries live in the `translate` skill (`glossary/<Language>.md` beside it); the contributor-facing rules and the language roster live in `CONTRIBUTING.md`.

- **Player-facing text follows `l10n/languages/English.md`** (def labels and descriptions, `Keyed/`, `About.xml`, `.steamworkshop/`): read it before writing or changing any. Its mechanical rules (no dashes, semicolons, "Whether" openers or parenthetical asides) are checked by `Scripts/check-translations.py` as `[player text]` warnings, which `--strict` turns into release errors. Code comments, def comments and this file are unaffected.
- **Shared l10n toolkit (`l10n/` submodule):** the family-wide translation process, per-language mechanics references, cross-language lessons, Workshop conventions, and the checker/refresh script engines live in the `rimworld-l10n` repo, consumed here as the `l10n/` git submodule (canonical working checkout: `~/dev/rimworld-l10n`). `Scripts/check-translations.py` and `Scripts/refresh-translation-expectations.py` are thin per-repo config shims over its engines. If `l10n/` is empty, run `git submodule update --init`. Never edit `l10n/` in place here: mod-independent learnings go upstream in the canonical checkout; mod-specific learnings go in this repo's skill/glossary. Upstream ships as semver release tags (`vMAJOR.MINOR.PATCH`; a major means this repo's shim or flow needs an edit), and the pin here moves only at release (release skill step 3), at the start of a translation pass, or when a new major lands, never per upstream commit, so `git submodule status` names the pinned tag and a stable repo's log stays free of pin bumps.

- **Optional-mod content:** MayRequire is honored on def nodes and on list/field nodes inside a patch value, but IGNORED on `<Operation>` elements (the patch loader instantiates every operation unconditionally, the 2026-10-15 prestige-armour cross-ref bug) and on DefInjected entries, so content whose strings or patches depend on an optional mod or DLC ships from a LoadFolders-gated compat root (`1.6/Mods/<Name>/` with its own `Defs`/`Patches`/`Languages` inside; currently `UniqueMeleeWeapons` for the silver-inlay melee trait, `Royalty` for the crew quarters' prestige-armour swap, `Biotech` for the xenotype ScenPart, `VanillaGravshipExpanded` for the patch giving Exiled Traders VGE's starting-gravship chooser, and `VanillaGravshipExpanded2` for the guild shuttle and salvager dropship defs plus the locked-shuttle and dropship hack patches and the scenario patch, whose strings and textures need VGE2). Never gate on a DLC with `PatchOperationFindMod`: for an expansion it matches the ExpansionDef label, which language packs translate, so it silently misses after a main-menu language switch when the game started in a language that renames the DLC (fixed family-wide; `IfModActive` keys on the language-independent package id). `FindMod` stays acceptable for third-party mods, whose names are not translated (`VEF_FactionApparelColor.xml`). Compat roots must sit beside the well-known folders, never inside one — anything under `1.6/Defs/**` or `1.6/Languages/**` loads unconditionally at any depth. A compat root's language files must never reuse a main-tree file's language-relative path (the game dedups per mod by that path and silently skips one whole file); suffix compat-root filenames with the gate's name (`ScenParts_Biotech.xml`).

- **Workshop title coupling:** each language's `BTG_Settings_ModName` Keyed value is the localized Steam Workshop title and must equal the title line (line 1) of `.steamworkshop/Description/<Language>.txt` — always change the two together (English keeps `Better Traders Guild` in both).

- **Checker:** `python3 Scripts/check-translations.py --strict` validates key parity, placeholders, DefInjected legality and load-root placement, staleness (EN comments), and file hygiene. CI's release gate runs it non-strict.
- **Sidecar:** `Scripts/expected-injections.json` is the authority for legal DefInjected keys. Regenerate with `python3 Scripts/refresh-translation-expectations.py` — it boots RimWorld (game must be closed) with a pinned mod list via the L10nProbe dev mod (source lives at `l10n/probe/`; build/deploy it only from the canonical `~/dev/rimworld-l10n` checkout — a submodule copy refuses to deploy by design), then restores `ModsConfig.xml`.
- **Probe DLC set:** the probe boots with Biotech and Odyssey active (`CANONICAL_ACTIVE_MODS` in the refresh script); the checker's `REQUIRED_DLCS` rejects a sidecar generated without either, since gated defs would drop out of the dump and their shipped translations would turn illegal.
- **Policy:** translation generation passes run only on explicit request (they are token-expensive). Infra/tooling changes are always fine.
