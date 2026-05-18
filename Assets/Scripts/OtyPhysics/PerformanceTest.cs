using UnityEngine;

public class PerformanceTest : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int gridSize = 10;
    [SerializeField] private float cellSize = 5f;
    [SerializeField] private Vector2 gridOffset = Vector2.zero;
    
    [Header("Randomization")]
    [SerializeField] private bool randomizePositionInCell = true;
    [SerializeField] private float positionRandomness = 0.4f;
    [SerializeField] private bool randomizeRotation = false;
    [SerializeField] private bool randomizeScale = false;
    [SerializeField] private Vector2 scaleRange = new Vector2(0.8f, 1.2f);
    
    private GameObject _spawnedParent;

    [ContextMenu("Spawn 100 Objects (10x10)")]
    public void SpawnObjects()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogError("Prefab to spawn is not assigned!");
            return;
        }
        
        ClearSpawnedObjects();
        
        _spawnedParent = new GameObject("SpawnedObjects");
        
        int totalObjects = gridSize * gridSize;
        int spawnedCount = 0;
        
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                float baseX = (x - gridSize / 2f) * cellSize + gridOffset.x;
                float baseY = (y - gridSize / 2f) * cellSize + gridOffset.y;
                
                float finalX = baseX;
                float finalY = baseY;
                
                if (randomizePositionInCell)
                {
                    float randomRange = cellSize * positionRandomness;
                    finalX += Random.Range(-randomRange, randomRange);
                    finalY += Random.Range(-randomRange, randomRange);
                }
                
                Vector3 spawnPosition = new Vector3(finalX, finalY, 0);
                Quaternion spawnRotation = Quaternion.identity;
                if (randomizeRotation)
                {
                    spawnRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
                }
                GameObject spawnedObject = Instantiate(prefabToSpawn, spawnPosition, spawnRotation, _spawnedParent.transform);
                if (randomizeScale)
                {
                    float randomScale = Random.Range(scaleRange.x, scaleRange.y);
                    spawnedObject.transform.localScale = Vector3.one * randomScale;
                }
                
                spawnedCount++;
            }
        }
        
        Debug.Log($"Spawned {spawnedCount} objects in {gridSize}x{gridSize} grid");
    }
    
    [ContextMenu("Clear Spawned Objects")]
    public void ClearSpawnedObjects()
    {
        if (_spawnedParent != null)
        {
            if (Application.isPlaying)
            {
                Destroy(_spawnedParent);
            }
            else
            {
                DestroyImmediate(_spawnedParent);
            }
            _spawnedParent = null;
        }
        
        GameObject existingParent = GameObject.Find("SpawnedObjects");
        if (existingParent != null)
        {
            if (Application.isPlaying)
            {
                Destroy(existingParent);
            }
            else
            {
                DestroyImmediate(existingParent);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (gridSize <= 0 || cellSize <= 0) return;
        
        Gizmos.color = Color.cyan;
        
        for (int x = 0; x <= gridSize; x++)
        {
            float xPos = (x - gridSize / 2f) * cellSize + gridOffset.x;
            float yStart = (-gridSize / 2f) * cellSize + gridOffset.y;
            float yEnd = (gridSize / 2f) * cellSize + gridOffset.y;
            
            Gizmos.DrawLine(
                new Vector3(xPos, yStart, 0),
                new Vector3(xPos, yEnd, 0)
            );
        }
        
        for (int y = 0; y <= gridSize; y++)
        {
            float yPos = (y - gridSize / 2f) * cellSize + gridOffset.y;
            float xStart = (-gridSize / 2f) * cellSize + gridOffset.x;
            float xEnd = (gridSize / 2f) * cellSize + gridOffset.x;
            
            Gizmos.DrawLine(
                new Vector3(xStart, yPos, 0),
                new Vector3(xEnd, yPos, 0)
            );
        }
    }
}