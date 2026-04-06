using TUNING;
using UnityEngine;
using BUILDINGS = TUNING.BUILDINGS;

namespace FrostCreeper;

public sealed class FrostCreeperSeedConfig : IBuildingConfig
{
    public const string Id = FrostCreeperIds.SeedBuildingId;

    public override BuildingDef CreateBuildingDef()
    {
        var constructionMass = new[] { 30f, 30f };
        var constructionMaterials = new[] { SimHashes.SlimeMold.ToString(), SimHashes.Algae.ToString() };

        var def = BuildingTemplates.CreateBuildingDef(
            id: Id,
            width: 1,
            height: 1,
            anim: "walls_kanim",
            hitpoints: BUILDINGS.HITPOINTS.TIER0,
            construction_time: BUILDINGS.CONSTRUCTION_TIME_SECONDS.TIER1,
            construction_mass: constructionMass,
            construction_materials: constructionMaterials,
            melting_point: BUILDINGS.MELTING_POINT_KELVIN.TIER1,
            build_location_rule: BuildLocationRule.Anywhere,
            decor: DECOR.BONUS.TIER0,
            noise: NOISE_POLLUTION.NONE);

        def.Floodable = false;
        def.Overheatable = false;
        def.Entombable = false;
        def.AudioCategory = "Metal";
        def.BaseTimeUntilRepair = -1f;
        def.DefaultAnimState = "off";
        def.ObjectLayer = ObjectLayer.Backwall;
        def.SceneLayer = Grid.SceneLayer.LogicGatesFront;
        def.PermittedRotations = PermittedRotations.R360;

        return def;
    }

    public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
    {
        GeneratedBuildings.MakeBuildingAlwaysOperational(go);

        go.AddOrGet<AnimTileable>().objectLayer = ObjectLayer.Backwall;
        go.AddOrGet<FrostCreeperSeed>();

        BuildingConfigManager.Instance.IgnoreDefaultKComponent(typeof(RequiresFoundation), prefabTag);
    }

    public override void DoPostConfigureComplete(GameObject go)
    {
        GeneratedBuildings.RemoveLoopingSounds(go);
        BuildingTemplates.DoPostConfigure(go);
    }
}
