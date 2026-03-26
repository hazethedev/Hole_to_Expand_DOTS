//using Unity.Entities;
//using Unity.Collections;
//using Unity.Physics;
//using Unity.Burst;
//using Unity.Assertions;

//[BurstCompile]
//struct TriggerEnterOrStayJob<T1, T2> : ITriggerEventsJob
//        where T1 : struct, IComponentData
//        where T2 : struct, IComponentData
//{
//    public BufferFromEntity<PhysicsInteraction> contactInteractionAccess;

//    public ComponentDataFromEntity<T1> componentData1;
//    public ComponentDataFromEntity<T2> componentData2;
//    public EntityCommandBuffer entityCommandBuffer;

//    public void Execute(TriggerEvent triggerEvent)
//    {
//        Entity entityA = triggerEvent.EntityA;
//        Entity entityB = triggerEvent.EntityB;

//        bool isEntityABelongs1 = componentData1.HasComponent(entityA);
//        bool isEntityBBelongs1 = componentData1.HasComponent(entityB);
//        bool isEntityABelongs2 = componentData2.HasComponent(entityA);
//        bool isEntityBBelongs2 = componentData2.HasComponent(entityB);

//        if (isEntityABelongs1 && isEntityBBelongs1) return;
//        if (isEntityABelongs2 && isEntityBBelongs2) return;

//        if (isEntityABelongs1 && isEntityBBelongs2)
//        {

//            bool entityAHasBuffer = contactInteractionAccess.HasComponent(entityA);
//            bool entityBHasBuffer = contactInteractionAccess.HasComponent(entityB);

//            if (entityAHasBuffer && entityBHasBuffer)
//            {
//                DynamicBuffer<PhysicsInteraction> entityAInteractionBuffer = contactInteractionAccess[entityA];
//                DynamicBuffer<PhysicsInteraction> entityBInteractionBuffer = contactInteractionAccess[entityB];

//                int index = entityAInteractionBuffer.AsNativeArray().IndexOf(entityB);

//                if (index != -1)
//                {
//                    PhysicsInteraction track = entityAInteractionBuffer[index];
//                    Assert.IsTrue(track.type == ContactType.Trigger && entityBInteractionBuffer.AsNativeArray().Contains(entityA), "Contact state uyusmazligi");
//                    ContactState state = track.state == ContactState.Exit ? ContactState.Stay : ContactState.Enter;
//                    track.state = state;
//                    entityAInteractionBuffer[index] = track;
//                    index = entityBInteractionBuffer.AsNativeArray().IndexOf(entityA);
//                    track = entityBInteractionBuffer[index];
//                    track.state = state;
//                    entityBInteractionBuffer[index] = track;
//                }
//                else
//                {
//                    Assert.IsTrue(!entityBInteractionBuffer.AsNativeArray().Contains(entityA), "Contact state uyusmazligi");
//                    entityAInteractionBuffer.Add(new PhysicsInteraction { other = entityB, state = ContactState.Enter, type = ContactType.Trigger });
//                    entityBInteractionBuffer.Add(new PhysicsInteraction { other = entityA, state = ContactState.Enter, type = ContactType.Trigger });
//                }
//            }
//            else if (entityAHasBuffer || entityBHasBuffer)
//            {
//                DynamicBuffer<PhysicsInteraction> interactionBuffer = contactInteractionAccess[entityAHasBuffer ? entityA : entityB];
//                Entity other = entityAHasBuffer ? entityB : entityA;
//                int index = interactionBuffer.AsNativeArray().IndexOf(other);

//                if (index != -1)
//                {
//                    PhysicsInteraction track = interactionBuffer[index];
//                    Assert.IsTrue(track.type == ContactType.Trigger, "Contact state uyusmazligi");
//                    track.state = track.state == ContactState.Exit ? ContactState.Stay : ContactState.Enter;
//                    interactionBuffer[index] = track;
//                }
//                else
//                {
//                    interactionBuffer.Add(new PhysicsInteraction { other = other, state = ContactState.Enter, type = ContactType.Trigger });
//                }
//            }

//        }
//    }
//}
