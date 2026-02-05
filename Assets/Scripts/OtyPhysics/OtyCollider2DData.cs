using Unity.Mathematics;
public struct OtyCollider2DData
{
    public int id;
    public float2 position;
    public float2 worldCenter;
    public float rotation;
    public float2 scale;
    public bool isTrigger;
    
    public float2 offset;
    public float2 size;
    public float halfRadius;

    public int currentLayer;
    public int excludeLayers;
    public int includeLayers;
    
    public float2 velocity;
    public float mass;

}
