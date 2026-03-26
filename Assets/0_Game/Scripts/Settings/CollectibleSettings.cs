using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Unity.Collections;

[CreateAssetMenu(menuName = "Collectible Settings")]
public class CollectibleSettings : ScriptableObject
{
    private static Dictionary<string, BlobAssetReference<CollectibleSettingsAsset>> _allocations = new Dictionary<string, BlobAssetReference<CollectibleSettingsAsset>>();

    public Color color;

    public BlobAssetReference<CollectibleSettingsAsset> ToBlobAssetReference()
    {
        if (_allocations.ContainsKey(this.name))
        {
            return _allocations[this.name];
        }
        else
        {
            BlobAssetReference<CollectibleSettingsAsset> settings;
            {
                BlobBuilder blobBuilder = new BlobBuilder(Allocator.Temp);
                ref CollectibleSettingsAsset root = ref blobBuilder.ConstructRoot<CollectibleSettingsAsset>();
                {
                    root.color = color;
                }

                settings = blobBuilder.CreateBlobAssetReference<CollectibleSettingsAsset>(Allocator.Temp);
                blobBuilder.Dispose();
            }

            _allocations.Add(this.name, settings);

            return settings;
        }
    }
}

