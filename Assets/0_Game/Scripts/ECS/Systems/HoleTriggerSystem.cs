using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Physics;
using Unity.Physics.Systems;

[UpdateInGroup(typeof(SimulationSystemGroup))]
[BurstCompile]
public partial class HoleTriggerSystem : SystemBase
{
    private StepPhysicsWorld m_StepPhysicsWorldSystem;
    private EndSimulationEntityCommandBufferSystem m_CommandBufferSystem;
    private EndFramePhysicsSystem m_EndFramePhysicsSystem;

    public JobHandle finalDependency { get; private set; }

    [BurstCompile]
    protected override void OnCreate()
    {
        m_StepPhysicsWorldSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<StepPhysicsWorld>();
        m_CommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
        m_EndFramePhysicsSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndFramePhysicsSystem>();
    }

    [BurstCompile]
    protected override void OnStartRunning()
    {
        m_EndFramePhysicsSystem.RegisterPhysicsRuntimeSystemReadOnly();
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        EntityCommandBuffer entityCommandBuffer = m_CommandBufferSystem.CreateCommandBuffer();

        JobHandle frameDependency = JobHandle.CombineDependencies(Dependency, m_StepPhysicsWorldSystem.FinalSimulationJobHandle);

        frameDependency = Entities
            .WithName("ContactToNextInteraction")
            .WithBurst()
            .ForEach((ref DynamicBuffer<PhysicsInteraction> interactionBuffer) =>
            {

                for (int i = 0, length = interactionBuffer.Length; i < length; i++)
                {
                    PhysicsInteraction interaction = interactionBuffer[i];
                    interaction.state = interaction.state > ContactState.Exit ? ContactState.Exit : ContactState.None;
                    interactionBuffer[i] = interaction;
                }

            }).ScheduleParallel(frameDependency);

        var contactInteractionAccess = GetBufferFromEntity<PhysicsInteraction>();
        frameDependency = new TriggerEnterOrStayJob<CollectibleComponentData, HoleTriggerComponentData>
        {
            contactInteractionAccess = contactInteractionAccess,
            componentData1 = GetComponentDataFromEntity<CollectibleComponentData>(),
            componentData2 = GetComponentDataFromEntity<HoleTriggerComponentData>(),
            entityCommandBuffer = entityCommandBuffer,
        }
        .Schedule(m_StepPhysicsWorldSystem.Simulation, frameDependency);
        m_CommandBufferSystem.AddJobHandleForProducer(frameDependency);

        //frameDependency = new TriggerEnterOrStayJob<CollectibleParentTag, HoleTriggerComponentData>
        //{
        //    contactInteractionAccess = contactInteractionAccess,
        //    componentData1 = GetComponentDataFromEntity<CollectibleParentTag>(),
        //    componentData2 = GetComponentDataFromEntity<HoleTriggerComponentData>(),
        //    entityCommandBuffer = entityCommandBuffer,
        //}
        //.Schedule(m_StepPhysicsWorldSystem.Simulation, frameDependency);
        //m_CommandBufferSystem.AddJobHandleForProducer(frameDependency);

        frameDependency = Entities
            .WithName("RemoveContact")
            .WithBurst()
            .ForEach((ref DynamicBuffer<PhysicsInteraction> interactionBuffer) =>
            {
                for (int i = 0; i < interactionBuffer.Length; i++)
                {
                    PhysicsInteraction stay = interactionBuffer[i];
                    if (stay.state == ContactState.None)
                        interactionBuffer.RemoveAt(i--);
                }
            })
            .ScheduleParallel(frameDependency);

        Dependency = finalDependency = frameDependency;
    }

    [BurstCompile]
    struct TriggerEnterOrStayJob<T1, T2> : ITriggerEventsJob
        where T1 : struct, IComponentData
        where T2 : struct, IComponentData
    {
        public BufferFromEntity<PhysicsInteraction> contactInteractionAccess;

        [ReadOnly] public ComponentDataFromEntity<T1> componentData1;
        [ReadOnly] public ComponentDataFromEntity<T2> componentData2;
        public EntityCommandBuffer entityCommandBuffer;

        [BurstCompile]
        public void Execute(TriggerEvent triggerEvent)
        {
            Entity entityA = triggerEvent.EntityA;
            Entity entityB = triggerEvent.EntityB;

            bool isEntityABelongs1 = componentData1.HasComponent(entityA);
            bool isEntityBBelongs1 = componentData1.HasComponent(entityB);
            bool isEntityABelongs2 = componentData2.HasComponent(entityA);
            bool isEntityBBelongs2 = componentData2.HasComponent(entityB);

            if (isEntityABelongs1 && isEntityBBelongs1) return;
            if (isEntityABelongs2 && isEntityBBelongs2) return;

            if ((isEntityABelongs1 && isEntityBBelongs2) || (isEntityABelongs2 && isEntityBBelongs1))
            {

                bool entityAHasBuffer = contactInteractionAccess.HasComponent(entityA);
                bool entityBHasBuffer = contactInteractionAccess.HasComponent(entityB);

                if (entityAHasBuffer && entityBHasBuffer)
                {
                    DynamicBuffer<PhysicsInteraction> entityAInteractionBuffer = contactInteractionAccess[entityA];
                    DynamicBuffer<PhysicsInteraction> entityBInteractionBuffer = contactInteractionAccess[entityB];

                    int index = entityAInteractionBuffer.AsNativeArray().IndexOf(entityB);

                    if (index != -1)
                    {
                        PhysicsInteraction track = entityAInteractionBuffer[index];
                        //Assert.IsTrue(track.type == ContactType.Trigger && entityBInteractionBuffer.AsNativeArray().Contains(entityA), "Contact state uyusmazligi");
                        ContactState state = track.state == ContactState.Exit ? ContactState.Stay : ContactState.Enter;
                        track.state = state;
                        entityAInteractionBuffer[index] = track;
                        index = entityBInteractionBuffer.AsNativeArray().IndexOf(entityA);
                        track = entityBInteractionBuffer[index];
                        track.state = state;
                        entityBInteractionBuffer[index] = track;
                    }
                    else
                    {
                        //Assert.IsTrue(!entityBInteractionBuffer.AsNativeArray().Contains(entityA), "Contact state uyusmazligi");
                        entityAInteractionBuffer.Add(new PhysicsInteraction { other = entityB, state = ContactState.Enter, type = ContactType.Trigger });
                        entityBInteractionBuffer.Add(new PhysicsInteraction { other = entityA, state = ContactState.Enter, type = ContactType.Trigger });
                    }
                }
                else if (entityAHasBuffer || entityBHasBuffer)
                {
                    DynamicBuffer<PhysicsInteraction> interactionBuffer = contactInteractionAccess[entityAHasBuffer ? entityA : entityB];
                    Entity other = entityAHasBuffer ? entityB : entityA;
                    int index = interactionBuffer.AsNativeArray().IndexOf(other);

                    if (index != -1)
                    {
                        PhysicsInteraction track = interactionBuffer[index];
                        //Assert.IsTrue(track.type == ContactType.Trigger, "Contact state uyusmazligi");
                        track.state = track.state == ContactState.Exit ? ContactState.Stay : ContactState.Enter;
                        interactionBuffer[index] = track;
                    }
                    else
                    {
                        interactionBuffer.Add(new PhysicsInteraction { other = other, state = ContactState.Enter, type = ContactType.Trigger });
                    }
                }

            }
        }
    }
}
