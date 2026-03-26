using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

public struct CollectibleComponentData : IComponentData
{
    public BlobAssetReference<CollectibleSettingsAsset> settings;
    public FixedString64Bytes displayName;
    public int worth;
    public CollectibleType type;
    public float gravityFactor;
}
