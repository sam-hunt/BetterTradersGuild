using HarmonyLib;
using RimWorld;
using System.Reflection;
using Verse;

namespace BetterTradersGuild
{
    // Main mod class - holds the settings accessor, the shared Harmony instance, and the
    // settings-driven def-field writes. Startup work moved out of a static ctor: PatchAll
    // runs from the Mod subclass constructor (ModSettings.cs), and everything def-derived
    // runs once per play-data load via BTGStartup.Run (see the rationale in
    // Patches/StaticConstructorOnStartupUtility/StaticConstructorOnStartupUtilityCallAll.cs).
    public static class BetterTradersGuildMod
    {
        // Mod settings instance - accessed statically throughout the mod
        public static BetterTradersGuildSettings Settings
        {
            get
            {
                return LoadedModManager.GetMod<BetterTradersGuildMod_ModClass>().settings;
            }
        }

        // Shared instance: startup PatchAll (from the Mod subclass ctor), plus runtime
        // Patch/Unpatch by the manually lifecycled survivor-label patch
        // (PawnNameColorUtilityPawnNameColorOf).
        public static readonly Harmony Harmony = new Harmony("shunter.bettertradersguild");

        // Pushes the configured selection weights onto BTG's QuestScriptDefs.
        // NaturalRandomQuestChooser reads rootSelectionWeight off the def on every roll,
        // so there is nothing to invalidate — the next storyteller quest roll sees the
        // new values. A weight of 0 also flips QuestScriptDef.IsRootRandomSelected false,
        // dropping the quest out of the random pool entirely rather than just making it
        // rare. Re-applied from WriteSettings so changes land on settings close, and from
        // BTGStartup.Run so a play-data reload's fresh defs don't revert to XML values.
        public static void ApplyQuestWeightSettings()
        {
            var denDef = DefRefs.QuestScripts.BTG_SmugglersDen;
            if (denDef != null)
                denDef.rootSelectionWeight = Settings.smugglersDenQuestWeight;

            var tradeDef = DefRefs.QuestScripts.BTG_TradeRequest;
            if (tradeDef != null)
                tradeDef.rootSelectionWeight = Settings.tradeRequestQuestWeight;
        }

        // Side length the larger-settlement-maps setting raises orbital settlement maps
        // to. Matches BTG_SmugglersDenSite (see the sizing note in its def file), what
        // Vanilla Gravship Expanded - Chapter 2 sets on this same def, and vanilla's
        // asteroid maps.
        public const int LargeSettlementMapSize = 250;

        // The SpaceSettlement def instance last sized, and the overrideMapSize it had
        // after XML patching. Kept so the setting can be switched off again without a
        // restart, and re-captured whenever the def instance changes (a play-data
        // reload replaces every def).
        private static WorldObjectDef sizedSettlementDef;
        private static IntVec3? shippedSettlementMapSize;

        // True when the settlement map is at least LargeSettlementMapSize before BTG
        // touches it (Vanilla Gravship Expanded - Chapter 2 patches it to 250), so the
        // setting has nothing to do. Read by the settings page.
        public static bool SettlementMapAlreadyLarge =>
            shippedSettlementMapSize.HasValue
            && shippedSettlementMapSize.Value.x >= LargeSettlementMapSize
            && shippedSettlementMapSize.Value.z >= LargeSettlementMapSize;

        // Raises vanilla SpaceSettlement's overrideMapSize (200) to LargeSettlementMapSize
        // while the setting is on, and puts the patched-XML value back while it is off.
        // The platform is a fixed 70-80 cells square whatever the map size, so the extra
        // cells are all landing room around it. Only ever raises, per axis, so another
        // mod's larger map is never shrunk. A def write rather than an XML patch so it
        // applies live and cannot collide with VGE2's PatchOperationReplace on the same
        // node. The field is read at one place, GravshipUtility.ArriveNewMap (same on
        // 1.6.4871 and 1.7.5021): caravan and pod attacks on a settlement pass the
        // world's map size instead, so this only changes gravship arrivals, and only
        // for maps not generated yet. The def is shared by every orbital settlement,
        // not only Traders Guild ones (in vanilla nobody else has any).
        public static void ApplySettlementMapSizeSetting()
        {
            WorldObjectDef def = DefRefs.WorldObjects.SpaceSettlement;
            if (def == null) return;

            if (!ReferenceEquals(def, sizedSettlementDef))
            {
                sizedSettlementDef = def;
                shippedSettlementMapSize = def.overrideMapSize;
            }

            // No override at all means another mod removed it and the map follows the
            // world's map size: leave that alone.
            if (!Settings.largerSettlementMaps || !shippedSettlementMapSize.HasValue)
            {
                def.overrideMapSize = shippedSettlementMapSize;
                return;
            }

            IntVec3 shipped = shippedSettlementMapSize.Value;
            def.overrideMapSize = new IntVec3(
                System.Math.Max(shipped.x, LargeSettlementMapSize),
                shipped.y,
                System.Math.Max(shipped.z, LargeSettlementMapSize));
        }

        // Applies the configured power output to LifeSupportUnit ThingDef
        // Vanilla LifeSupportUnits output 3200W, but are isolated in small rooms.
        // BTG connects settlement buildings in a map-wide power grid, so this
        // setting allows players to balance or restore vanilla behavior.
        // Negative basePowerConsumption = power production in RimWorld.
        // Uses reflection since the NuGet reference package doesn't expose the field.
        public static void ApplyLifeSupportUnitPowerSetting()
        {
            var lifeSupportDef = DefDatabase<ThingDef>.GetNamedSilentFail("LifeSupportUnit");
            if (lifeSupportDef == null) return;

            var powerComp = lifeSupportDef.GetCompProperties<CompProperties_Power>();
            if (powerComp == null) return;

            // Reflect basePowerConsumption — it is a *private* field on CompProperties_Power
            // (only the read-only PowerConsumption property is public), so NonPublic is
            // required. Without it GetField returns null and the setting silently no-ops.
            var field = typeof(CompProperties_Power).GetField("basePowerConsumption",
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (field == null)
            {
                Log.Error("[Better Traders Guild] CompProperties_Power.basePowerConsumption field not found via reflection; "
                    + "the LifeSupportUnit power output setting will not apply. RimWorld API may have changed.");
                return;
            }

            // Negative value = power production
            field.SetValue(powerComp, (float)(-Settings.lifeSupportUnitPowerOutput));

            // Force already-spawned units to recompute their CURRENT output. CompPowerPlant
            // only recomputes in CompTick, but LifeSupportUnit is a Rare ticker so CompTick
            // never fires — the output is set once in PostSpawnSetup and otherwise frozen.
            // Without this, a live setting change would only move the max-power stat (read
            // from the def) while the actual output stayed at the spawn-time value.
            RefreshSpawnedLifeSupportUnits(lifeSupportDef);
        }

        // Recomputes the live power output of every spawned LifeSupportUnit across all
        // loaded maps. No-op outside of an active game (e.g. at startup or from the main
        // menu), where there are no maps to refresh.
        private static void RefreshSpawnedLifeSupportUnits(ThingDef lifeSupportDef)
        {
            if (Current.ProgramState != ProgramState.Playing) return;

            var maps = Find.Maps;
            if (maps == null) return;

            for (int i = 0; i < maps.Count; i++)
            {
                var things = maps[i].listerThings.ThingsOfDef(lifeSupportDef);
                for (int j = 0; j < things.Count; j++)
                    things[j].TryGetComp<CompPowerPlant>()?.UpdateDesiredPowerOutput();
            }
        }
    }
}
