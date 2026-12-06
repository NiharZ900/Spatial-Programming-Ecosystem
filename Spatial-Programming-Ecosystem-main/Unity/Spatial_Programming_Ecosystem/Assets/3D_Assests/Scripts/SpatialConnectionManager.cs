using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class SpatialConnectionManager : MonoBehaviour
{
    [Header("Connection Setup")]
    public SpatialConnection connectionPrefab;
    public Transform connectionParent;

    [Header("UI Feedback")]
    public TMP_Text connectionStatusLabel;

    private Transform firstObject;

    private bool isConnecting = false;
    private bool isDeleting = false;

    private readonly List<SpatialConnection> connections =
        new List<SpatialConnection>();

    public List<SpatialConnection> GetAllConnections()
    {
        return connections.FindAll(c => c != null);
    }

    // UI BUTTON CONTROLS

    public void ActivateConnectionMode()
    {
        isConnecting = true;
        isDeleting = false;
        firstObject = null;

        UpdateStatus(
            "Connection Mode: Select First Object",
            Color.yellow
        );

        Debug.Log("Connection mode enabled.");
    }

    public void ActivateDeletionMode()
    {
        isConnecting = false;
        isDeleting = true;
        firstObject = null;

        UpdateStatus(
            "Deletion Mode: Click a Connection",
            Color.red
        );

        Debug.Log("Deletion mode enabled.");
    }

    public void CancelOperation()
    {
        isConnecting = false;
        isDeleting = false;
        firstObject = null;

        UpdateStatus(
            "Connection Mode: Cancelled",
            Color.white
        );

        Debug.Log("Operation cancelled.");
    }

    // UPDATE

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null || mouse == null)
            return;

        if (keyboard.cKey.wasPressedThisFrame)
            ActivateConnectionMode();

        if (keyboard.xKey.wasPressedThisFrame)
            ActivateDeletionMode();

        if (keyboard.escapeKey.wasPressedThisFrame)
            CancelOperation();

        if (!mouse.leftButton.wasPressedThisFrame)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mousePosition = mouse.position.ReadValue();

        if (isConnecting)
            HandleConnectionClick(mousePosition);
        else if (isDeleting)
            DeleteConnectionAtMouse(mousePosition);
    }

    // FIND ACTUAL SPATIAL OBJECT

    private Transform FindSpatialObject(Transform target)
    {
        Transform current = target;

        while (current != null)
        {
            SpatialObjectProperties properties =
                current.GetComponent<SpatialObjectProperties>();

            if (properties != null)
            {
                return current;
            }

            current = current.parent;
        }

        return null;
    }

    // CONNECTION CREATION

    private void HandleConnectionClick(Vector2 mousePosition)
{
    Camera cam = Camera.main;

    if (cam == null)
    {
        UpdateStatus("Error: Main Camera Not Found", Color.red);
        return;
    }

    Ray ray = cam.ScreenPointToRay(mousePosition);

    // Detect all colliders along the ray.
    RaycastHit[] hits = Physics.RaycastAll(ray);

    // Check the closest valid spatial object.
    System.Array.Sort(hits, (a, b) =>
        a.distance.CompareTo(b.distance));

    Transform selectedObject = null;

    foreach (RaycastHit hit in hits)
    {
        Debug.Log("Raycast hit: " + hit.transform.name);

        Transform candidate = FindSpatialObject(hit.transform);

        if (candidate != null)
        {
            selectedObject = candidate;
            break;
        }
    }

    if (selectedObject == null)
    {
        UpdateStatus("Select a Valid Spatial Object", Color.red);
        Debug.LogWarning("No valid spatial object found.");
        return;
    }

    if (firstObject == null)
    {
        firstObject = selectedObject;

        UpdateStatus(
            "Selected: " + firstObject.name +
            " | Select Second Object",
            Color.yellow
        );

        Debug.Log("First object selected: " + firstObject.name);
        return;
    }

    if (firstObject == selectedObject)
    {
        UpdateStatus("Choose a Different Second Object", Color.red);
        return;
    }

    CreateConnection(firstObject, selectedObject);

    firstObject = null;
    isConnecting = false;
}

    // CREATE CONNECTION

    private void CreateConnection(Transform start, Transform end)
    {
        if (connectionPrefab == null)
        {
            UpdateStatus("Connection Prefab Not Assigned", Color.red);
            Debug.LogError("Connection Prefab is not assigned.");
            return;
        }

        if (!IsConnectionAllowed(start, end))
        {
            UpdateStatus(
                "Invalid Connection: " +
                GetObjectType(start.name) + " → " +
                GetObjectType(end.name),
                Color.red
            );

            Debug.LogWarning(
                start.name + " cannot connect to " + end.name
            );

            return;
        }

        foreach (SpatialConnection existing in connections)
        {
            if (existing == null)
                continue;

            bool sameDirection =
                existing.startPoint == start &&
                existing.endPoint == end;

            bool reverseDirection =
                existing.startPoint == end &&
                existing.endPoint == start;

            if (sameDirection || reverseDirection)
            {
                UpdateStatus("Connection Already Exists", Color.red);
                return;
            }
        }

        Transform parent = connectionParent != null
            ? connectionParent
            : transform;

        SpatialConnection connection =
            Instantiate(connectionPrefab, parent);

        connection.Connect(start, end);

        connections.Add(connection);

        UpdateStatus(
            "Connection Created Successfully",
            Color.green
        );

        Debug.Log("Connected " + start.name + " -> " + end.name);
    }

    // CONNECTION VALIDATION

    private bool IsConnectionAllowed(Transform start, Transform end)
    {
        if (start == null || end == null)
            return false;

        string firstType = GetObjectType(start.name);
        string secondType = GetObjectType(end.name);

        if (firstType == "Class")
        {
            return secondType == "Method" ||
                   secondType == "Variable" ||
                   secondType == "Database";
        }

        if (secondType == "Class")
        {
            return firstType == "Method" ||
                   firstType == "Variable" ||
                   firstType == "Database";
        }

        if (firstType == "Method")
        {
            return secondType == "Variable" ||
                   secondType == "Database";
        }

        if (secondType == "Method")
        {
            return firstType == "Variable" ||
                   firstType == "Database";
        }

        return false;
    }

    // GET OBJECT TYPE

    private string GetObjectType(string objectName)
    {
        if (objectName.Contains("Class"))
            return "Class";

        if (objectName.Contains("Method"))
            return "Method";

        if (objectName.Contains("Variable"))
            return "Variable";

        if (objectName.Contains("Database"))
            return "Database";

        return "Unknown";
    }

    // CONNECTION DELETION

    private void DeleteConnectionAtMouse(Vector2 mousePosition)
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            UpdateStatus("Main Camera Not Found", Color.red);
            return;
        }

        SpatialConnection closestConnection = null;
        float closestDistance = float.MaxValue;

        foreach (SpatialConnection connection in connections)
        {
            if (connection == null)
                continue;

            LineRenderer line =
                connection.GetComponent<LineRenderer>();

            if (line == null ||
                !line.enabled ||
                line.positionCount < 2)
                continue;

            Vector3 start = line.GetPosition(0);
            Vector3 end = line.GetPosition(1);

            Vector3 screenStart = cam.WorldToScreenPoint(start);
            Vector3 screenEnd = cam.WorldToScreenPoint(end);

            if (screenStart.z < 0 || screenEnd.z < 0)
                continue;

            Vector2 a = new Vector2(screenStart.x, screenStart.y);
            Vector2 b = new Vector2(screenEnd.x, screenEnd.y);

            Vector2 segment = b - a;

            float lengthSquared = segment.sqrMagnitude;

            float t = lengthSquared > 0.0001f
                ? Mathf.Clamp01(
                    Vector2.Dot(mousePosition - a, segment) /
                    lengthSquared
                )
                : 0f;

            Vector2 closestPoint = a + t * segment;

            float distance =
                Vector2.Distance(mousePosition, closestPoint);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestConnection = connection;
            }
        }

        const float pickRadiusPixels = 20f;

        if (closestConnection != null &&
            closestDistance <= pickRadiusPixels)
        {
            connections.Remove(closestConnection);

            Destroy(closestConnection.gameObject);

            UpdateStatus(
                "Connection Deleted Successfully",
                Color.green
            );
        }
        else
        {
            UpdateStatus("No Connection Found", Color.red);
        }
    }

    // CONNECTION INFORMATION

    public string GetConnectionSummary(Transform target)
    {
        if (target == null)
            return "Connections: None";

        List<string> connectedObjects = new List<string>();

        foreach (SpatialConnection connection in connections)
        {
            if (connection == null)
                continue;

            if (connection.startPoint == target &&
                connection.endPoint != null)
            {
                connectedObjects.Add(connection.endPoint.name);
            }
            else if (connection.endPoint == target &&
                     connection.startPoint != null)
            {
                connectedObjects.Add(connection.startPoint.name);
            }
        }

        if (connectedObjects.Count == 0)
            return "Connections: None";

        return "Connections:\n• " +
               string.Join("\n• ", connectedObjects);
    }

    // STATUS DISPLAY

    private void UpdateStatus(string message, Color color)
    {
        if (connectionStatusLabel == null)
            return;

        connectionStatusLabel.text = message;
        connectionStatusLabel.color = color;
    }
}