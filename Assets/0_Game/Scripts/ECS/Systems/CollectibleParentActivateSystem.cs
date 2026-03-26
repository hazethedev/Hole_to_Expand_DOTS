using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderFirst = true)]
[BurstCompile]
public partial class CollectibleParentActivateSystem : SystemBase
{
    private EndSimulationEntityCommandBufferSystem m_EndSimulationEntityCommandBufferSystem;

    [BurstCompile]
    protected override void OnCreate()
    {
        m_EndSimulationEntityCommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
    }
}
