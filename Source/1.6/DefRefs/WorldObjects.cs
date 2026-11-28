using RimWorld;

namespace BetterTradersGuild.DefRefs
{
    // Centralized WorldObjectDef references.
    [DefOf]
    public static class WorldObjects
    {
        public static WorldObjectDef BTG_SmugglersDenSite;

        // Vanilla (Odyssey): the world object every orbital settlement uses.
        public static WorldObjectDef SpaceSettlement;

        static WorldObjects() => DefOfHelper.EnsureInitializedInCtor(typeof(WorldObjects));
    }
}
