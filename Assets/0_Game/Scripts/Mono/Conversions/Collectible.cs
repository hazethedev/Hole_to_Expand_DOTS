using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;

[DisallowMultipleComponent]
public class Collectible : MonoBehaviour, IConvertGameObjectToEntity
{
    [SerializeField] private CollectibleSettings _settings;
    [SerializeField] private string _displayName;
    [SerializeField] private int _worth;
    [SerializeField] private CollectibleType _type;
    [SerializeField] private float _gravityFactor;

    public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
    {
        dstManager.AddComponentData(entity,
                                new CollectibleComponentData
                                {
                                    settings = _settings.ToBlobAssetReference(),
                                    displayName = _displayName,
                                    worth = _worth,
                                    type = _type,
                                    gravityFactor = _gravityFactor,
                                });
    }
}


