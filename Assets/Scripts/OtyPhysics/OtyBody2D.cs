using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum OtyBodyType
{
    Static,
    Dynamic
}
[RequireComponent(typeof(BoxCollider2D),typeof(Rigidbody2D))]
public class OtyBody2D : MonoBehaviour
{
    [Header("Body Settings")]
    [SerializeField] private OtyBodyType bodyType;
    [SerializeField] private Vector2 velocity;
    [SerializeField, Range(0f, 1f)] private float mass;
    public event Action<OtyBodyType> OnBodyTypeChange;

    public OtyBodyType BodyType
    {
        get => bodyType;
        set
        {
            if (bodyType == value) return;
            bodyType = value;
            OnBodyTypeChange?.Invoke(bodyType);
        }
    }
    public Vector2 Velocity { get => velocity; set => velocity = value; }
    public float Mass { get => mass; set => mass = value; }
    
    private BoxCollider2D _boxCollider;
    private int _cachedID;
    private OtyCollider2DData _dataCache;
    
    private void Start()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
        _cachedID = gameObject.GetInstanceID();
        UpdateDataCache();
        ColliderDataStorage.Store(_cachedID, _dataCache);
        GameObjectStorage.Store(_cachedID, gameObject);
    }

    private void Update()
    {
        if (bodyType == OtyBodyType.Static)
        {
            velocity = Vector2.zero;
        }
        else
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
        }

        if (!HasChanged()) return;
        UpdateDataCache();
        ColliderDataStorage.Store(_cachedID, _dataCache);
    }

    private bool HasChanged()
    {
        if ((Vector2)transform.position != (Vector2)_dataCache.position ||
            !Mathf.Approximately(transform.eulerAngles.z, _dataCache.rotation) ||
            (Vector2)transform.localScale != (Vector2)_dataCache.scale ||
            velocity != (Vector2)_dataCache.velocity ||
            !Mathf.Approximately(mass, _dataCache.mass))
            return true;
        
        if (_boxCollider.offset != (Vector2)_dataCache.offset ||
            _boxCollider.size != (Vector2)_dataCache.size ||
            _boxCollider.isTrigger != _dataCache.isTrigger)
            return true;
        
        if (_boxCollider.excludeLayers != _dataCache.excludeLayers ||
            _boxCollider.includeLayers != _dataCache.includeLayers ||
            gameObject.layer != _dataCache.currentLayer)
            return true;

        return false;
    }

    private void UpdateDataCache()
    {
        _dataCache.id = _cachedID;
        _dataCache.position = (Vector2)transform.position;
        _dataCache.worldCenter = (Vector2)transform.TransformPoint(_boxCollider.offset);
        _dataCache.rotation = transform.eulerAngles.z;
        _dataCache.scale = (Vector2)transform.localScale;
        
        _dataCache.velocity = (bodyType == OtyBodyType.Static) ? Vector2.zero : velocity;
        _dataCache.mass = (bodyType == OtyBodyType.Static) ? 1f : mass;
        
        _dataCache.offset = _boxCollider.offset;
        _dataCache.size = _boxCollider.size;
        _dataCache.isTrigger = _boxCollider.isTrigger;
        _dataCache.halfRadius = CalculateHalfRadius();
        
        _dataCache.currentLayer = gameObject.layer;
        _dataCache.excludeLayers = _boxCollider.excludeLayers;
        _dataCache.includeLayers = _boxCollider.includeLayers;
    }

    private float CalculateHalfRadius()
    {
        var radVector = _boxCollider.size * gameObject.transform.localScale;
        return Mathf.Sqrt(radVector.x * radVector.x + radVector.y * radVector.y)*0.5f;
    }

    private void OnDestroy()
    {
        ColliderDataStorage.Remove(_cachedID);
        GameObjectStorage.Remove(_cachedID);
    }
}