using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CoinGizmo : MonoBehaviour
{
#if UNITY_EDITOR
    public float radius = 1f;
    public float radiusOffset = 1;
    public int pointCountPerCircle;
    public int count;
    public GameObject coinPrefab;
    private void OnDrawGizmos()
    {
        Draw(count, Color.red, radius);
    }
    private void Draw(float pointCount, Color gizmoColor, float radius)
    {
        float angle = 360f / pointCount;
        for (int i = 0; i < (int)pointCount; i++)
        {
            Gizmos.color = gizmoColor;
            float x = Mathf.Sin(i * angle * Mathf.Deg2Rad) * radius;
            float z = Mathf.Cos(i * angle * Mathf.Deg2Rad) * radius;
            Vector3 center = new Vector3(x, 1f, z);
            Gizmos.DrawLine(center, center - Vector3.up);
        }
        Handles.DrawWireArc(Vector3.zero, Vector3.up, new Vector3(Mathf.Sin(pointCount - 1 * angle * Mathf.Deg2Rad) * radius, 0f, Mathf.Cos(pointCount - 1 * angle * Mathf.Deg2Rad) * radius), 360f, radius);
    }
    private void Place(float pointCount, float radius)
    {
        float angle = 360f / count;
        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Sin(i * angle * Mathf.Deg2Rad) * radius;
            float z = Mathf.Cos(i * angle * Mathf.Deg2Rad) * radius;
            Vector3 center = new Vector3(x, 0f, z);
            Instantiate(coinPrefab, center, Quaternion.identity, transform);
        }
    }

    public void PlaceAll()
    {
        Place(count, radius);
    }
#endif
}