using BetterTradersGuild.Integrations;
using UnityEngine;
using Verse;

namespace BetterTradersGuild
{
    // "Garrison and combat" settings section — how BTG garrisons fight, give up, and
    // sustain themselves. Everything here governs BTG-generated maps: custom-layout
    // settlements AND the smuggler's den quest site (whose generator ignores
    // useCustomLayouts entirely), so these controls are NOT greyed out under the
    // custom-layouts master toggle. The one exception is the initial-garrison
    // subgroup at the bottom (scaleDefendersToThreatLevel, threatPointsMultiplier):
    // those only feed the settlement points roll — the den's garrison is sized by
    // its quest — so they alone gate on useCustomLayouts.
    //
    // The other exception is the spacer-tier toggle at the top: it is a def-layer,
    // restart-required switch (it gates the PawnKinds/Faction_Settlement XML patches
    // via PatchOperationSettingGatedSequence), so it reaches every TradersGuild
    // pawn spawn — BTG's own maps, peaceful visits, and VGE2's station alike. The
    // den is untouched either way: its Salvager kinds are never patched.
    //
    // The defender resupply knobs render as an indented subgroup under the
    // entrenched-AI toggle, which is their true prerequisite: the resupply job is a
    // node of the BTG_DefendStructure duty, so it runs wherever the entrenched lord
    // runs — custom-layout settlements and the smuggler's den alike — and never
    // runs under the vanilla lord. The subgroup deliberately does NOT gate on
    // useCustomLayouts: that toggle has no effect on the den, whose garrison these
    // knobs still fully govern.
    public partial class BetterTradersGuildSettings
    {
        // Spacer-tier TG defenders ("Spacer-tech defenders" in the settings UI).
        // When true (default), the PawnKinds/Faction_Settlement patch files apply:
        // spacer-tier weapons/armor/implants/gear quality on the five combat kinds
        // and an elite-leaning Settlement pawnGroupMaker. When false, those files
        // no-op and TG defenders roll with vanilla loadouts and weights; the
        // Citizen/Child vacuum-protection fixes stay on regardless. Read by
        // PatchOperationSettingGatedSequence during XML patching, so it takes
        // effect on the next game start only. A balance preference, not a compat
        // switch: deliberately not tied to VGE2 detection, and never annotated
        // as recommended in either state.
        public bool useSpacerTierDefenders = true;

        // Defender AI style ("Entrenched defender AI" in the settings UI). When
        // true (default), defenders use BTG's bounded lord
        // (LordJob_BTGDefendStructure): they hold the structure, never assault or
        // chase intruders into vacuum, and forage/rest/tend/resupply in-bounds.
        // When false, they revert to vanilla LordJob_DefendBase (defends the base,
        // then assaults). Decided at map generation; changing it only affects maps
        // entered afterwards. Governs settlement garrisons (which additionally need
        // useCustomLayouts for the BTG pawn GenStep to run at all) and the
        // smuggler's den garrison (always).
        public bool useEntrenchedDefenders = true;

        // Survival-meal packs delivered per surviving humanlike defender, each time the
        // garrison calls in a comms-console resupply drop (the last-resort hunger
        // escalation for starving entrenched defenders). Doubles as the feature's
        // master switch: 0 = defenders never call in a resupply drop.
        // Range: 0-10. Default: 2 (drop size = 2 × living humanlike defenders). The
        // drop shrinks as the player neutralizes defenders, so no per-map cap is
        // needed; drops are also debounced by a fixed per-map cooldown
        // (ResupplyDropTracker).
        public int resupplyMealsPerDefender = 2;

        // When on, a successful resupply call also summons a drop-pod reinforcement raid of
        // the map faction's own troops (ResupplyRaidUtility). Default: true. Only fires while
        // the map faction is hostile and its garrison undefeated, so it never triggers on a
        // peaceful visit or after the defeat letter.
        public bool resupplyTriggersRaid = true;

        // Scale initial defender generation to the world's current threat points
        // (colony wealth + difficulty) instead of vanilla's flat 1150-1600 roll.
        // The flat roll is intentional vanilla design for all settlements, so this
        // ships default OFF to avoid surprising existing players; the world value
        // is a floor-raise only (never below the vanilla roll). Settlements only:
        // the den's points always come from its quest, so this never applies there.
        // Requires useCustomLayouts and BTG's own generator: under VGE2 the settlement
        // garrison is vanilla's roll, so the UI greys this subgroup out there too.
        public bool scaleDefendersToThreatLevel = false;

        // Threat points multiplier for initial defender generation. Applied to the
        // base points (flat vanilla roll, or threat-scaled when
        // scaleDefendersToThreatLevel is on). Range: 0.5-3.0. Default: 1.0 (no
        // modification). Settlements only, same as scaleDefendersToThreatLevel,
        // including the VGE2 grey-out.
        public float threatPointsMultiplier = 1.0f;

        // Additional sentry drone presence as a factor of threat points.
        // Range: 0.0-2.0 (0-200% of threat points). 0 = vanilla. Default: 0.25.
        // Applies to settlements and the smuggler's den (see the deliberate
        // no-useCustomLayouts-check note on GenStep_SpawnSentryDrones).
        public float sentryDronePresence = 0.25f;

        // Fraction of a BTG map's original active security (garrison humans of
        // either defender AI style + roaming sentry drones) that must be
        // incapacitated before the map counts as defeated. Read live by
        // SecurityDefeatUtility, so changing it takes effect on maps already in
        // progress. Only governs BTG-generated maps; vanilla-generated TG
        // settlements (useCustomLayouts off) keep vanilla's defeat check.
        // Range: 0.5-1.0. Default/Suggested: 0.8. 1.0 = every last defender.
        // No vanilla value exists: space maps never get vanilla's rout toil, so this
        // threshold is BTG's replacement for it.
        public float securityDefeatFraction = 0.8f;

        private void ExposeDefenderSettings()
        {
            Scribe_Values.Look(ref useSpacerTierDefenders, "useSpacerTierDefenders", true);
            Scribe_Values.Look(ref useEntrenchedDefenders, "useEntrenchedDefenders", true);
            Scribe_Values.Look(ref resupplyMealsPerDefender, "resupplyMealsPerDefender", 2);
            Scribe_Values.Look(ref resupplyTriggersRaid, "resupplyTriggersRaid", true);
            Scribe_Values.Look(ref scaleDefendersToThreatLevel, "scaleDefendersToThreatLevel", false);
            Scribe_Values.Look(ref threatPointsMultiplier, "threatPointsMultiplier", 1.0f);
            Scribe_Values.Look(ref sentryDronePresence, "sentryDronePresence", 0.25f);
            Scribe_Values.Look(ref securityDefeatFraction, "securityDefeatFraction", 0.8f);

            // Legacy migration: enableResupply was rolled into resupplyMealsPerDefender
            // (0 = disabled). Carry an old "off" over so those players keep resupply
            // disabled; the stale node is simply never written back.
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                bool legacyEnableResupply = true;
                Scribe_Values.Look(ref legacyEnableResupply, "enableResupply", true);
                if (!legacyEnableResupply)
                    resupplyMealsPerDefender = 0;
            }
        }

        private void ResetDefenderSettings()
        {
            useSpacerTierDefenders = true;
            useEntrenchedDefenders = true;
            resupplyMealsPerDefender = 2;
            resupplyTriggersRaid = true;
            scaleDefendersToThreatLevel = false;
            threatPointsMultiplier = 1.0f;
            sentryDronePresence = 0.25f;
            securityDefeatFraction = 0.8f;
        }

        private void DrawDefendersSection(Listing_Standard listing)
        {
            SectionHeader(listing, "BTG_Settings_Defenders".Translate());

            // Spacer-tier gear + elite-leaning garrison weights, or vanilla. Def-layer
            // and restart-required (see the header). Tagged vanilla/default only —
            // no recommendation either way.
            string spacerTierLabel = Annotate(
                "BTG_Settings_SpacerTierDefenders".Translate(),
                vanilla: !useSpacerTierDefenders,
                isDefault: useSpacerTierDefenders);
            listing.CheckboxLabeled(spacerTierLabel, ref useSpacerTierDefenders,
                "BTG_Settings_SpacerTierDefendersDesc".Translate());

            listing.Gap(12f);

            // Under VGE2 the settlement garrison is vanilla's (BTG_SettlementPawnsNoLoot,
            // LordJob_DefendBase, vanilla defeat rule; see SettlementMapGenerator_VGE2.xml),
            // so everything below the spacer-tier toggle reaches only the smuggler's
            // den until the S5 tracker item lands BTG's garrison on the station.
            VGE2Note(listing, "BTG_Settings_DefendersVGE2Note");

            // Defender AI style: BTG's bounded entrenched lord vs vanilla
            // DefendBase. The headline choice for the section. Not gated on
            // useCustomLayouts: it also decides the smuggler's den garrison's lord.
            string defenderAiLabel = Annotate(
                "BTG_Settings_EntrenchedDefenders".Translate(),
                vanilla: !useEntrenchedDefenders,
                recommended: useEntrenchedDefenders,
                isDefault: useEntrenchedDefenders);
            listing.CheckboxLabeled(defenderAiLabel, ref useEntrenchedDefenders,
                "BTG_Settings_EntrenchedDefendersDesc".Translate());

            // Resupply subgroup, indented beneath its prerequisite.
            listing.Gap(8f);
            DrawResupplySubgroup(listing);

            listing.Gap(16f);

            // Garrison defeat threshold. Governs settlements and the den alike.
            // Round, never truncate: a stored 0.55f reads back as 54.99999 in float.
            int defeatPercentageDisplay = Mathf.RoundToInt(securityDefeatFraction * 100f);
            string defeatLabel = Annotate(
                "BTG_Settings_SecurityDefeatThreshold".Translate(defeatPercentageDisplay),
                vanilla: defeatPercentageDisplay == 100,
                recommended: defeatPercentageDisplay == 80,
                isDefault: defeatPercentageDisplay == 80);
            LabelWithTooltip(listing, defeatLabel, "BTG_Settings_SecurityDefeatThresholdDesc".Translate());

            float defeatSliderValue = listing.Slider(securityDefeatFraction * 100f, 50f, 100f);
            securityDefeatFraction = Mathf.RoundToInt(defeatSliderValue / 5f) * 5 / 100f;

            listing.Gap(12f);

            // Additional sentry drone presence. Settlements and den alike.
            int dronePercentageDisplay = Mathf.RoundToInt(sentryDronePresence * 100f);
            string droneLabel = Annotate(
                "BTG_Settings_SentryDronePresence".Translate(dronePercentageDisplay),
                vanilla: dronePercentageDisplay == 0,
                recommended: dronePercentageDisplay == 25,
                isDefault: dronePercentageDisplay == 25);
            LabelWithTooltip(listing, droneLabel, "BTG_Settings_SentryDroneDesc".Translate());

            float droneSliderValue = listing.Slider(sentryDronePresence * 100f, 0f, 200f);
            sentryDronePresence = Mathf.RoundToInt(droneSliderValue / 5f) * 5 / 100f;

            listing.Gap(12f);

            // Initial settlement garrison subgroup: the only knobs here that are
            // truly settlement-only (the den's garrison is sized by its quest), so
            // they alone grey out with the custom-layouts master toggle, and also
            // under VGE2, where the settlement garrison is vanilla's points roll
            // (GenStep_BTGSettlementPawns never runs) and nothing reads them at all.
            listing.Label("BTG_Settings_InitialGarrison".Translate());
            listing.Gap(4f);

            bool initialGarrisonEnabled = useCustomLayouts && !VGE2Integration.Available;
            GUI.enabled = initialGarrisonEnabled;
            listing.Indent(16f);
            listing.ColumnWidth -= 16f;

            // While gated off the effective state is "no scaling" (= vanilla, and
            // also the shipped default), so the annotations follow the shown state
            // rather than the stored one.
            bool scalingShownOff = !(initialGarrisonEnabled && scaleDefendersToThreatLevel);
            string scaleLabel = Annotate(
                "BTG_Settings_ScaleDefenders".Translate(),
                vanilla: scalingShownOff,
                isDefault: scalingShownOff);
            CheckboxLabeledGated(listing, scaleLabel, ref scaleDefendersToThreatLevel,
                "BTG_Settings_ScaleDefendersDesc".Translate(), initialGarrisonEnabled);

            listing.Gap(8f);

            string multiplierLabel = Annotate(
                "BTG_Settings_ThreatMultiplier".Translate(threatPointsMultiplier.ToString("F1")),
                vanilla: threatPointsMultiplier == 1.0f,
                isDefault: threatPointsMultiplier == 1.0f);
            LabelWithTooltip(listing, multiplierLabel, "BTG_Settings_ThreatMultiplierDesc".Translate());

            // Discard the slider result while gated off: greyed sliders still take
            // drags (the fade is visual only), and the stored value must survive.
            float multiplierSliderValue = listing.Slider(threatPointsMultiplier, 0.5f, 3.0f);
            if (initialGarrisonEnabled)
                threatPointsMultiplier = (int)System.Math.Round(multiplierSliderValue * 10f) / 10f;

            listing.ColumnWidth += 16f;
            listing.Outdent(16f);
            GUI.enabled = true;

            listing.Gap(24f);
        }

        // Indented subgroup rendered by DrawDefendersSection directly beneath the
        // entrenched-AI checkbox. Restores GUI.enabled to true before returning.
        private void DrawResupplySubgroup(Listing_Standard listing)
        {
            listing.Indent(16f);
            listing.ColumnWidth -= 16f;

            // The whole subgroup is dead weight without the entrenched lord.
            GUI.enabled = useEntrenchedDefenders;
            listing.Label("BTG_Settings_Resupply".Translate());
            listing.Gap(4f);

            // Second indent step: the controls sit one level deeper than the
            // subheading itself, making the grouping legible at a glance.
            listing.Indent(16f);
            listing.ColumnWidth -= 16f;

            // Meals per defender. Doubles as the master switch: 0 = resupply off.
            string mealsLabel = Annotate(
                "BTG_Settings_ResupplyMealsPerDefender".Translate(resupplyMealsPerDefender),
                isDefault: resupplyMealsPerDefender == 2);
            LabelWithTooltip(listing, mealsLabel, "BTG_Settings_ResupplyMealsPerDefenderDesc".Translate());
            float resupplyMealsSliderValue = listing.Slider(resupplyMealsPerDefender, 0f, 10f);
            if (useEntrenchedDefenders)
                resupplyMealsPerDefender = (int)System.Math.Round(resupplyMealsSliderValue);

            listing.Gap(4f);

            // Reinforcement raid on a successful resupply call. Meaningless while
            // resupply itself is off, so it additionally gates on the meals switch.
            // While gated off it renders unchecked, so the default tag follows the
            // shown state, same as the scale-defenders checkbox.
            bool raidGateOpen = useEntrenchedDefenders && resupplyMealsPerDefender > 0;
            string raidLabel = Annotate(
                "BTG_Settings_ResupplyTriggersRaid".Translate(),
                isDefault: raidGateOpen && resupplyTriggersRaid);
            CheckboxLabeledGated(listing, raidLabel, ref resupplyTriggersRaid,
                "BTG_Settings_ResupplyTriggersRaidDesc".Translate(), raidGateOpen);

            listing.ColumnWidth += 32f;
            listing.Outdent(32f);
            GUI.enabled = true;
        }
    }
}
