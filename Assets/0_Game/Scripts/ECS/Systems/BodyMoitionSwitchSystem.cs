using Unity.Entities;
using Unity.Jobs;
using Unity.Physics;
using Unity.Mathematics;
using Unity.Burst;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[BurstCompile]
public partial class BodyMoitionSwitchSystem : SystemBase
{
    private EndSimulationEntityCommandBufferSystem m_EntityCommandBufferSystem;

    [BurstCompile]
    protected override void OnCreate()
    {
        m_EntityCommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        EntityCommandBuffer.ParallelWriter entityCommandBuffer = m_EntityCommandBufferSystem.CreateCommandBuffer().AsParallelWriter();

        SwitchMotionJob switchMotionJob = new SwitchMotionJob { entityCommandBuffer = entityCommandBuffer };

        Dependency = switchMotionJob.ScheduleParallel(Dependency);
        m_EntityCommandBufferSystem.AddJobHandleForProducer(Dependency);
    }
}

[BurstCompile]
public partial struct SwitchMotionJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter entityCommandBuffer;

    [BurstCompile]
    private void Execute(Entity entity, [EntityInQueryIndex] int entityInQueryIndex,
                        ref PhysicsGravityFactor gravityFactor,
                        in DynamicBuffer<PhysicsInteraction> interactionBuffer,
                        in PhysicsMass compMass,
                        in CollectibleComponentData collectibleData)
    {
        for (int i = 0; i < interactionBuffer.Length; i++)
        {
            if (interactionBuffer[i].state == ContactState.Enter)
            {
                PhysicsMass physicsMass = PhysicsMass.CreateDynamic(new MassProperties
                {
                    AngularExpansionFactor = compMass.AngularExpansionFactor,
                    MassDistribution = new MassDistribution
                    {
                        InertiaTensor = new float3(1f, 1f, 1f),
                        Transform = compMass.Transform,
                    },
                    Volume = 1
                }, 10f);

                gravityFactor.Value = collectibleData.gravityFactor == 0 ? 150f : collectibleData.gravityFactor;
                entityCommandBuffer.SetComponent(entityInQueryIndex, entity, physicsMass);
                //entityCommandBuffer.AddComponent(entityInQueryIndex, entity, new SleeperComponentData
                //{
                //    reqMotionType = BodyMotionType.Kinematic,
                //    motionType = BodyMotionType.Dynamic
                //});
                //entityCommandBuffer.AddComponent(entityInQueryIndex, entity, new SleeperComponentDataTimer { value = 10f });

                entityCommandBuffer.AddComponent<DestroyableTag>(entityInQueryIndex, entity);
            }
            else if (interactionBuffer[i].state == ContactState.Exit)
            {
                gravityFactor.Value = 9.87f;
            }
        }
    }
}

public struct DestroyableTag : IComponentData
{

}
