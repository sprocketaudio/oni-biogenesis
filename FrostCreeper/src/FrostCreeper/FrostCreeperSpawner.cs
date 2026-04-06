using UnityEngine;

namespace FrostCreeper;

internal static class FrostCreeperSpawner
{
    internal static bool TrySpawnSegmentAtCell(int cell, Vector2? preferredWorldPosition = null)
    {
        if (!FrostCreeperEnvironment.IsValidGrowthCell(cell))
        {
            return false;
        }

        var prefab = Assets.GetPrefab(FrostCreeperIds.SegmentEntityId);
        if (prefab == null)
        {
            return false;
        }

        var position = Grid.CellToPosCCC(cell, Grid.SceneLayer.BuildingBack);
        if (preferredWorldPosition.HasValue)
        {
            var preferred = preferredWorldPosition.Value;
            position.x = preferred.x;
            position.y = preferred.y;
        }

        var instance = GameUtil.KInstantiate(prefab, position, Grid.SceneLayer.BuildingBack);
        if (instance == null)
        {
            return false;
        }

        instance.SetActive(true);
        return true;
    }
}
