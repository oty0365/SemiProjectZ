/*#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(OtyCollider2D))]
public class OtyColliderEditor : Editor
{
    private void OnSceneGUI()
    {
        OtyCollider2D col = (OtyCollider2D)target;
        Undo.RecordObject(col, "Modify OtyCollider");
        
        Matrix4x4 mat = col.transform.localToWorldMatrix;
        
        Handles.color = new Color(0, 1, 0, 0.2f);
        float newRotation = Handles.Disc(Quaternion.Euler(0, 0, col.rotation), 
            col.transform.position + (Vector3)col.offset, 
            col.transform.forward, 1f, false, 0).eulerAngles.z;
        
        if (GUI.changed) col.rotation = newRotation;
        
        float rad = col.rotation * Mathf.Deg2Rad;
        Vector2 rightDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        Vector2 upDir = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));

        Vector2 center = (Vector2)col.transform.position + col.offset;
        
        DrawSizeHandle(col, center, upDir, ref col.height.x);    
        DrawSizeHandle(col, center, -upDir, ref col.height.y);  
        DrawSizeHandle(col, center, rightDir, ref col.width.x);  
        DrawSizeHandle(col, center, -rightDir, ref col.width.y);

        if (GUI.changed)
        {
            EditorUtility.SetDirty(col);
        }
    }

    private void DrawSizeHandle(OtyCollider2D col, Vector2 center, Vector2 dir, ref float dimension)
    {
        Vector2 handlePos = center + dir * dimension;
        EditorGUI.BeginChangeCheck();
        Vector2 newPos = Handles.FreeMoveHandle(
            handlePos,           
            0.1f,               
            Vector3.zero,         
            Handles.DotHandleCap    
        );
        
        if (EditorGUI.EndChangeCheck())
        {
            dimension = Vector2.Dot(newPos - center, dir);
        }
    }
}
#endif*/