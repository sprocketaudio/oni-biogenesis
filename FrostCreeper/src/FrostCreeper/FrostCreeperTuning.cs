using UnityEngine;

namespace FrostCreeper;

internal static class FrostCreeperTuning
{
    internal const float SeedMaturationMinSeconds = 600f;   // 1 cycle
    internal const float SeedMaturationMaxSeconds = 1200f;  // 2 cycles

    internal const float MinSpreadIntervalSeconds = 30f;
    internal const float MaxSpreadIntervalSeconds = 60f;

    internal const int PollutedWaterRadius = 3;
    internal const int CrowdingRadius = 3;
    internal const int MaxNearbySegmentsForHealthySpread = 8;

    internal const float BaseSpreadChance = 0.08f;
    internal const float IdealTemperatureSpreadBonus = 0.14f;
    internal const float PollutedWaterSpreadBonus = 0.14f;
    internal const float NaturalAnchorSpreadBonus = 0.08f;
    internal const float CrowdingSpreadMultiplier = 0.2f;
    internal const float ArtificialSurfaceSpreadMultiplier = 0.75f;

    internal const float HealthyCoolingKjPerSecond = 0.12f;
    internal const float StrugglingCoolingMultiplier = 0.5f;
    internal const float DormantCoolingMultiplier = 0.05f;
    internal const float NaturalAnchorCoolingMultiplierBonus = 0.1f;

    internal const float IdealLowKelvin = 283.15f;       // 10 C
    internal const float IdealHighKelvin = 308.15f;      // 35 C
    internal const float SurvivalLowKelvin = 268.15f;    // -5 C
    internal const float SurvivalHighKelvin = 323.15f;   // 50 C

    internal const float DormantAfterPoorConditionsSeconds = 240f;
    internal const float LethalExposureSeconds = 120f;

    internal static float RandomSeedMaturationSeconds() =>
        Random.Range(SeedMaturationMinSeconds, SeedMaturationMaxSeconds);

    internal static float RandomSpreadIntervalSeconds() =>
        Random.Range(MinSpreadIntervalSeconds, MaxSpreadIntervalSeconds);
}
