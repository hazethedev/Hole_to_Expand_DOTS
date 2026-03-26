using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;
using Unity.Entities;
using Unity.Jobs;
using Unity.Collections;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Burst;

[UpdateBefore(typeof(HoleTriggerSystem))]
[BurstCompile]
public partial class HoleTriggerTranslationSystem : SystemBase
{
    [BurstCompile]
    protected override void OnUpdate()
    {
        List<HoleController> holes = HoleManager.Instance.holes;
        int posCount = holes.Count;

        NativeArray<float3> positionArray = new NativeArray<float3>(posCount, Allocator.TempJob);

        for (int i = 0; i < posCount; i++)
        {
            positionArray[i] = holes[i].holeTransform.position;
        }

        HoleTriggerTranslationJob holeTriggerTranslationJob = new HoleTriggerTranslationJob { positionArray = positionArray };
        Dependency = holeTriggerTranslationJob.Schedule(Dependency);
        Dependency.Complete();

        positionArray.Dispose();
    }
}

[BurstCompile]
public partial struct HoleTriggerTranslationJob : IJobEntity
{
    public NativeArray<float3> positionArray;

    [BurstCompile]
    private void Execute(ref Translation translation, in HoleTriggerComponentData holeTriggerData)
    {
        translation.Value = positionArray[holeTriggerData.index];
    }
}
