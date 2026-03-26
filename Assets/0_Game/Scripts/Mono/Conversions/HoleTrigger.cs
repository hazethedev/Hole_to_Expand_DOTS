using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using UnityEngine.Jobs;
using Unity.Transforms;

public class HoleTrigger : MonoBehaviour, IConvertGameObjectToEntity
{
    [SerializeField] private HoleController _hole;

    public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
    {
        Vector3 holePos = _hole.holeTransform.position;

        dstManager.AddComponentData(entity, new HoleTriggerComponentData
        {
            isActive = _hole.index != -1,
            position = new float3(holePos.x, holePos.y, holePos.z),
            index = _hole.index,
        });

        dstManager.AddComponentData(entity, new HoleTriggerColliderComponentData { size = new float3(1f, 1f, 6f) });
    }
}

public struct HoleTriggerColliderComponentData : IComponentData
{
    public float3 size;
}
