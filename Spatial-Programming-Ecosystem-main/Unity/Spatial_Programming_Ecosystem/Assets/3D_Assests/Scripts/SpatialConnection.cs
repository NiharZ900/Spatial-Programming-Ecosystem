using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class SpatialConnection : MonoBehaviour
{
    [Header("Connection Settings")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Visual Settings")]
    public float lineWidth = 0.08f;
    public Color lineColor = Color.cyan;
    public float connectionY = 0.10f;
    public float endpointExtension = 0f;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
            lineRenderer.material = new Material(shader);

        lineRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        lineRenderer.receiveShadows = false;
        lineRenderer.enabled = false;
    }

    private void LateUpdate()
    {
        if (startPoint == null || endPoint == null)
        {
            lineRenderer.enabled = false;
            return;
        }

        Collider[] startColliders = GetValidColliders(startPoint);
        Collider[] endColliders = GetValidColliders(endPoint);

        if (startColliders.Length == 0 ||
            endColliders.Length == 0)
        {
            lineRenderer.enabled = false;
            return;
        }

        Bounds startBounds = GetCombinedBounds(startColliders);
        Bounds endBounds = GetCombinedBounds(endColliders);

        Vector3 direction = endBounds.center - startBounds.center;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        direction.Normalize();

        Vector3 start = GetSurfacePoint(
            startColliders,
            startBounds.center,
            direction
        );

        Vector3 end = GetSurfacePoint(
            endColliders,
            endBounds.center,
            -direction
        );

        start.y = connectionY;
        end.y = connectionY;

        start += direction * endpointExtension;
        end -= direction * endpointExtension;

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        lineRenderer.enabled = true;
    }

    private Collider[] GetValidColliders(Transform target)
    {
        Collider[] all =
            target.GetComponentsInChildren<Collider>();

        List<Collider> valid = new List<Collider>();

        foreach (Collider col in all)
        {
            if (col != null && col.enabled && !col.isTrigger)
                valid.Add(col);
        }

        return valid.ToArray();
    }

    private Bounds GetCombinedBounds(Collider[] colliders)
    {
        Bounds bounds = colliders[0].bounds;

        for (int i = 1; i < colliders.Length; i++)
        {
            bounds.Encapsulate(colliders[i].bounds);
        }

        return bounds;
    }

    private Vector3 GetSurfacePoint(
        Collider[] colliders,
        Vector3 center,
        Vector3 direction)
    {
        // Keep the ray at the actual connection height.
        Vector3 rayOrigin = center + direction * 1000f;
        rayOrigin.y = connectionY;

        Ray ray = new Ray(rayOrigin, -direction);

        float closestDistance = float.PositiveInfinity;

        Vector3 surfacePoint = center;
        bool foundHit = false;

        foreach (Collider col in colliders)
        {
            if (col.Raycast(ray, out RaycastHit hit, 2000f))
            {
                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    surfacePoint = hit.point;
                    foundHit = true;
                }
            }
        }

        if (foundHit)
            return surfacePoint;

        // Fallback if the horizontal ray misses the mesh.
        Vector3 fallback = center + direction * 1000f;

        foreach (Collider col in colliders)
        {
            Vector3 candidate = col.bounds.ClosestPoint(fallback);

            float distance = Vector3.Distance(candidate, center);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                surfacePoint = candidate;
            }
        }

        return surfacePoint;
    }

    public void Connect(Transform start, Transform end)
    {
        startPoint = start;
        endPoint = end;

        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.enabled = true;
    }

    public void Disconnect()
    {
        startPoint = null;
        endPoint = null;

        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }
}