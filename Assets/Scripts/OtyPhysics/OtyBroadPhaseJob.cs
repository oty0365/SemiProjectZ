using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct OtyBroadPhaseJob : IJobParallelFor
{
    [ReadOnly] 
    [DeallocateOnJobCompletion] 
    public NativeArray<BroadEndPoint2D> broadEndPoints;
    [ReadOnly] 
    public NativeArray<OtyCollider2DData> sourceColliders;
    public NativeStream.Writer resultWriter;

    public void Execute(int index)
    {
        var currentEP = broadEndPoints[index];
        
        if (!currentEP.isStart) return;
        
        resultWriter.BeginForEachIndex(index);
        
        var pivotData = sourceColliders[currentEP.id];
        
        float pivotMaxX = pivotData.worldCenter.x + pivotData.halfRadius;
        
        float pivotMinY = pivotData.worldCenter.y - pivotData.halfRadius;
        float pivotMaxY = pivotData.worldCenter.y + pivotData.halfRadius;
        
        for (int j = index + 1; j < broadEndPoints.Length; j++)
        {
            var targetEP = broadEndPoints[j];
            if (targetEP.value > pivotMaxX) break;
            
            if (targetEP.isStart)
            {
                var targetData = sourceColliders[targetEP.id];
                float targetMinY = targetData.worldCenter.y - targetData.halfRadius;
                float targetMaxY = targetData.worldCenter.y + targetData.halfRadius;

                if (pivotMinY <= targetMaxY && targetMinY <= pivotMaxY)
                { 
                    resultWriter.Write(new int2(currentEP.id, targetEP.id));
                }
            }
        }
        
        resultWriter.EndForEachIndex();
    }
}