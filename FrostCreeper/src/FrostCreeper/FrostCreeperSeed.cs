using KSerialization;
using UnityEngine;

namespace FrostCreeper;

public sealed class FrostCreeperSeed : KMonoBehaviour, ISim1000ms
{
    [MyCmpGet]
    private KSelectable _selectable = null!;

    [Serialize]
    private float _maturationRemainingSeconds;

    [Serialize]
    private float _maturationTotalSeconds;

    [Serialize]
    private bool _initialized;

    [Serialize]
    private bool _converted;

    protected override void OnSpawn()
    {
        base.OnSpawn();

        if (!_initialized)
        {
            _maturationTotalSeconds = FrostCreeperTuning.RandomSeedMaturationSeconds();
            _maturationRemainingSeconds = _maturationTotalSeconds;
            _initialized = true;
        }
        else if (_maturationTotalSeconds <= 0f)
        {
            _maturationTotalSeconds = Mathf.Max(1f, _maturationRemainingSeconds);
        }

        RefreshStatusItem();
    }

    public void Sim1000ms(float dt)
    {
        RefreshStatusItem();

        if (_converted)
        {
            return;
        }

        _maturationRemainingSeconds -= dt;
        if (_maturationRemainingSeconds > 0f)
        {
            return;
        }

        var seedPosition = transform.position;
        var cell = Grid.PosToCell(seedPosition);
        if (!FrostCreeperSpawner.TrySpawnSegmentAtCell(cell, new Vector2(seedPosition.x, seedPosition.y)))
        {
            // If conditions are still invalid, wait and retry.
            _maturationRemainingSeconds = 10f;
            return;
        }

        _converted = true;
        Util.KDestroyGameObject(gameObject);
    }

    internal float GetGrowthPercent()
    {
        if (_converted)
        {
            return 100f;
        }

        if (_maturationTotalSeconds <= 0f)
        {
            return 0f;
        }

        var fraction = 1f - (_maturationRemainingSeconds / _maturationTotalSeconds);
        return Mathf.Clamp01(fraction) * 100f;
    }

    private void RefreshStatusItem()
    {
        if (_selectable == null || !FrostCreeperStatusItems.IsInitialized)
        {
            return;
        }

        _selectable.SetStatusItem(
            Db.Get().StatusItemCategories.Main,
            FrostCreeperStatusItems.SeedGrowth,
            this);

        _selectable.SetName($"{FrostCreeperStrings.SeedDisplayName} [{GetGrowthPercent():0}%]");
    }
}
