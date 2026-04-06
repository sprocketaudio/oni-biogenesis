using STRINGS;
using TUNING;
using UnityEngine;

namespace FrostCreeper;

public sealed class FrostCreeperSegmentConfig : IEntityConfig
{
    public const string Id = FrostCreeperIds.SegmentEntityId;

    public GameObject CreatePrefab()
    {
        var entity = EntityTemplates.CreatePlacedEntity(
            id: Id,
            name: UI.FormatAsLink(FrostCreeperStrings.SegmentDisplayName, Id),
            desc: FrostCreeperStrings.SegmentDescription,
            mass: 1f,
            anim: Assets.GetAnim("walls_kanim"),
            initialAnim: "off",
            sceneLayer: Grid.SceneLayer.BuildingBack,
            width: 1,
            height: 1,
            decor: DECOR.NONE,
            defaultTemperature: 293.15f);

        entity.AddOrGet<FrostCreeperSegment>();

        var kb = entity.GetComponent<KBatchedAnimController>();
        if (kb != null)
        {
            kb.sceneLayer = Grid.SceneLayer.BuildingBack;
            kb.isMovable = false;
        }

        return entity;
    }

    public void OnPrefabInit(GameObject inst)
    {
    }

    public void OnSpawn(GameObject inst)
    {
    }

    public string[] GetDlcIds()
    {
        return new[] { DlcManager.VANILLA_ID, DlcManager.EXPANSION1_ID };
    }
}
