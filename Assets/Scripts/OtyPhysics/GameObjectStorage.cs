using System.Collections.Generic;
using UnityEngine;

public static class GameObjectStorage
{
    private static Dictionary<int, GameObject> storage = new();

    public static void Store(int id, GameObject gameObject)
    {
        storage[id] = gameObject;
    }

    public static GameObject Get(int id)
    {
        if (storage.ContainsKey(id))
        {
            return storage[id];
        }

        return null;
    }

    public static void Remove(int id)
    {
        if (storage.ContainsKey(id))
        {
            storage.Remove(id);
        }
    }
    
    public static void Clear()
    {
        storage.Clear();
    }
}
