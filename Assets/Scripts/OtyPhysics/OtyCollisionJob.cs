using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct OtyCollisionJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<OtyCollider2DData> colliders;
    public NativeStream.Writer resultWriter;

    public void Execute(int index)
    {
        for (int j = index+1; j < colliders.Length; j++)
        {
            
        }
    }

    private bool BoardPhase(int index, int current)
    {
        //pre-order
        var currentCol = colliders[current];
        var indexCol = colliders[index];
        
        //layer check
        var aExcludingB = currentCol.excludeLayers & (1 << indexCol.currentLayer);
        var aIncludingB = currentCol.includeLayers & (1 << indexCol.currentLayer);
        var bExcludingA = indexCol.excludeLayers & (1 << currentCol.currentLayer);
        var bIncludingA = indexCol.includeLayers & (1 << currentCol.currentLayer);

        if (aExcludingB != 0 || bExcludingA != 0)
        {
            return false;
        }
        if (aIncludingB == 0 || bIncludingA == 0)
        {
            return false;
        }
        
        //circle collision
        var dist2V = indexCol.worldCenter - currentCol.worldCenter;
        var dist2 = dist2V.x*dist2V.x + dist2V.y*dist2V.y;
        var rad2 = (indexCol.halfRadius + currentCol.halfRadius)*(indexCol.halfRadius + currentCol.halfRadius);

        return dist2 < rad2;
    }
}