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
    private NativeList<int2> _collisionPairs;

    private void Awake()
    {
        _colliderDataArray = new NativeArray<OtyCollider2DData>(maxColliderCount, Allocator.Persistent);
        _collisionDataArray = new NativeArray<OtyCollision2DData>(maxColliderCount, Allocator.Persistent);
        _collisionPairs = new NativeList<int2>(maxColliderCount * 2, Allocator.Persistent); // ✅ 초기화
    }

    private void Update()
    {
        ColliderDataStorage.FillNativeArray(ref _colliderDataArray, out int actualCount);
        if (actualCount <= 1) return;
        
        int endPointCount = actualCount * 2;
        
        var endPoints = new NativeArray<BroadEndPoint2D>(endPointCount, Allocator.TempJob);
        var broadPhaseStream = new NativeStream(endPointCount, Allocator.TempJob);
        
        try
        {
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
            
            var broadPhaseJob = new OtyBroadPhaseJob
            {
                broadEndPoints = endPoints, 
                sourceColliders = _colliderDataArray,
                resultWriter = broadPhaseStream.AsWriter() 
            };
            
            var jobHandle = broadPhaseJob.Schedule(endPointCount, maxJobSlots);
            jobHandle.Complete();
            
            _collisionPairs.Clear();
            var reader = broadPhaseStream.AsReader();
            
            for (int i = 0; i < reader.ForEachCount; i++)
            {
                int countInLane = reader.BeginForEachIndex(i);
                for (int j = 0; j < countInLane; j++)
                {
                    _collisionPairs.Add(reader.Read<int2>());
                }
                reader.EndForEachIndex();
            }
            
            if (_collisionPairs.Length > 0)
            {
                Debug.Log($"발견된 실제 충돌 후보 쌍: {_collisionPairs.Length}");
            }
        }
        finally
        {
            if (broadPhaseStream.IsCreated)
                broadPhaseStream.Dispose();
        }
        
    }

    private void OnDestroy()
    {
        if (_colliderDataArray.IsCreated) 
            _colliderDataArray.Dispose();
        
        if (_collisionDataArray.IsCreated) 
            _collisionDataArray.Dispose();
        
        if (_collisionPairs.IsCreated) 
            _collisionPairs.Dispose();
    }
}