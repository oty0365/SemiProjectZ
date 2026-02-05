using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[DefaultExecutionOrder(100)]
public class Oty2DPhysicsManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int maxColliderCount = 1000;

    [SerializeField] private int maxJobSlots = 4;
    
    private NativeArray<OtyCollider2DData> _colliderDataArray;
    private NativeArray<OtyCollision2DData> _collisionDataArray;
    private NativeStream _broadPhaseStream;

    private JobHandle _physicsJobHandle;

    private void Awake()
    {
        _colliderDataArray = new NativeArray<OtyCollider2DData>(maxColliderCount, Allocator.Persistent);
        _collisionDataArray = new NativeArray<OtyCollision2DData>(maxColliderCount, Allocator.Persistent);
    }

    private void Update()
    {
        if (_broadPhaseStream.IsCreated) 
        {
            _broadPhaseStream.Dispose();
        }

        ColliderDataStorage.FillNativeArray(ref _colliderDataArray, out int actualCount);
        if (actualCount <= 1) return;
        
        int endPointCount = actualCount * 2;
        var endPoints = new NativeArray<BroadEndPoint2D>(endPointCount, Allocator.TempJob);

        for (int i = 0; i < actualCount; i++)
        {
            var data = _colliderDataArray[i];
            endPoints[i * 2] = new BroadEndPoint2D { 
                id = i, 
                value = data.worldCenter.x - data.halfRadius, 
                isStart = true 
            };
            endPoints[i * 2 + 1] = new BroadEndPoint2D { 
                id = i, 
                value = data.worldCenter.x + data.halfRadius, 
                isStart = false 
            };
        }
        
        endPoints.Sort();
        
        _broadPhaseStream = new NativeStream(endPointCount, Allocator.TempJob);

        var broadPhaseJob = new OtyBroadPhaseJob
        {
            broadEndPoints = endPoints, 
            sourceColliders = _colliderDataArray,
            resultWriter = _broadPhaseStream.AsWriter() 
        };
        
        _physicsJobHandle = broadPhaseJob.Schedule(endPointCount, maxJobSlots);
        _physicsJobHandle.Complete(); 
        
        var reader = _broadPhaseStream.AsReader();
        int totalPairs = 0;

        for (int i = 0; i < reader.ForEachCount; i++)
        {
            int countInLane = reader.BeginForEachIndex(i);
            totalPairs += countInLane;
            for (int j = 0; j < countInLane; j++)
            {
                reader.Read<int2>();
            }
            reader.EndForEachIndex();
        }

        /*if (totalPairs > 0)
        {
            Debug.Log($"발견된 실제 충돌 후보 쌍: {totalPairs}");
        }*/
    }

    private void LateUpdate()
    {
        //_physicsJobHandle.Complete();
    }

    private void OnDestroy()
    {
        if (_colliderDataArray.IsCreated) _colliderDataArray.Dispose();
        if (_collisionDataArray.IsCreated) _collisionDataArray.Dispose();
    }
}