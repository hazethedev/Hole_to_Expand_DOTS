using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RenderQueueScript : MonoBehaviour
{
    [SerializeField] private Material[] materials;
    [SerializeField] private int _renderQueue;

    void Start()
    {
        foreach (Material m in materials)
            m.renderQueue = _renderQueue;

        Destroy(this);
    }
}
