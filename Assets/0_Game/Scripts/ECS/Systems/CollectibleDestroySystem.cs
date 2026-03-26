using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

[UpdateAfter(typeof(CollectibleCatcherSystem))]
[BurstCompile]
public partial class CollectibleDestroySystem : SystemBase
{
    private EntityQuery m_CollectibleDestroyTagQuery;
    private EndSimulationEntityCommandBufferSystem m_CommandBufferSystem;

    [BurstCompile]
    protected override void OnCreate()
    {
        m_CommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
        m_CollectibleDestroyTagQuery = GetEntityQuery(ComponentType.ReadOnly<CollectibleWillDestroyTag>());
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        EntityCommandBuffer.ParallelWriter ecb = m_CommandBufferSystem.CreateCommandBuffer().AsParallelWriter();

        DestroyJob destroyJob = new DestroyJob { ECB = ecb };
        Dependency = destroyJob.ScheduleParallel(m_CollectibleDestroyTagQuery, Dependency);
    }
}

[BurstCompile]
public partial struct DestroyJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter ECB;

    [BurstCompile]
    private void Execute(Entity entity, [EntityInQueryIndex] int entityInQueryIndex, in Translation translation)
    {
        if (translation.Value.y <= -50)
        {
            ECB.DestroyEntity(entityInQueryIndex, entity);
        }
    }
}
