using HarmonyLib;

namespace FrostCreeper.Patches;

internal static class FrostCreeperPatches
{
    private const string TechId = "TemperatureModulation";
    private static readonly HashedString PlanCategory = new HashedString("Utilities");

    [HarmonyPatch(typeof(Game), "OnSpawn")]
    private static class Game_OnPrefabInit_Patch
    {
        private static void Postfix()
        {
            FrostCreeperRegistry.Reset();
        }
    }

    [HarmonyPatch(typeof(EntityConfigManager), "LoadGeneratedEntities")]
    private static class EntityConfigManager_LoadGeneratedEntities_Patch
    {
        private static void Prefix()
        {
            FrostCreeperStrings.Register();
        }
    }

    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    private static class GeneratedBuildings_LoadGeneratedBuildings_Patch
    {
        private static void Prefix()
        {
            ModUtil.AddBuildingToPlanScreen(PlanCategory, FrostCreeperSeedConfig.Id);
        }
    }

    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    private static class Db_Initialize_Patch
    {
        private static void Postfix()
        {
            FrostCreeperStrings.Register();
            FrostCreeperStatusItems.Initialize();

            var tech = Db.Get().Techs.Get(TechId);
            if (tech == null || tech.unlockedItemIDs.Contains(FrostCreeperSeedConfig.Id))
            {
                return;
            }

            tech.unlockedItemIDs.Add(FrostCreeperSeedConfig.Id);
        }
    }
}
