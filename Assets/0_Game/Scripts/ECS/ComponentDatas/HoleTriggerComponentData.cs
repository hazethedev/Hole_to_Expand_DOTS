using Unity.Entities;
using Unity.Mathematics;

public struct HoleTriggerComponentData : IComponentData
{
    public bool isActive;
    public float3 position;
    public int index;
}
