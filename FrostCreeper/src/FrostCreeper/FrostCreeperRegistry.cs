using System.Collections.Generic;
using UnityEngine;

namespace FrostCreeper;

internal static class FrostCreeperRegistry
{
    private static readonly Dictionary<int, FrostCreeperSegment> SegmentsByCell = new Dictionary<int, FrostCreeperSegment>();

    internal static void Reset()
    {
        SegmentsByCell.Clear();
    }

    internal static bool TryRegister(int cell, FrostCreeperSegment segment)
    {
        if (SegmentsByCell.ContainsKey(cell))
        {
            return false;
        }

        SegmentsByCell[cell] = segment;
        return true;
    }

    internal static void Unregister(int cell, FrostCreeperSegment segment)
    {
        if (SegmentsByCell.TryGetValue(cell, out var registered) && ReferenceEquals(registered, segment))
        {
            SegmentsByCell.Remove(cell);
        }
    }

    internal static bool HasSegmentAt(int cell)
    {
        return SegmentsByCell.ContainsKey(cell);
    }

    internal static int CountNearby(int centerCell, int radius)
    {
        if (!Grid.IsValidCell(centerCell))
        {
            return 0;
        }

        var center = Grid.CellToXY(centerCell);
        var count = 0;

        for (var dy = -radius; dy <= radius; dy++)
        {
            for (var dx = -radius; dx <= radius; dx++)
            {
                var cell = Grid.XYToCell(center.x + dx, center.y + dy);
                if (!Grid.IsValidCell(cell))
                {
                    continue;
                }

                if (Vector2.SqrMagnitude(new Vector2(dx, dy)) > radius * radius)
                {
                    continue;
                }

                if (SegmentsByCell.ContainsKey(cell))
                {
                    count++;
                }
            }
        }

        return count;
    }
}
