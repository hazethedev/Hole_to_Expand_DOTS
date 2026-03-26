using Unity.Entities;
using Unity.Physics;
using Unity.Mathematics;
using Unity.Burst;
using Unity.Collections;

[BurstCompile]
public partial class HoleTriggerCooldownSystem : SystemBase
{
    private EntityQuery m_SleeperEntityQuery;
    private EndSimulationEntityCommandBufferSystem m_CommandBufferSystem;

    [BurstCompile]
    protected override void OnCreate()
    {
        m_CommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();

        m_SleeperEntityQuery = EntityManager.CreateEntityQuery(ComponentType.ReadOnly<SleeperComponentData>());
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        //float deltaTime = Time.DeltaTime;
        //EntityCommandBuffer.ParallelWriter ecb = m_CommandBufferSystem.CreateCommandBuffer().AsParallelWriter();

        //GoToBedJob goToBedJob = new GoToBedJob { deltaTime = deltaTime, ecb = ecb };
        //Dependency = goToBedJob.ScheduleParallel(m_SleeperEntityQuery, Dependency);
    }
}

[BurstCompile]
public partial struct GoToBedJob : IJobEntity
{
    [ReadOnly] public float deltaTime;
    public EntityCommandBuffer.ParallelWriter ecb;

    [BurstCompile]
    private void Execute(Entity entity, [EntityInQueryIndex] int entityInQueryIndex,
                            ref SleeperComponentDataTimer timer,
                            ref PhysicsGravityFactor gravityFactor,
                            ref PhysicsVelocity velocity,
                            in SleeperComponentData sleeperData,
                            in PhysicsMass mass)
    {
        if (sleeperData.motionType == BodyMotionType.Dynamic && sleeperData.reqMotionType == BodyMotionType.Kinematic)
        {
            timer.value -= deltaTime;

            if (timer.value <= 0f)
            {
                PhysicsMass physicsMass = PhysicsMass.CreateKinematic(new MassProperties
                {
                    AngularExpansionFactor = mass.AngularExpansionFactor,
                    MassDistribution = new MassDistribution
                    {
                        InertiaTensor = float3.zero,
                        Transform = new RigidTransform { pos = float3.zero, rot = quaternion.identity },
                    },
                    Volume = 1,
                });

                velocity.Linear = float3.zero;
                velocity.Angular = float3.zero;
                gravityFactor.Value = 0f;
                ecb.SetComponent(entityInQueryIndex, entity, physicsMass);

                ecb.RemoveComponent<SleeperComponentData>(entityInQueryIndex, entity);
                ecb.RemoveComponent<SleeperComponentDataTimer>(entityInQueryIndex, entity);
            }
        }
    }
}
