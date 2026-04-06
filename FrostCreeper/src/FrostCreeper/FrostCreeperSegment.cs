using KSerialization;
using UnityEngine;

namespace FrostCreeper;

public sealed class FrostCreeperSegment : KMonoBehaviour, ISim1000ms
{
    [MyCmpGet]
    private KBatchedAnimController _anim = null!;

    [MyCmpGet]
    private KSelectable _selectable = null!;

    [Serialize]
    private FrostCreeperState _state = FrostCreeperState.Seeded;

    [Serialize]
    private float _spreadTimerSeconds;

    [Serialize]
    private float _poorConditionSeconds;

    [Serialize]
    private float _lethalExposureSeconds;

    [Serialize]
    private bool _registered;

    [Serialize]
    private int _cell = Grid.InvalidCell;

    [Serialize]
    private bool _hasPollutedWater;

    [Serialize]
    private bool _inIdealTemperature;

    [Serialize]
    private bool _inSurvivableTemperature;

    [Serialize]
    private bool _overcrowded;

    [Serialize]
    private bool _hasAnchor;

    [Serialize]
    private bool _hasBackwall;

    protected override void OnSpawn()
    {
        base.OnSpawn();

        _cell = Grid.PosToCell(transform.position);

        if (!Grid.IsValidCell(_cell) || !FrostCreeperRegistry.TryRegister(_cell, this))
        {
            _state = FrostCreeperState.Dead;
            Util.KDestroyGameObject(gameObject);
            return;
        }

        _registered = true;

        if (_spreadTimerSeconds <= 0f)
        {
            // Randomized initial offset prevents synchronized colony waves.
            _spreadTimerSeconds = FrostCreeperTuning.RandomSpreadIntervalSeconds();
        }

        if (_state == FrostCreeperState.Seeded)
        {
            _state = FrostCreeperState.Healthy;
        }

        ApplyVisualState();
        RefreshStatusItem();
    }

    protected override void OnCleanUp()
    {
        if (_registered)
        {
            FrostCreeperRegistry.Unregister(_cell, this);
        }

        base.OnCleanUp();
    }

    public void Sim1000ms(float dt)
    {
        if (_state == FrostCreeperState.Dead)
        {
            return;
        }

        if (!Grid.IsValidCell(_cell) || !FrostCreeperEnvironment.IsValidExistingSegmentCell(_cell))
        {
            Die();
            return;
        }

        var env = FrostCreeperEnvironment.Scan(_cell);
        CacheEnvironment(env);
        UpdateState(env, dt);
        ApplyCooling(env, dt);

        _spreadTimerSeconds -= dt;
        if (_spreadTimerSeconds <= 0f)
        {
            _spreadTimerSeconds = FrostCreeperTuning.RandomSpreadIntervalSeconds();
            TrySpread();
        }

        RefreshStatusItem();
    }

    private void UpdateState(FrostCreeperEnvironment.ScanResult env, float dt)
    {
        if (env.LethalTemperature)
        {
            _lethalExposureSeconds += dt;
            if (_lethalExposureSeconds >= FrostCreeperTuning.LethalExposureSeconds)
            {
                Die();
                return;
            }
        }
        else
        {
            _lethalExposureSeconds = Mathf.Max(0f, _lethalExposureSeconds - dt);
        }

        var healthy = env.InIdealTemperature
                      && env.HasPollutedWater
                      && !env.Overcrowded
                      && env.HasBackwall
                      && env.HasAnchor;

        if (healthy)
        {
            _poorConditionSeconds = 0f;
            SetState(FrostCreeperState.Healthy);
            return;
        }

        _poorConditionSeconds += dt;
        if (_poorConditionSeconds >= FrostCreeperTuning.DormantAfterPoorConditionsSeconds && !env.LethalTemperature)
        {
            SetState(FrostCreeperState.Dormant);
            return;
        }

        SetState(FrostCreeperState.Struggling);
    }

    private void ApplyCooling(FrostCreeperEnvironment.ScanResult env, float dt)
    {
        if (!env.InSurvivableTemperature)
        {
            return;
        }

        var multiplier = GetCoolingMultiplier();
        if (multiplier <= 0f)
        {
            return;
        }

        if (env.HasNaturalAnchor)
        {
            multiplier += FrostCreeperTuning.NaturalAnchorCoolingMultiplierBonus;
        }

        var cooling = FrostCreeperTuning.HealthyCoolingKjPerSecond * multiplier * dt;
        if (cooling > 0f)
        {
            SimMessages.ModifyEnergy(_cell, -cooling, 3000f, SimMessages.EnergySourceID.HeatBulb);
        }
    }

    private void TrySpread()
    {
        if (_state != FrostCreeperState.Healthy)
        {
            return;
        }

        if (FrostCreeperRegistry.CountNearby(_cell, FrostCreeperTuning.CrowdingRadius) > FrostCreeperTuning.MaxNearbySegmentsForHealthySpread)
        {
            return;
        }

        var candidates = GetAdjacentCellsRandomized(_cell);
        for (var i = 0; i < candidates.Length; i++)
        {
            var cell = candidates[i];
            if (!FrostCreeperEnvironment.IsValidGrowthCell(cell))
            {
                continue;
            }

            var env = FrostCreeperEnvironment.Scan(cell);
            if (!env.InSurvivableTemperature)
            {
                continue;
            }

            var chance = GetSpreadChance(env);
            if (Random.value > chance)
            {
                continue;
            }

            FrostCreeperSpawner.TrySpawnSegmentAtCell(cell);
            return;
        }
    }

    private float GetSpreadChance(FrostCreeperEnvironment.ScanResult env)
    {
        var chance = FrostCreeperTuning.BaseSpreadChance;

        if (env.InIdealTemperature)
        {
            chance += FrostCreeperTuning.IdealTemperatureSpreadBonus;
        }

        if (env.HasPollutedWater)
        {
            chance += FrostCreeperTuning.PollutedWaterSpreadBonus;
        }

        if (env.HasNaturalAnchor)
        {
            chance += FrostCreeperTuning.NaturalAnchorSpreadBonus;
        }
        else
        {
            chance *= FrostCreeperTuning.ArtificialSurfaceSpreadMultiplier;
        }

        if (env.Overcrowded)
        {
            chance *= FrostCreeperTuning.CrowdingSpreadMultiplier;
        }

        return Mathf.Clamp01(chance);
    }

    private static int[] GetAdjacentCellsRandomized(int cell)
    {
        var cells = new[]
        {
            Grid.CellAbove(cell),
            Grid.CellBelow(cell),
            Grid.CellLeft(cell),
            Grid.CellRight(cell)
        };

        for (var i = cells.Length - 1; i > 0; i--)
        {
            var j = Random.Range(0, i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }

        return cells;
    }

    private float GetCoolingMultiplier()
    {
        switch (_state)
        {
            case FrostCreeperState.Healthy:
                return 1f;
            case FrostCreeperState.Struggling:
                return FrostCreeperTuning.StrugglingCoolingMultiplier;
            case FrostCreeperState.Dormant:
                return FrostCreeperTuning.DormantCoolingMultiplier;
            default:
                return 0f;
        }
    }

    private void SetState(FrostCreeperState next)
    {
        if (_state == next)
        {
            return;
        }

        _state = next;
        ApplyVisualState();
    }

    private void ApplyVisualState()
    {
        if (_anim == null)
        {
            return;
        }

        switch (_state)
        {
            case FrostCreeperState.Healthy:
                _anim.TintColour = new Color(0.70f, 0.96f, 1.00f, 1f);
                break;
            case FrostCreeperState.Struggling:
                _anim.TintColour = new Color(0.58f, 0.77f, 0.86f, 1f);
                break;
            case FrostCreeperState.Dormant:
                _anim.TintColour = new Color(0.44f, 0.58f, 0.66f, 1f);
                break;
            case FrostCreeperState.Dead:
                _anim.TintColour = new Color(0.30f, 0.30f, 0.30f, 1f);
                break;
            default:
                _anim.TintColour = Color.white;
                break;
        }
    }

    private void Die()
    {
        SetState(FrostCreeperState.Dead);
        Util.KDestroyGameObject(gameObject);
    }

    internal string GetDisplayState()
    {
        switch (_state)
        {
            case FrostCreeperState.Healthy:
                return "Healthy";
            case FrostCreeperState.Struggling:
                return "Struggling";
            case FrostCreeperState.Dormant:
                return "Dormant";
            case FrostCreeperState.Dead:
                return "Dead";
            default:
                return "Seeded";
        }
    }

    internal int GetSpreadTimerSeconds()
    {
        return Mathf.CeilToInt(Mathf.Max(0f, _spreadTimerSeconds));
    }

    internal string GetWaterStatusText()
    {
        return _hasPollutedWater ? "Present" : "Missing";
    }

    internal string GetTemperatureStatusText()
    {
        if (_inIdealTemperature)
        {
            return "Ideal";
        }

        if (_inSurvivableTemperature)
        {
            return "Survivable";
        }

        return "Lethal";
    }

    internal string GetCrowdingStatusText()
    {
        return _overcrowded ? "Overcrowded" : "Clear";
    }

    internal string GetAnchorStatusText()
    {
        return _hasAnchor ? "Valid" : "Missing";
    }

    internal string GetBackwallStatusText()
    {
        return _hasBackwall ? "Present" : "None";
    }

    private void CacheEnvironment(FrostCreeperEnvironment.ScanResult env)
    {
        _hasPollutedWater = env.HasPollutedWater;
        _inIdealTemperature = env.InIdealTemperature;
        _inSurvivableTemperature = env.InSurvivableTemperature;
        _overcrowded = env.Overcrowded;
        _hasAnchor = env.HasAnchor;
        _hasBackwall = env.HasBackwall;
    }

    private void RefreshStatusItem()
    {
        if (_selectable == null || !FrostCreeperStatusItems.IsInitialized)
        {
            return;
        }

        _selectable.SetStatusItem(
            Db.Get().StatusItemCategories.Main,
            FrostCreeperStatusItems.SegmentActivity,
            this);
    }
}
