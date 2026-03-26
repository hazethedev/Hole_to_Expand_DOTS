using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;
using Unity.Entities;
using Unity.Transforms;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Rendering;

public partial class GenerateMeshSystem : SystemBase
{
    NativeArray<float3> meshVertices;
    NativeArray<int3> meshTriangles;

    private EndSimulationEntityCommandBufferSystem m_commandBufferSystem;

    protected override void OnCreate()
    {
        m_commandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
    }

    protected override void OnUpdate()
    {
        Vector3[] vertices = HoleManager.Instance.generatedMesh.vertices;
        int[] triangles = HoleManager.Instance.generatedMesh.triangles;

        EntityCommandBuffer ecb = m_commandBufferSystem.CreateCommandBuffer();

        Entities
            .WithAll<GroundMeshTag>()
            .WithoutBurst()
            .ForEach((Entity entity) => 
            {
                using (meshTriangles = new NativeArray<int3>(triangles.Length / 3, Allocator.Temp))
                using (meshVertices = new NativeArray<float3>(vertices.Length, Allocator.Temp))
                {
                    int index = 0;
                    foreach (Vector3 vertice in vertices)
                    {
                        meshVertices[index++] = vertice;
                    }

                    index = 0;
                    for (int i = 0; i < triangles.Length; i += 3)
                    {
                        meshTriangles[index++] = new int3(triangles[i], triangles[i + 1], triangles[i + 2]);
                    }

                    BlobAssetReference<Unity.Physics.Collider> meshColliderReference = Unity.Physics.MeshCollider.Create(meshVertices, meshTriangles, Unity.Physics.CollisionFilter.Default);

                    ecb.AddComponent(entity, new PhysicsCollider() { Value = meshColliderReference });
                }
            })
            .Run();

        meshVertices.Dispose();
        meshTriangles.Dispose();
    }
}
