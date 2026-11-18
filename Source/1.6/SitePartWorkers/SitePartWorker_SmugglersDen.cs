using RimWorld;

namespace BetterTradersGuild.SitePartWorkers
{
    // SitePartWorker for smuggler's den quest sites.
    //
    // Minimal implementation - the vanilla SitePartWorker base class handles
    // most Site behavior; quest completion is driven by the QuestScriptDef's
    // AllEnemiesDefeated signal. The den sends no recurring raids of its own, by
    // design: Site.PostMapGenerate skips the inherited TimedDetectionRaids
    // countdown on gravship-landed maps (same body on 1.6.4871 and 1.7.5013), and
    // the den is only reachable by gravship (signal jammer). That skip is vanilla
    // trading one pressure for another rather than an oversight: gravship-landed
    // maps are tagged Map_PlayerHome, so the storyteller's threat cycle already
    // runs there, and a den timer on top (1.5x threat points every 18-24h, and
    // vanilla keeps it running after the defeat) would stack a second raid
    // schedule and undercut the safety the defeat letter promises. The garrison's
    // own escalation is the starving defender's resupply call
    // (ResupplyRaidUtility), which stops at defeat.
    public class SitePartWorker_SmugglersDen : SitePartWorker
    {
    }
}
