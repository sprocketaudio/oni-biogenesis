using STRINGS;

namespace FrostCreeper;

internal static class FrostCreeperStrings
{
    private static bool _registered;

    internal const string SeedDisplayName = "Frost Creeper Seed";
    internal const string SeedDescription = "A bio-engineered starter organism that grows into Frost Creeper.";
    internal static readonly string SeedEffect =
        $"Matures into a passive cooling colony that spreads across nearby walls when conditions are favorable.\n\n" +
        $"Best performance with nearby {UI.FormatAsLink("Polluted Water", "DIRTYWATER")} and moderate temperatures.";

    internal const string SegmentDisplayName = "Frost Creeper";
    internal const string SegmentDescription = "A living cooling vine segment.";

    internal static void Register()
    {
        if (_registered)
        {
            return;
        }

        AddBuildingStrings(FrostCreeperIds.SeedBuildingId, SeedDisplayName, SeedDescription, SeedEffect);
        AddMaterialTagStrings();
        AddStatusStrings();

        Strings.Add(
            $"STRINGS.CREATURES.SPECIES.{FrostCreeperIds.SegmentEntityId.ToUpperInvariant()}.NAME",
            UI.FormatAsLink(SegmentDisplayName, FrostCreeperIds.SegmentEntityId));
        Strings.Add(
            $"STRINGS.CREATURES.SPECIES.{FrostCreeperIds.SegmentEntityId.ToUpperInvariant()}.DESC",
            SegmentDescription);

        _registered = true;
    }

    private static void AddBuildingStrings(string buildingId, string name, string description, string effect)
    {
        Strings.Add($"STRINGS.BUILDINGS.PREFABS.{buildingId.ToUpperInvariant()}.NAME", UI.FormatAsLink(name, buildingId));
        Strings.Add($"STRINGS.BUILDINGS.PREFABS.{buildingId.ToUpperInvariant()}.DESC", description);
        Strings.Add($"STRINGS.BUILDINGS.PREFABS.{buildingId.ToUpperInvariant()}.EFFECT", effect);
    }

    private static void AddMaterialTagStrings()
    {
        // Some ONI builds/mod stacks do not resolve these element tags to localized
        // material names in the build-cost tooltip. Register explicit fallbacks.
        Strings.Add("STRINGS.MISC.TAGS.SLIMEMOLD", UI.FormatAsLink("Slime", SimHashes.SlimeMold.ToString()));
        Strings.Add("STRINGS.MISC.TAGS.ALGAE", UI.FormatAsLink("Algae", SimHashes.Algae.ToString()));
    }

    private static void AddStatusStrings()
    {
        Strings.Add($"STRINGS.BUILDING.STATUSITEMS.{FrostCreeperStatusItems.SeedGrowthStatusId}.NAME", "Maturation");
        Strings.Add(
            $"STRINGS.BUILDING.STATUSITEMS.{FrostCreeperStatusItems.SeedGrowthStatusId}.TOOLTIP",
            "Growth progress: {Percent}\nBecomes an active Frost Creeper segment at 100%.");

        Strings.Add($"STRINGS.BUILDING.STATUSITEMS.{FrostCreeperStatusItems.SegmentActivityStatusId}.NAME", "Frost Creeper Activity");
        Strings.Add(
            $"STRINGS.BUILDING.STATUSITEMS.{FrostCreeperStatusItems.SegmentActivityStatusId}.TOOLTIP",
            "State: {State}\nNext spread check: {SpreadSeconds}s\nNearby polluted water: {Water}\nTemperature band: {Temperature}\nCrowding: {Crowding}\nAnchor: {Anchor}\nBackwall: {Backwall}");
    }
}
