using Unity.Mathematics;
using UnityEngine;

public struct OtyCollision2DData
{
    public int idA;
    public int idB;
    public float2 normal;
    public float depth;
    public float2 contactPoint;
}
