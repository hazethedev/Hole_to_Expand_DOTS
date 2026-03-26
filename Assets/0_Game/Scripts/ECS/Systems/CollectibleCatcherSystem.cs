using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Transforms;
using Unity.Burst;

[UpdateAfter(typeof(TransformSystemGroup))]
[BurstCompile]
public partial class CollectibleCatcherSystem : SystemBase
{
    private EntityQuery m_DestroyableEntityQuery;
    private EndSimulationEntityCommandBufferSystem m_CommandBufferSystem;

    private DOTSEvents_SameFrame<CollectibleCollectedEvent> m_DotsEvents;

    [BurstCompile]
    protected override void OnCreate()
    {
        m_CommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();

        EntityQueryDesc desc = new EntityQueryDesc
        {
            All = new ComponentType[] { ComponentType.ReadOnly<DestroyableTag>() },
            None = new ComponentType[] { ComponentType.ReadOnly<CollectibleWillDestroyTag>() },
        };

        m_DestroyableEntityQuery = GetEntityQuery(desc);

        m_DotsEvents = new DOTSEvents_SameFrame<CollectibleCollectedEvent>(World.DefaultGameObjectInjectionWorld);
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        EntityCommandBuffer.ParallelWriter ecb = m_CommandBufferSystem.CreateCommandBuffer().AsParallelWriter();

        DOTSEvents_SameFrame<CollectibleCollectedEvent>.EventTrigger eventTrigger = m_DotsEvents.GetEventTrigger();

        CollectCollectibleJob collectCollectibleJob = new CollectCollectibleJob { ecb = ecb, eventTrigger = eventTrigger };
        Dependency = collectCollectibleJob.ScheduleParallel(m_DestroyableEntityQuery, Dependency);

        m_DotsEvents.CaptureEvents(Dependency, (CollectibleCollectedEvent collectibleCollectedEvent) =>
        {
            Taptic.Light();
            GameManager.Instance.inGameEventChannel.RaiseCollectibleCollectedEvent(collectibleCollectedEvent.eventArgs);
        });
    }
}

[BurstCompile]
public partial struct CollectCollectibleJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter ecb;
    public DOTSEvents_SameFrame<CollectibleCollectedEvent>.EventTrigger eventTrigger;

    [BurstCompile]
    private void Execute(Entity entity, [EntityInQueryIndex] int entityInQueryIndex, in CollectibleComponentData collectibleComponentData, in Translation translation)
    {
        if (translation.Value.y < -5f)
        {
            ecb.AddComponent(entityInQueryIndex, entity, new CollectibleWillDestroyTag());
            eventTrigger.TriggerEvent(entityInQueryIndex, new CollectibleCollectedEvent { eventArgs = CollectibleCollectedEvent.Create(collectibleComponentData, translation.Value) });
        }
    }
}

public struct CollectibleWillDestroyTag : IComponentData { }

public struct CollectibleCollectedEvent : IComponentData
{
    public CollectibleCollectedEventArgs eventArgs;

    public static CollectibleCollectedEventArgs Create(CollectibleComponentData data, float3 worldPosition)
    {
        return new CollectibleCollectedEventArgs { displayName = data.displayName, type = data.type, worth = data.worth, position = worldPosition };
    }
}

public struct CollectibleCollectedEventArgs
{
    public FixedString64Bytes displayName;
    public int worth;
    public CollectibleType type;
    public float3 position;
}
