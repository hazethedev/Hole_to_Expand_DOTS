using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkableChecker : MonoBehaviour
{
    public bool isWalkable = true;
    Transform _transform;

    private void Start()
    {
        _transform = transform;
    }

    private void Update()
    {
        if (Physics.Raycast(_transform.position, Vector3.up * - 1, out RaycastHit hit, 5f))
        {
            isWalkable = hit.transform.TryGetComponent(out Walkable _);
        }
    }
}
