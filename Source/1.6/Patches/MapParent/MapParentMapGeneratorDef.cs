using BetterTradersGuild.DefRefs;
using BetterTradersGuild.Integrations;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace BetterTradersGuild.Patches.MapParentPatches
{
    // Harmony postfix patch for MapParent.MapGeneratorDef property getter to use
    // custom MapGeneratorDef for TradersGuild settlements.
    //
    // PURPOSE:
    // Intercepts MapGeneratorDef selection at the highest level, allowing BTG to
    // use a completely custom generation pipeline for TradersGuild settlements.
    // This enables declarative GenStep configuration via XML without needing
    // runtime reflection hacks.
    //
    // ARCHITECTURE:
    // This is the idiomatic way to customize map generation for specific factions:
    // - MapParent.MapGeneratorDef property is called when a map is being generated
    // - We postfix to swap the result for TradersGuild settlements
    // - The custom MapGeneratorDef (BTG_SettlementMapGenerator) includes:
    //   - BTG_SettlementPlatform: GenStep_OrbitalPlatform with BTG_SettlementPlatform layout
    //   - BTG_SettlementPawnsLoot: GenStep_BTGSettlementPawns (loot disabled, bounded defender lord)
    //   - BTG_SettlementPostProcess: Custom GenStep for terrain/pipes/lighting
    // - With Vanilla Gravship Expanded 2's station live, BTG_SettlementMapGenerator_VGE2
    //   instead: vanilla's (VGE2-replaced) platform step plus BTG's layered steps
    //   (see 1.6/Defs/MapGeneratorDefs/SettlementMapGenerator_VGE2.xml)
    //
    // WHY THIS APPROACH:
    // - No reflection needed to swap layoutDef or lootMarketValue
    // - Entire pipeline is declarative in XML
    // - Clean separation between vanilla and BTG generation
    // - Better mod compatibility (other mods can see/patch our GenSteps)
    // - Explicit GenStep ordering via XML
    //
    // LEARNING NOTE (Property Patching):
    // To patch a property getter in Harmony, use the property name (not "get_PropertyName").
    // Harmony automatically resolves the getter method from the property name.
    //
    // IMPORTANT: Settlement OVERRIDES MapParent.MapGeneratorDef, so we must patch
    // Settlement directly, not MapParent. Otherwise our patch never gets called.
    [HarmonyPatch(typeof(Settlement))]
    [HarmonyPatch(nameof(Settlement.MapGeneratorDef), MethodType.Getter)]
    public static class MapParentMapGeneratorDef
    {
        // Postfix that overrides MapGeneratorDef for TradersGuild settlements.
        //
        // EXECUTION FLOW:
        // 1. Check if custom layouts feature enabled in mod settings
        // 2. Check if this is a TradersGuild settlement
        // 3. Check the settlement is a platform one (its def names a map generator)
        // 4. Pick the pipeline: when Vanilla Gravship Expanded 2's Traders Guild station
        //    patch is live, BTG_SettlementMapGenerator_VGE2 (VGE2's station with BTG's
        //    additions layered on); otherwise BTG_SettlementMapGenerator (BTG's own layout)
        //
        // useCustomLayouts therefore means "BTG content on the settlement map" in both
        // worlds: ON under VGE2 = VGE2 station + BTG layers; OFF = whatever vanilla (or
        // VGE2's replace of vanilla) generates, untouched.
        //
        // WHY Priority.Last:
        // Other mods postfix this same getter to swap in their own generator, and at least one
        // (World Domination 1.x, TSA.WorldDomination) does so for every non-player settlement
        // without excluding orbital ones - it would replace our generator with a ground-town
        // layout on a Traders Guild platform. Harmony runs postfixes in descending priority, so
        // the lowest priority runs last and its write to __result is the one that survives.
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void Postfix(Settlement __instance, ref MapGeneratorDef __result)
        {
            // Check if custom layouts feature enabled
            if (!BetterTradersGuildMod.Settings.useCustomLayouts)
                return;

            // Check if this is a TradersGuild settlement
            if (!TradersGuildHelper.IsTradersGuildSettlement(__instance))
                return;

            // BTG's pipelines replace the orbital PLATFORM generator, never a ground
            // base. Vanilla tells the two apart by world object def, not by tile:
            // SpaceSettlement names its own mapGenerator, the ground Settlement def has
            // none and falls through to Base_Faction (Settlement.MapGeneratorDef). So a
            // guild settlement some mod created with the ground def keeps its ground
            // base. Deliberately not a layer check: Layered Atmosphere and Orbit gives
            // the guild SpaceSettlements on atmosphere layers that are not isSpace,
            // where vanilla builds a platform too and BTG's should still replace it.
            if (__instance.def.mapGenerator == null)
                return;

            MapGeneratorDef generator = VGE2Integration.Available
                ? MapGenerators.BTG_SettlementMapGenerator_VGE2
                : MapGenerators.BTG_SettlementMapGenerator;

            // Check custom MapGeneratorDef is available
            if (generator == null)
                return;

            // Override result with custom MapGeneratorDef
            __result = generator;
        }
    }
}
