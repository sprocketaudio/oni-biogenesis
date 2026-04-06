using UnityEngine;

namespace FrostCreeper;

internal static class FrostCreeperEnvironment
{
    internal readonly struct ScanResult
    {
        internal ScanResult(
            bool hasBackwall,
            bool hasAnchor,
            bool hasNaturalAnchor,
            bool hasPollutedWater,
            bool inIdealTemperature,
            bool inSurvivableTemperature,
            bool lethalTemperature,
            bool overcrowded,
            int nearbyCount)
        {
            HasBackwall = hasBackwall;
            HasAnchor = hasAnchor;
            HasNaturalAnchor = hasNaturalAnchor;
            HasPollutedWater = hasPollutedWater;
            InIdealTemperature = inIdealTemperature;
            InSurvivableTemperature = inSurvivableTemperature;
            LethalTemperature = lethalTemperature;
            Overcrowded = overcrowded;
            NearbyCount = nearbyCount;
        }

        internal bool HasBackwall { get; }
        internal bool HasAnchor { get; }
        internal bool HasNaturalAnchor { get; }
        internal bool HasPollutedWater { get; }
        internal bool InIdealTemperature { get; }
        internal bool InSurvivableTemperature { get; }
        internal bool LethalTemperature { get; }
        internal bool Overcrowded { get; }
        internal int NearbyCount { get; }
    }

    internal static ScanResult Scan(int cell)
    {
        var hasBackwall = HasBackwall(cell);
        var hasAnchor = HasAnchor(cell);
        var hasNaturalAnchor = HasNaturalAnchor(cell);
        var hasPollutedWater = HasNearbyPollutedWater(cell, FrostCreeperTuning.PollutedWaterRadius);
        var inIdealTemperature = IsInIdealTemperature(cell);
        var inSurvivableTemperature = IsInSurvivableTemperature(cell);
        var lethalTemperature = !inSurvivableTemperature;

        var nearbyCount = FrostCreeperRegistry.CountNearby(cell, FrostCreeperTuning.CrowdingRadius);
        var overcrowded = nearbyCount > FrostCreeperTuning.MaxNearbySegmentsForHealthySpread;

        return new ScanResult(
            hasBackwall,
            hasAnchor,
            hasNaturalAnchor,
            hasPollutedWater,
            inIdealTemperature,
            inSurvivableTemperature,
            lethalTemperature,
            overcrowded,
            nearbyCount);
    }

    internal static bool IsValidGrowthCell(int cell, bool ignoreExistingSegment = false)
    {
        if (!Grid.IsValidCell(cell))
        {
            return false;
        }

        if (Grid.IsSolidCell(cell))
        {
            return false;
        }

        if (!ignoreExistingSegment && FrostCreeperRegistry.HasSegmentAt(cell))
        {
            return false;
        }

        if (!HasBackwall(cell))
        {
            return false;
        }

        if (!HasAnchor(cell))
        {
            return false;
        }

        return true;
    }

    internal static bool IsValidExistingSegmentCell(int cell)
    {
        if (!Grid.IsValidCell(cell))
        {
            return false;
        }

        if (Grid.IsSolidCell(cell))
        {
            return false;
        }

        // Existing segments should not instantly die after seed conversion because
        // the seed occupied the backwall layer and is removed on maturation.
        // Keep persistence checks focused on anchoring and valid cell occupancy.
        return HasAnchor(cell);
    }

    private static bool HasBackwall(int cell)
    {
        return Grid.Objects[cell, (int)ObjectLayer.Backwall] != null;
    }

    private static bool HasAnchor(int cell)
    {
        if (!Grid.IsValidCell(cell))
        {
            return false;
        }

        return Grid.IsSolidCell(cell)
               || Grid.IsSolidCell(Grid.CellLeft(cell))
               || Grid.IsSolidCell(Grid.CellRight(cell))
               || Grid.IsSolidCell(Grid.CellAbove(cell))
               || Grid.IsSolidCell(Grid.CellBelow(cell));
    }

    private static bool HasNaturalAnchor(int cell)
    {
        return IsNaturalSolid(Grid.CellLeft(cell))
               || IsNaturalSolid(Grid.CellRight(cell))
               || IsNaturalSolid(Grid.CellAbove(cell))
               || IsNaturalSolid(Grid.CellBelow(cell));
    }

    private static bool IsNaturalSolid(int cell)
    {
        if (!Grid.IsValidCell(cell) || !Grid.IsSolidCell(cell))
        {
            return false;
        }

        var properties = Grid.Properties[cell];
        return (properties & (byte)Sim.Cell.Properties.ConstructedTile) == 0;
    }

    private static bool HasNearbyPollutedWater(int centerCell, int radius)
    {
        if (!Grid.IsValidCell(centerCell))
        {
            return false;
        }

        var center = Grid.CellToXY(centerCell);

        for (var dy = -radius; dy <= radius; dy++)
        {
            for (var dx = -radius; dx <= radius; dx++)
            {
                if (Vector2.SqrMagnitude(new Vector2(dx, dy)) > radius * radius)
                {
                    continue;
                }

                var cell = Grid.XYToCell(center.x + dx, center.y + dy);
                if (!Grid.IsValidCell(cell))
                {
                    continue;
                }

                var element = Grid.Element[cell];
                if (element == null || element.id != SimHashes.DirtyWater)
                {
                    continue;
                }

                if (Grid.Mass[cell] > 0.01f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsInIdealTemperature(int cell)
    {
        if (!Grid.IsValidCell(cell))
        {
            return false;
        }

        var temperature = Grid.Temperature[cell];
        return temperature >= FrostCreeperTuning.IdealLowKelvin
               && temperature <= FrostCreeperTuning.IdealHighKelvin;
    }

    private static bool IsInSurvivableTemperature(int cell)
    {
        if (!Grid.IsValidCell(cell))
        {
            return false;
        }

        var temperature = Grid.Temperature[cell];
        return temperature >= FrostCreeperTuning.SurvivalLowKelvin
               && temperature <= FrostCreeperTuning.SurvivalHighKelvin;
    }
}
