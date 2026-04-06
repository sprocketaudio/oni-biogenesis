namespace FrostCreeper;

internal static class FrostCreeperStatusItems
{
    internal const string SeedGrowthStatusId = "FROSTCREEPER_SEED_GROWTH";
    internal const string SegmentActivityStatusId = "FROSTCREEPER_SEGMENT_ACTIVITY";

    private static bool _initialized;

    internal static StatusItem SeedGrowth { get; private set; } = null!;
    internal static StatusItem SegmentActivity { get; private set; } = null!;

    internal static bool IsInitialized => _initialized;

    internal static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        var icon = Db.Get().BuildingStatusItems.BuildingDisabled.iconName;

        SeedGrowth = new StatusItem(
            SeedGrowthStatusId,
            "BUILDING",
            icon,
            StatusItem.IconType.Info,
            NotificationType.Neutral,
            false,
            OverlayModes.None.ID,
            false,
            0,
            ResolveSeedGrowthTooltip);

        SegmentActivity = new StatusItem(
            SegmentActivityStatusId,
            "BUILDING",
            icon,
            StatusItem.IconType.Info,
            NotificationType.Neutral,
            false,
            OverlayModes.None.ID,
            false,
            0,
            ResolveSegmentActivityTooltip);

        _initialized = true;
    }

    private static string ResolveSeedGrowthTooltip(string template, object data)
    {
        var percent = 0f;
        if (data is FrostCreeperSeed seed)
        {
            percent = seed.GetGrowthPercent();
        }

        return template.Replace("{Percent}", $"{percent:0}%");
    }

    private static string ResolveSegmentActivityTooltip(string template, object data)
    {
        if (data is not FrostCreeperSegment segment)
        {
            return template;
        }

        return template
            .Replace("{State}", segment.GetDisplayState())
            .Replace("{SpreadSeconds}", segment.GetSpreadTimerSeconds().ToString())
            .Replace("{Water}", segment.GetWaterStatusText())
            .Replace("{Temperature}", segment.GetTemperatureStatusText())
            .Replace("{Crowding}", segment.GetCrowdingStatusText())
            .Replace("{Anchor}", segment.GetAnchorStatusText())
            .Replace("{Backwall}", segment.GetBackwallStatusText());
    }
}
