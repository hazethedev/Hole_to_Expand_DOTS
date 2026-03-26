using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[BurstCompile]
public partial class HoleTriggerScaleSystem : SystemBase
{
    [BurstCompile]
    public partial struct ChangeBoxColliderSizeJob : IJobEntity
    {
        [BurstCompile]
        public void Execute(ref PhysicsCollider collider, in HoleTriggerColliderComponentData holeTriggerColliderData)
        {
            // make sure we are dealing with boxes
            if (collider.Value.Value.Type != ColliderType.Box) return;

            // tweak the physical representation of the box

            // NOTE: this approach affects all instances using the same BlobAsset
            // so you cannot simply use this approach for instantiated prefabss
            // if you want to modify prefab instances independently, you need to create
            // unique BlobAssets at run-time and dispose them when you are done

            float3 oldSize = 1.0f;
            float3 newSize = 1.0f;
            unsafe
            {
                // grab the box pointer
                BoxCollider* bxPtr = (BoxCollider*)collider.ColliderPtr;
                oldSize = bxPtr->Size;
                newSize = holeTriggerColliderData.size;

                BoxGeometry boxGeometry = bxPtr->Geometry;
                newSize.z = 60f;
                newSize.x = newSize.y;
                boxGeometry.Size = newSize;
                boxGeometry.Center = new float3(0f, newSize.z * .5f, 0f);
                bxPtr->Geometry = boxGeometry;
            }
        }
    }

    [BurstCompile]
    protected override void OnUpdate() => Dependency = new ChangeBoxColliderSizeJob().ScheduleParallel(Dependency);
}
