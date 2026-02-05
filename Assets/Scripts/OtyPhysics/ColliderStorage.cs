using System.Collections.Generic;
using UnityEngine;
using Unity.Collections;

public static class ColliderDataStorage
{
    private static List<OtyCollider2DData> _dataList = new(1000);
    private static Dictionary<int, int> _idToIndex = new();

    public static void Store(int id, OtyCollider2DData colliderData)
    {
        if (_idToIndex.TryGetValue(id, out int index))
        {
            _dataList[index] = colliderData;
        }
        else
        {
            _idToIndex[id] = _dataList.Count;
            _dataList.Add(colliderData);
        }
    }

    public static void Remove(int id)
    {
        if (_idToIndex.TryGetValue(id, out int index))
        {
            int lastIndex = _dataList.Count - 1;
            
            if (index < lastIndex)
            {
                OtyCollider2DData lastData = _dataList[lastIndex];
                _dataList[index] = lastData;
                _idToIndex[lastData.id] = index;
            }

            _dataList.RemoveAt(lastIndex);
            _idToIndex.Remove(id);
        }
    }

    public static void FillNativeArray(ref NativeArray<OtyCollider2DData> targetArray, out int actualCount)
    {
        actualCount = _dataList.Count;
        if (actualCount == 0) return;
        
        int countToCopy = Mathf.Min(actualCount, targetArray.Length);
        
        for (int i = 0; i < countToCopy; i++)
        {
            targetArray[i] = _dataList[i];
        }
    }

    public static void Clear()
    {
        _dataList.Clear();
        _idToIndex.Clear();
    }
}