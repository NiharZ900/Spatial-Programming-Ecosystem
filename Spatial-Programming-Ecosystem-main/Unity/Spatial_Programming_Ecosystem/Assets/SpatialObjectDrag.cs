using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class SpatialObjectDrag : MonoBehaviour
{
    [Header("Drag Settings")]
    [Range(0.05f, 1f)]
    public float horizontalSensitivity = 0.5f;

    [Range(0.05f, 1f)]
    public float depthSensitivity = 0.25f;

    [Header("Class Movement Settings")]
    [Range(0.1f, 1f)]
    public float classMovementMultiplier = 0.5f;

    private Camera mainCamera;
    private Transform draggedObject;
    private Plane dragPlane;
    private Vector3 previousHitPoint;

    private bool isDragging;
    private bool isMoveMode = false;

    public void ActivateMoveMode()
    {
        StopDragging();
        isMoveMode = true;

        Debug.Log("Move Mode Activated");
    }

    public void DeactivateMoveMode()
    {
        StopDragging();
        isMoveMode = false;

        Debug.Log("Move Mode Deactivated");
    }

    void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
            Debug.LogWarning("Main Camera not found.");
    }

    void Update()
    {
        if (Mouse.current == null || mainCamera == null)
            return;

        if (!isMoveMode)
        {
            StopDragging();
            return;
        }

        bool pointerOverUI =
            EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            StopDragging();
            return;
        }

        if (pointerOverUI)
        {
            if (isDragging)
                StopDragging();

            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StopDragging();
            StartDragging();
            return;
        }

        if (isDragging && Mouse.current.leftButton.isPressed)
        {
            DragObject();
        }
    }

    void StartDragging()
    {
        if (Mouse.current == null || mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        Transform root = hit.transform;

        while (root.parent != null &&
               root.parent.name != "SPATIAL_WORKSPACE")
        {
            root = root.parent;
        }

        if (root.GetComponent<SpatialObjectHighlight>() == null)
            return;

        draggedObject = root;

        dragPlane = new Plane(
            Vector3.up,
            draggedObject.position
        );

        if (!dragPlane.Raycast(ray, out float distance))
        {
            StopDragging();
            return;
        }

        previousHitPoint = ray.GetPoint(distance);
        isDragging = true;

        Debug.Log("Started dragging: " + draggedObject.name);
    }

    void DragObject()
    {
        if (draggedObject == null || Mouse.current == null)
        {
            StopDragging();
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (!dragPlane.Raycast(ray, out float distance))
            return;

        Vector3 currentHitPoint = ray.GetPoint(distance);

        Vector3 delta = currentHitPoint - previousHitPoint;

        float movementMultiplier = 1f;

        if (draggedObject.name.Contains("Class"))
            movementMultiplier = classMovementMultiplier;

        Vector3 movement = new Vector3(
            delta.x * horizontalSensitivity * movementMultiplier,
            0f,
            delta.z * depthSensitivity * movementMultiplier
        );

        draggedObject.position += movement;

        previousHitPoint = currentHitPoint;
    }

    void StopDragging()
    {
        isDragging = false;
        draggedObject = null;

        previousHitPoint = Vector3.zero;
        dragPlane = new Plane(Vector3.up, Vector3.zero);
    }
}