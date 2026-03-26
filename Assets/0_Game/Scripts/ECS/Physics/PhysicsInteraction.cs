using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

[InternalBufferCapacity(4)]
public struct PhysicsInteraction : IBufferElementData, IEquatable<Entity>, IEquatable<PhysicsInteraction>
{
    public Entity other;
    public ContactState state;
    public ContactType type;
    public bool interactable;

    public bool Equals(Entity other)
        => other == this.other;

    public bool Equals(PhysicsInteraction other)
        => other.other == this.other &&
        ((other.type & type) > 0) && 
        ((other.state & state) > ContactState.None);
}
