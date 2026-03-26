using System;
using Unity.Entities;
using Unity.Jobs;
using Unity.Collections;

public class DOTSEvents_SameFrame<T> where T : struct, IComponentData
{
    private World m_World;
    private EntityManager m_EntityManager;
    private EntityArchetype m_EventEntityArchetype;
    private EntityQuery m_EventEntityQuery;
    private Action<T> m_EventAction;

    private EventTrigger eventCaller;
    private EntityCommandBuffer entityCommandBuffer;

    public DOTSEvents_SameFrame(World world, Action<T> OnEventAction = null)
    {
        m_World = world;
        m_EventAction = OnEventAction;
        m_EntityManager = world.EntityManager;

        m_EventEntityArchetype = m_EntityManager.CreateArchetype(typeof(T));
        m_EventEntityQuery = m_EntityManager.CreateEntityQuery(typeof(T));
    }

    public EventTrigger GetEventTrigger()
    {
        eventCaller = new EventTrigger(m_EventEntityArchetype, out entityCommandBuffer);
        return eventCaller;
    }

    public void CaptureEvents(JobHandle jobHandleWhereEventsWereScheduled, Action<T> OnEventAction = null)
    {
        eventCaller.Playback(jobHandleWhereEventsWereScheduled, entityCommandBuffer, m_EntityManager, m_EventEntityQuery, OnEventAction == null ? this.m_EventAction : OnEventAction);
    }



    public struct EventTrigger
    {

        private EntityCommandBuffer.ParallelWriter entityCommandBufferParallelWriter;
        private EntityArchetype entityArchetype;

        public EventTrigger(EntityArchetype entityArchetype, out EntityCommandBuffer entityCommandBuffer)
        {
            this.entityArchetype = entityArchetype;
            entityCommandBuffer = new EntityCommandBuffer(Allocator.TempJob);
            entityCommandBufferParallelWriter = entityCommandBuffer.AsParallelWriter();
        }

        public void TriggerEvent(int entityInQueryIndex)
        {
            entityCommandBufferParallelWriter.CreateEntity(entityInQueryIndex, entityArchetype);
        }

        public void TriggerEvent(int entityInQueryIndex, T t)
        {
            Entity entity = entityCommandBufferParallelWriter.CreateEntity(entityInQueryIndex, entityArchetype);
            entityCommandBufferParallelWriter.SetComponent(entityInQueryIndex, entity, t);
        }


        public void Playback(JobHandle jobHandleWhereEventsWereScheduled, EntityCommandBuffer entityCommandBuffer, EntityManager EntityManager, EntityQuery eventEntityQuery, Action<T> EventAction)
        {
            jobHandleWhereEventsWereScheduled.Complete();
            entityCommandBuffer.Playback(EntityManager);
            entityCommandBuffer.Dispose();

            int entityCount = eventEntityQuery.CalculateEntityCount();
            if (entityCount > 0)
            {
                NativeArray<T> nativeArray = eventEntityQuery.ToComponentDataArray<T>(Allocator.TempJob);
                foreach (T t in nativeArray)
                {
                    EventAction(t);
                }
                nativeArray.Dispose();
            }

            EntityManager.DestroyEntity(eventEntityQuery);
        }

    }

}