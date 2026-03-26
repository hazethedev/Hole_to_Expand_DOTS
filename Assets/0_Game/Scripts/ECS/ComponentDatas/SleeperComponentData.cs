using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

[GenerateAuthoringComponent]
public struct SleeperComponentData : IComponentData
{
    public BodyMotionType motionType;
    public BodyMotionType reqMotionType;
}

public struct SleeperComponentDataTimer : IComponentData
{
    public float value;
}

public enum BodyMotionType : byte
{
    Dynamic,
    Kinematic,
    Static,
}
