using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

public class HoleManager : Singleton<HoleManager>
{
    [Header("Hole Settings")]
    public LayerMask layerMask;
    public int holeSize;
    public float radius;
    public float ratationSpeed = 10f;
    private List<HoleController> _holes;
    public List<HoleController> holes => _holes;

    [Header("Mesh Settings")]
    [SerializeField] private PolygonCollider2D _ground2DCollider;
    [SerializeField] private MeshCollider _generatedMeshCollider;
    [SerializeField] private float _holeInitialScale;
    [SerializeField] private MeshCollider _groundCollider;
    [SerializeField] private Transform _holesCenter;

    Mesh _generatedMesh;
    Sequence _holeSequence;
    public Mesh generatedMesh => _generatedMesh;

    private Transform _transform;
    private int _rotationDir = 1;
    private float angularVelocity;

    public Color holeInitialColor { get; private set; }

    public int currentHoleIndex { get; private set; } = 0;
    public Transform holesCenter => _holesCenter;
    public bool canRotate = true;
    public HoleController currentHole => _holes[currentHoleIndex];

    [SerializeField] private InGameEventChannel _inGameEventChannel;

    private EntityManager _em;
    private EndSimulationEntityCommandBufferSystem _endSimulationEntityCommandBufferSystem;
    private EntityQuery _holeTriggerEntityQuery;

    private float3 _currentHoleTriggerScale;

    protected override void Awake()
    {
        base.Awake();

        _inGameEventChannel.MouseDownEvent += OnMouseDownCustom;
        _inGameEventChannel.CollectibleCollectedEvent += OnCollectibleCollected;

        _transform = transform;
        angularVelocity = ratationSpeed / radius;
    }

    private void Start()
    {
        //enabled = false;
        InitializeHoles();
        HandleMeshCollider();
        Raycast();

        StartCoroutine(HandleHoleTriggers());
    }

    IEnumerator HandleHoleTriggers()
    {
        yield return Utils.GetWaitForSeconds(.5f);

        _endSimulationEntityCommandBufferSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
        _em = World.DefaultGameObjectInjectionWorld.EntityManager;
        _holeTriggerEntityQuery = _em.CreateEntityQuery(ComponentType.ReadOnly<HoleTriggerComponentData>());

        HandleHoleTriggersUnsafe();
    }

    private void HandleHoleTriggersUnsafe()
    {
        NativeArray<Entity> holeTriggerEntityArray = _holeTriggerEntityQuery.ToEntityArray(Allocator.Temp);
        Unity.Physics.PhysicsCollider collider = _em.GetComponentData<Unity.Physics.PhysicsCollider>(holeTriggerEntityArray[0]);

        float3 size;

        unsafe
        {
            Unity.Physics.BoxCollider* colliderPtr = (Unity.Physics.BoxCollider*)collider.ColliderPtr;
            size = colliderPtr->Size;
            _currentHoleTriggerScale = _holes[0].holeTransform.TransformVector(size);
        }

        holeTriggerEntityArray.Dispose();

    }

    private void OnDestroy()
    {
        _inGameEventChannel.MouseDownEvent -= OnMouseDownCustom;
        _inGameEventChannel.CollectibleCollectedEvent -= OnCollectibleCollected;
    }

    public bool allowed = false;
    private void Update()
    {
        if (allowed)
        {
            if (canRotate)
            {
                _transform.Rotate(angularVelocity * _rotationDir * Time.deltaTime * Vector3.up);

                Raycast();
            }
        }
    }

    private void FixedUpdate()
    {
        HandleMeshCollider();
    }

    private void OnMouseDownCustom()
    {
        if (_holes[GetNextIndex()].walkableChecker.isWalkable)
        {
            NextHole();
        }
    }

    private void OnCollectibleCollected(CollectibleCollectedEventArgs eventArgs) => ScaleByValue();

    private void MakeHole2D(HoleController hole, int index)
    {
        Vector2[] pointPositions = hole.holeCollider.GetPath(0);

        for (int i = 0; i < pointPositions.Length; i++)
        {
            pointPositions[i] = hole.holeColliderTransform.TransformPoint(pointPositions[i]);
        }

        _ground2DCollider.pathCount = _holes.Count + 1;
        _ground2DCollider.SetPath(index + 1, pointPositions);
    }

    private void Make3DMeshCollider()
    {
        if (_generatedMesh != null) Destroy(_generatedMesh);
        _generatedMesh = _ground2DCollider.CreateMesh(true, true);
        _generatedMeshCollider.sharedMesh = _generatedMesh;
    }

    private void NextHole()
    {
        int nextIndex = GetNextIndex();

        currentHole.ChangeColor(holeInitialColor);
        currentHoleIndex = nextIndex;
        _rotationDir *= -1;
        currentHole.ChangeColor(Color.green);
        _holes[nextIndex].ChangeColor(Color.yellow);

        SuperPivot.API.SetPivotPosition(_transform, currentHole.holeTransform.position);
    }

    private void HandleMeshCollider()
    {
        for (int i = 0; i < _holes.Count; i++)
        {
            HoleController hole = _holes[i];

            hole.holeCollider.transform.position = new Vector2(hole.holeTransform.position.x, hole.holeTransform.position.z);
            hole.holeCollider.transform.localScale = hole.holeTransform.localScale * _holeInitialScale;
            MakeHole2D(hole, i);
        }
        Make3DMeshCollider();
    }

    private void InitializeHoles()
    {
        _holes = new List<HoleController>();

        for (int i = 0; i < holeSize; i++)
        {
            HoleController hole = ObjectPooler.Instance
                .SpawnFromPool("hole", Vector3.zero, Quaternion.identity, false)
                .GetComponent<HoleController>();
            PolygonCollider2D collider = ObjectPooler.Instance
                .SpawnFromPool("holeCollider", Vector3.zero, Quaternion.identity, false)
                .GetComponent<PolygonCollider2D>();

            hole.holeTransform.localPosition = EvaluatePoint(i);
            hole.SetCollider(collider);
            hole.index = i;

            hole.ChangeColor(Color.red);
            _holes.Add(hole);

            hole.gameObject.SetActive(true);
            collider.gameObject.SetActive(true);
        }

        currentHoleScale = currentHole.holeTransform.localScale;
        holeInitialColor = currentHole.currentColor;
        currentHole.ChangeColor(Color.green);
        _holes[GetNextIndex()].ChangeColor(Color.yellow);

        SuperPivot.API.SetPivotPosition(_transform, currentHole.holeTransform.position);
    }

    Vector3 EvaluatePoint(int index)
    {
        float angle = index * Mathf.PI * 2 / holeSize;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        Vector3 position = new Vector3(x, 0f, z);

        return position;
    }

    private int GetNextIndex()
    {
        int currentIndex = currentHoleIndex;

        if (currentIndex == _holes.Count - 1) currentIndex = 0;
        else currentIndex++;

        return currentIndex;
    }

    private Vector3 currentHoleScale;
    public void ScaleByValue(float ratio = .005f)
    {
        Vector3 scaleToAdd = Vector3.one * ratio;
        currentHoleScale += scaleToAdd;
        Utils.KillTweenIfActive(ref _holeSequence);

        float duration = 1f;
        _holeSequence = DOTween.Sequence();

        _holes.ForEach(hole => _holeSequence.Join(hole.holeTransform.DOScale(currentHoleScale, duration)));

        EntityCommandBuffer ECB = _endSimulationEntityCommandBufferSystem.CreateCommandBuffer();
        NativeArray<Entity> holeTriggerEntityArray = _holeTriggerEntityQuery.ToEntityArray(Allocator.Temp);

        //_currentHoleTriggerScale += (float3)scaleToAdd;
        _currentHoleTriggerScale += new float3(1f) * ratio;

        for (int i = 0; i < holeTriggerEntityArray.Length; i++)
        {
            Entity holeTriggerEntity = holeTriggerEntityArray[i];
            ECB.SetComponent(holeTriggerEntity, new HoleTriggerColliderComponentData { size = _currentHoleTriggerScale });
        }

        ChangeRadius(radius + scaleToAdd.x);

        holeTriggerEntityArray.Dispose();
    }

    public void AddHole()
    {
        holeSize++;

        for (int i = 0; i < _holes.Count; i++)
        {
            HoleController hole = _holes[i];
            hole.holeTransform.localPosition = EvaluatePoint(i) + _holesCenter.localPosition;
        }

        HoleController holeToAdd = ObjectPooler.Instance.SpawnFromPool("hole", Vector3.zero, Quaternion.identity, false).GetComponent<HoleController>();
        PolygonCollider2D colliderToAdd = ObjectPooler.Instance.SpawnFromPool("holeCollider", Vector3.zero, Quaternion.identity, false).GetComponent<PolygonCollider2D>();

        holeToAdd.holeTransform.localPosition = EvaluatePoint(_holes.Count) + _holesCenter.localPosition;
        holeToAdd.SetCollider(colliderToAdd);
        holeToAdd.index = _holes.Count;

        holeToAdd.ChangeColor(Color.red);
        _holes.Add(holeToAdd);
        holeToAdd.gameObject.SetActive(true);
        colliderToAdd.gameObject.SetActive(true);
    }

    public void ChangeRadius(float value)
    {
        radius = value;
        angularVelocity = ratationSpeed / radius;

        for (int i = 0; i < _holes.Count; i++)
        {
            HoleController hole = _holes[i];
            hole.holeTransform.localPosition = EvaluatePoint(i) + _holesCenter.localPosition;
        }
    }

    private float rayDistance = 50f;
    private void Raycast()
    {
        foreach (HoleController hole in _holes)
        {
            if (Physics.Raycast(_holesCenter.position, (hole.holeTransform.position - _holesCenter.position).normalized, out RaycastHit hit, rayDistance, layerMask))
            {
                hole.DrawLine(hit.point, _holesCenter.position);
            }
        }
    }
    
}