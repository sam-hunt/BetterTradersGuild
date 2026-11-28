using Verse;

namespace BetterTradersGuild
{
    // "Settlement generation" settings section. useCustomLayouts is the master
    // toggle for BTG's custom SETTLEMENT generation only: the smuggler's den quest
    // site hard-wires its own map generator on its WorldObjectDef and never
    // consults it. Controls elsewhere that gate on useCustomLayouts do so because
    // they genuinely have no effect without BTG-generated settlement maps, not
    // because this section owns them.
    //
    // The life-support wattage lives here because it is an orbital-platform
    // infrastructure knob, but note its scope: it is pushed onto the vanilla
    // LifeSupportUnit def at startup and on settings close, so it affects every
    // orbital platform on the planet (ancient platforms included), not only
    // Traders Guild maps.
    public partial class BetterTradersGuildSettings
    {
        // Enable custom settlement layouts for TradersGuild bases.
        // When enabled: uses BTG_OrbitalSettlement layout with custom room types.
        // When disabled: uses vanilla/other mod generation. Default: true.
        // Settlement-only: the smuggler's den always generates with its own layout.
        public bool useCustomLayouts = true;

        // Raise orbital settlement maps from vanilla's 200 to 250 so a large gravship
        // has room to land beside the platform. Default: true. Unlike useCustomLayouts
        // this is independent of who generates the map: it is pushed onto the vanilla
        // SpaceSettlement def (BetterTradersGuildMod.ApplySettlementMapSizeSetting), so
        // it covers vanilla and other mods' orbital settlements too. The smuggler's den
        // is always 250, set on its own def.
        public bool largerSettlementMaps = true;

        // LifeSupportUnit power output in watts.
        // Range: 0-5000W. Default: 3200W (vanilla; the value v1.0.x actually shipped, and a
        // safe fallback for existing saves). Suggested: 800W for a tighter grid —
        // BTG connects buildings into a map-wide grid where vanilla output is generous.
        // Applied live on save via WriteSettings (no restart needed). Edits the shared
        // vanilla def, so it applies to all orbital platforms game-wide.
        public int lifeSupportUnitPowerOutput = 3200;

        private void ExposeSettlementGenerationSettings()
        {
            Scribe_Values.Look(ref useCustomLayouts, "useCustomLayouts", true);
            Scribe_Values.Look(ref largerSettlementMaps, "largerSettlementMaps", true);
            Scribe_Values.Look(ref lifeSupportUnitPowerOutput, "lifeSupportUnitPowerOutput", 3200);
        }

        private void ResetSettlementGenerationSettings()
        {
            useCustomLayouts = true;
            largerSettlementMaps = true;
            lifeSupportUnitPowerOutput = 3200;
        }

        private void DrawSettlementGenerationSection(Listing_Standard listing)
        {
            SectionHeader(listing, "BTG_Settings_MapGeneration".Translate());

            // Master toggle — always editable.
            string layoutsLabel = Annotate(
                "BTG_Settings_UseCustomLayouts".Translate(),
                isDefault: useCustomLayouts);
            listing.CheckboxLabeled(layoutsLabel, ref useCustomLayouts,
                "BTG_Settings_UseCustomLayoutsDesc".Translate());

            // Under VGE2 the toggle still means "BTG content on the settlement map",
            // but the map itself is VGE2's station (MapParentMapGeneratorDef).
            VGE2Note(listing, "BTG_Settings_UseCustomLayoutsVGE2Note");

            listing.Gap(12f);

            // Larger settlement maps. Greyed out when the map is already that large
            // before BTG touches it (VGE2 patches the same def to 250), where the
            // toggle would do nothing either way.
            // While greyed out the checkbox is drawn unchecked, which is neither the
            // vanilla size nor BTG's default, so it carries no annotation then.
            bool mapSizeEnabled = !BetterTradersGuildMod.SettlementMapAlreadyLarge;
            string mapSizeLabel = Annotate(
                "BTG_Settings_LargerSettlementMaps".Translate(),
                vanilla: mapSizeEnabled && !largerSettlementMaps,
                isDefault: mapSizeEnabled && largerSettlementMaps);
            CheckboxLabeledGated(listing, mapSizeLabel, ref largerSettlementMaps,
                "BTG_Settings_LargerSettlementMapsDesc".Translate(), mapSizeEnabled);
            if (!mapSizeEnabled)
                VGE2Note(listing, "BTG_Settings_LargerSettlementMapsVGE2Note");

            listing.Gap(12f);

            // LifeSupportUnit power output
            string powerLabel = Annotate(
                "BTG_Settings_LifeSupportPower".Translate(lifeSupportUnitPowerOutput),
                vanilla: lifeSupportUnitPowerOutput == 3200,
                recommended: lifeSupportUnitPowerOutput == 800,
                isDefault: lifeSupportUnitPowerOutput == 3200);
            LabelWithTooltip(listing, powerLabel, "BTG_Settings_LifeSupportDesc".Translate());

            float powerSliderValue = listing.Slider(lifeSupportUnitPowerOutput, 0f, 5000f);
            lifeSupportUnitPowerOutput = (int)(System.Math.Round(powerSliderValue / 100f) * 100f);

            listing.Gap(24f);
        }
    }
}
