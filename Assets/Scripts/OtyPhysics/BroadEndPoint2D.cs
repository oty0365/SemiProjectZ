using System;
using UnityEngine;

public struct BroadEndPoint2D:IComparable<BroadEndPoint2D>
{
    public int id;
    public float value;
    public bool isStart;
    
    public int CompareTo(BroadEndPoint2D other)
    {
        if (value < other.value) return -1;
        if (value > other.value) return 1;
        
        if (isStart != other.isStart)
            return isStart ? -1 : 1;

        return 0;
    }
}
