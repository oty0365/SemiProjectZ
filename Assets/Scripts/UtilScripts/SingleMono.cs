using UnityEngine;

public class SingleMono<T>:MonoBehaviour where T:class
{
    public static T Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        Initialize();
    }

    protected virtual void Initialize()
    {
    }
}
