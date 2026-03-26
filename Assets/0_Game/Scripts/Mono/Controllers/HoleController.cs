using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Mathematics;
using Unity.Entities;
using System;

public class HoleController : MonoBehaviour
{
    //[SerializeField] private SpriteRenderer _circleSprite;
    [SerializeField] private LineRenderer _lineRenderer;
    //[SerializeField] private SphereCollider _collector;
    [SerializeField] private Transform _coreHole;
    [SerializeField] private WalkableChecker _walkableChecker;

    public WalkableChecker walkableChecker => _walkableChecker;

    
    //public LineRenderer lr => _lineRenderer;
    public Color currentColor { get; private set; }

    public Transform holeTransform { get; private set; }
    public PolygonCollider2D holeCollider { get; private set; }
    public Transform holeColliderTransform { get; private set; }
    public float radius { get; private set; }
    public int index { get; set; } = -1;

    public bool isOrigin => false;

    private Bounds holeBounds;

    private void Awake()
    {
        holeTransform = transform;
    }

    private void Start()
    {
        holeBounds = _coreHole.GetComponent<Renderer>().bounds;
    }

    private void Update()
    {
        radius = holeBounds.size.x;
    }

    public void ChangeColor(Color color)
    {
        currentColor = color;

        //_circleSprite.color = currentColor;
    }

    public void SetCollider(PolygonCollider2D collider)
    {
        holeCollider = collider;
        holeColliderTransform = holeCollider.transform;
    }

    private void OnDisable()
    {
        ChangeColor(HoleManager.Instance.holeInitialColor);
    }

    public void DrawLine(Vector3 from, Vector3 to)
    {
        _lineRenderer.positionCount = 2;
        _lineRenderer.SetPosition(0, from);
        _lineRenderer.SetPosition(1, to);
    }
}
