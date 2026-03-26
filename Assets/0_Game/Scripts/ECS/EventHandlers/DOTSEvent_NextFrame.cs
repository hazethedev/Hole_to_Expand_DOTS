using System;
using Unity.Entities;
using Unity.Jobs;
using Unity.Collections;

public class DOTSEvents_NextFrame<T> where T : unmanaged, IComponentData
{

    private World m_World;
    private EndSimulationEntityCommandBufferSystem m_EndSimulationEntityCommandBufferSystem;
    private EntityManager m_EntityManager;
    private EntityArchetype m_EventEntityArchetype;
    private EntityQuery m_EventEntityQuery;
    private Action<T> m_EventAction;

    private EventTrigger eventCaller;
    private EntityCommandBuffer entityCommandBuffer;

    public DOTSEvents_NextFrame(World world, Action<T> OnEventAction = null)
    {
        m_World = world;
        m_EventAction = OnEventAction;
        m_EndSimulationEntityCommandBufferSystem = world.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
        m_EntityManager = world.EntityManager;

        m_EventEntityArchetype = m_EntityManager.CreateArchetype(typeof(T));
        m_EventEntityQuery = m_EntityManager.CreateEntityQuery(typeof(T));
    }

    public EventTrigger GetEventTrigger()
    {
        entityCommandBuffer = m_EndSimulationEntityCommandBufferSystem.CreateCommandBuffer();
        eventCaller = new EventTrigger(m_EventEntityArchetype, entityCommandBuffer);
        return eventCaller;
    }

    public void CaptureEvents(JobHandle jobHandleWhereEventsWereScheduled, Action<T> OnEventAction = null)
    {
        m_EndSimulationEntityCommandBufferSystem.AddJobHandleForProducer(jobHandleWhereEventsWereScheduled);
        eventCaller.Playback(m_EndSimulationEntityCommandBufferSystem.CreateCommandBuffer(), m_EventEntityQuery, OnEventAction == null ? this.m_EventAction : OnEventAction);
    }



    public struct EventTrigger
    {

        private struct EventJob<K> : IJobEntity where K : unmanaged, IComponentData
        {
            public EntityCommandBuffer.ParallelWriter entityCommandBufferParallelWriter;
            public NativeList<K> nativeList;

            public void Execute(Entity entity, int index, ref K c0)
            {
                nativeList.Add(c0);
                entityCommandBufferParallelWriter.DestroyEntity(index, entity);
            }
        }

        private EntityCommandBuffer.ParallelWriter entityCommandBufferConcurrent;
        private EntityArchetype entityArchetype;

        public EventTrigger(EntityArchetype entityArchetype, EntityCommandBuffer entityCommandBuffer)
        {
            this.entityArchetype = entityArchetype;
            entityCommandBufferConcurrent = entityCommandBuffer.AsParallelWriter();
        }

        public void TriggerEvent(int entityInQueryIndex)
        {
            entityCommandBufferConcurrent.CreateEntity(entityInQueryIndex, entityArchetype);
        }

        public void TriggerEvent(int entityInQueryIndex, T t)
        {
            Entity entity = entityCommandBufferConcurrent.CreateEntity(entityInQueryIndex, entityArchetype);
            entityCommandBufferConcurrent.SetComponent(entityInQueryIndex, entity, t);
        }


        public void Playback(EntityCommandBuffer destroyEntityCommandBuffer, EntityQuery eventEntityQuery, Action<T> EventAction)
        {
            if (eventEntityQuery.CalculateEntityCount() > 0)
            {
                NativeList<T> nativeList = new NativeList<T>(Allocator.TempJob);
                new EventJob<T>
                {
                    entityCommandBufferParallelWriter = destroyEntityCommandBuffer.AsParallelWriter(),
                    nativeList = nativeList,
                }.Run(eventEntityQuery);

                foreach (T t in nativeList)
                {
                    EventAction(t);
                }

                nativeList.Dispose();
            }
        }

    }

}