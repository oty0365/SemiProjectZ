/*using System;
using UnityEngine;


public class OtyCollider2D : MonoBehaviour
{
    public Vector2 offset;
    public Vector2 width;
    public Vector2 height;
    public float rotation;
    public bool isTrigger;

    private int _cashedID;
    private Vector2 _cashedVelocity;
    private float _cashedMass;
    private OtyBody2D _otyBody2D;
    private OtyCollider2DData _dataCache;

    private void Start()
    {
        _cashedID = gameObject.GetInstanceID();
        _otyBody2D = GetComponent<OtyBody2D>();
        UpdateBody();
        var data = new OtyCollider2DData()
        {
            id = _cashedID,
            height = height,
            width = width,
            rotation = rotation,
            isTrigger = isTrigger,
            position = (Vector2)transform.position,
            offset =  offset,
            scale = (Vector2)transform.localScale,
            velocity = _cashedVelocity,
            mass = _cashedMass,
        };
        _dataCache = data;
        ColliderDataStorage.Store(_cashedID,_dataCache);
        GameObjectStorage.Store(_cashedID,gameObject);
    }
    
    private void Update()
    {
        UpdateBody();
        if (!HasChanged()) return;
        UpdateDataCache();
        ColliderDataStorage.Store(_cashedID, _dataCache);
    }
    
    private bool HasChanged()
    {
        return (Vector2)transform.position != (Vector2)_dataCache.position ||
               !Mathf.Approximately(transform.eulerAngles.z, _dataCache.rotation) ||
               width != (Vector2)_dataCache.width ||
               height != (Vector2)_dataCache.height ||
               _cashedVelocity != (Vector2)_dataCache.velocity ||
               isTrigger != _dataCache.isTrigger ||
               !Mathf.Approximately(_cashedMass, _dataCache.mass)||
               (Vector2)transform.localScale != (Vector2)_dataCache.scale ||
               offset != (Vector2)_dataCache.offset;
    }
    
    private void UpdateDataCache()
    {
        _dataCache.position = (Vector2)transform.position;
        _dataCache.rotation = transform.eulerAngles.z + rotation;
        _dataCache.width = width;
        _dataCache.height = height;
        _dataCache.velocity = _cashedVelocity;
        _dataCache.mass = _cashedMass;
        _dataCache.isTrigger = isTrigger;
        _dataCache.offset = offset;
        _dataCache.scale = (Vector2)transform.localScale;
    }

    private void UpdateBody()
    {
        if (_otyBody2D == null) return;
        if (_otyBody2D.BodyType == OtyBodyType.Static)
        {
            _cashedVelocity = Vector2.zero;
            _cashedMass = 1f;
        }
        else
        {
            _cashedVelocity = _otyBody2D.Velocity;
            _cashedMass = _otyBody2D.Mass;
        }
    }

    private void OnDestroy()
    {
        ColliderDataStorage.Remove(_cashedID);
        GameObjectStorage.Remove(_cashedID);
    }
    
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector2 origin = (Vector2)transform.position + offset;
        float rad = transform.eulerAngles.z+rotation * Mathf.Deg2Rad;
        
        Vector2 rightDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        Vector2 upDir = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));
        
        Vector2 lineRight = rightDir * width.x*transform.localScale.x;
        Vector2 lineLeft  = rightDir * -width.y*transform.localScale.x; 
        Vector2 lineUp    = upDir * height.x*transform.localScale.y;
        Vector2 lineDown  = upDir * -height.y*transform.localScale.y;   
        
        Vector2 edge1 = origin + lineLeft + lineUp;    
        Vector2 edge2 = origin + lineRight + lineUp;   
        Vector2 edge3 = origin + lineLeft + lineDown;  
        Vector2 edge4 = origin + lineRight + lineDown; 
        
        Debug.DrawLine(edge1, edge2, Color.green);
        Debug.DrawLine(edge2, edge4, Color.green);
        Debug.DrawLine(edge4, edge3, Color.green);
        Debug.DrawLine(edge3, edge1, Color.green);
    }
    #endif
}
*/
