using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Globalization;

public class SpatialObjectSelector : MonoBehaviour
{
    [Header("Object Information")]
    public TMP_Text selectedObjectText;
    public TMP_Text objectTypeText;

    [Header("Property Displays")]
    public TMP_Text positionText;
    public TMP_Text rotationText;
    public TMP_Text scaleText;

    [Header("Position Controls")]
    public TMP_InputField positionXInput;
    public TMP_InputField positionYInput;
    public TMP_InputField positionZInput;
    public Button applyPositionButton;

    [Header("Rotation Controls")]
    public TMP_InputField rotationXInput;
    public TMP_InputField rotationYInput;
    public TMP_InputField rotationZInput;
    public Button applyRotationButton;

    [Header("Scale Controls")]
    public TMP_InputField scaleXInput;
    public TMP_InputField scaleYInput;
    public TMP_InputField scaleZInput;
    public Button applyScaleButton;

    [Header("Validation")]
    public TMP_Text validationMessage;

    [Header("Connection Information")]
    public TextMeshProUGUI connectionsLabel;

    [Header("Programming Properties UI")]
    public SpatialPropertiesUIController propertiesUIController;

    private SpatialObjectHighlight currentSelection;
    private SpatialConnectionManager connectionManager;

    private bool isSelectionMode = true;

    // SELECT MODE
    public void ActivateSelectMode()
    {
        isSelectionMode = true;
        Debug.Log("Select Mode Activated");
    }

    public void DeactivateSelectMode()
    {
        isSelectionMode = false;
        Debug.Log("Select Mode Deactivated");
    }

    void Start()
    {
        if (applyPositionButton != null)
            applyPositionButton.onClick.AddListener(ApplyPosition);

        if (applyRotationButton != null)
            applyRotationButton.onClick.AddListener(ApplyRotation);

        if (applyScaleButton != null)
            applyScaleButton.onClick.AddListener(ApplyScale);

        connectionManager = GetComponent<SpatialConnectionManager>();

        ShowMessage("", Color.white);

        if (connectionsLabel != null)
            connectionsLabel.text = "Connections: None";
    }

    void Update()
    {
        if (isSelectionMode &&
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            bool pointerOverUI =
                EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject();

            if (!pointerOverUI)
                SelectObject();
        }

        if (currentSelection == null)
            return;

        Transform obj = currentSelection.transform;

        UpdatePositionDisplay(obj);
        UpdateConnectionsDisplay(obj);

        bool pointerOverUIForUpdate =
            EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        if (!pointerOverUIForUpdate)
            UpdatePositionInputs(obj);
    }

    // OBJECT SELECTION
    void SelectObject()
    {
        if (Camera.main == null || Mouse.current == null)
        {
            Debug.LogError("Camera or Mouse not found.");
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            Debug.Log("RAYCAST FAILED: No collider detected.");
            return;
        }

        Debug.Log("RAYCAST HIT: " + hit.transform.name);

        Transform root = hit.transform;

        while (root != null &&
            root != transform &&
            !(root.parent == transform &&
                root.GetComponent<SpatialObjectHighlight>() != null))
        {
            root = root.parent;
        }

        if (root == null || root == transform)
        {
            Debug.LogError("SPATIAL ROOT NOT FOUND.");
            return;
        }

        Debug.Log("SPATIAL ROOT FOUND: " + root.name);

        SpatialObjectHighlight highlight =
            root.GetComponent<SpatialObjectHighlight>();

        if (highlight == null)
        {
            Debug.LogError(
                "SpatialObjectHighlight missing on " + root.name
            );
            return;
        }

        if (currentSelection != null)
            currentSelection.SetHighlight(false);

        currentSelection = highlight;
        currentSelection.SetHighlight(true);

        UpdateProperties(root);

        ShowMessage("", Color.white);

        Debug.Log("OBJECT SELECTED SUCCESSFULLY: " + root.name);
    }

    void UpdateProperties(Transform root)
    {
        if (selectedObjectText != null)
            selectedObjectText.text = "Selected Object: " + root.name;

        string objectType = GetObjectType(root.name);

        if (objectTypeText != null)
            objectTypeText.text = "Type: " + objectType;

        // Display properties for the selected object
        if (propertiesUIController != null)
            propertiesUIController.ShowPropertiesFor(objectType);

        SpatialProgrammingPropertiesBinder binder =
            FindFirstObjectByType<SpatialProgrammingPropertiesBinder>();

        if (binder != null)
        {
            binder.LoadProperties(root.gameObject, objectType);
        }
        else
        {
            Debug.LogError("SpatialProgrammingPropertiesBinder not found in the scene!");
        }

        UpdatePositionDisplay(root);
        UpdatePositionInputs(root);

        UpdateRotationDisplay(root);
        UpdateRotationInputs(root);

        UpdateScaleDisplay(root);
        UpdateScaleInputs(root);

        UpdateConnectionsDisplay(root);
    }

    // CONNECTION INFORMATION
    void UpdateConnectionsDisplay(Transform obj)
    {
        if (connectionsLabel == null)
            return;

        if (connectionManager == null)
        {
            connectionsLabel.text = "Connections: None";
            return;
        }

        connectionsLabel.text =
            connectionManager.GetConnectionSummary(obj);
    }

    // POSITION
    void UpdatePositionDisplay(Transform root)
    {
        if (positionText == null)
            return;

        Vector3 p = root.position;

        positionText.text =
            "X: " + p.x.ToString("0.0") +
            "    Y: " + p.y.ToString("0.0") +
            "    Z: " + p.z.ToString("0.0");
    }

    void UpdatePositionInputs(Transform root)
    {
        Vector3 p = root.position;

        if (positionXInput != null)
            positionXInput.SetTextWithoutNotify(
                p.x.ToString("0.0", CultureInfo.InvariantCulture));

        if (positionYInput != null)
            positionYInput.SetTextWithoutNotify(
                p.y.ToString("0.0", CultureInfo.InvariantCulture));

        if (positionZInput != null)
            positionZInput.SetTextWithoutNotify(
                p.z.ToString("0.0", CultureInfo.InvariantCulture));
    }

    void ApplyPosition()
    {
        if (!HasSelection())
            return;

        if (!TryGetFloat(positionXInput, out float x) ||
            !TryGetFloat(positionYInput, out float y) ||
            !TryGetFloat(positionZInput, out float z))
        {
            ShowMessage("Enter valid position values.", Color.red);
            return;
        }

        Transform obj = currentSelection.transform;
        obj.position = new Vector3(x, y, z);

        UpdatePositionDisplay(obj);
        UpdatePositionInputs(obj);

        ShowMessage("Position applied successfully.", Color.green);
    }

    // ROTATION
    void UpdateRotationDisplay(Transform root)
    {
        if (rotationText == null)
            return;

        Vector3 r = root.eulerAngles;

        rotationText.text =
            "X: " + r.x.ToString("0.0") +
            "    Y: " + r.y.ToString("0.0") +
            "    Z: " + r.z.ToString("0.0");
    }

    void UpdateRotationInputs(Transform root)
    {
        Vector3 r = root.eulerAngles;

        if (rotationXInput != null)
            rotationXInput.SetTextWithoutNotify(
                r.x.ToString("0.0", CultureInfo.InvariantCulture));

        if (rotationYInput != null)
            rotationYInput.SetTextWithoutNotify(
                r.y.ToString("0.0", CultureInfo.InvariantCulture));

        if (rotationZInput != null)
            rotationZInput.SetTextWithoutNotify(
                r.z.ToString("0.0", CultureInfo.InvariantCulture));
    }

    void ApplyRotation()
    {
        if (!HasSelection())
            return;

        if (!TryGetFloat(rotationXInput, out float x) ||
            !TryGetFloat(rotationYInput, out float y) ||
            !TryGetFloat(rotationZInput, out float z))
        {
            ShowMessage("Enter valid rotation values.", Color.red);
            return;
        }

        Transform obj = currentSelection.transform;
        obj.eulerAngles = new Vector3(x, y, z);

        UpdateRotationDisplay(obj);
        UpdateRotationInputs(obj);

        ShowMessage("Rotation applied successfully.", Color.green);
    }

    // SCALE
    void UpdateScaleDisplay(Transform root)
    {
        if (scaleText == null)
            return;

        Vector3 s = root.localScale;

        scaleText.text =
            "X: " + s.x.ToString("0.0") +
            "    Y: " + s.y.ToString("0.0") +
            "    Z: " + s.z.ToString("0.0");
    }

    void UpdateScaleInputs(Transform root)
    {
        Vector3 s = root.localScale;

        if (scaleXInput != null)
            scaleXInput.SetTextWithoutNotify(
                s.x.ToString("0.0", CultureInfo.InvariantCulture));

        if (scaleYInput != null)
            scaleYInput.SetTextWithoutNotify(
                s.y.ToString("0.0", CultureInfo.InvariantCulture));

        if (scaleZInput != null)
            scaleZInput.SetTextWithoutNotify(
                s.z.ToString("0.0", CultureInfo.InvariantCulture));
    }

    void ApplyScale()
    {
        if (!HasSelection())
            return;

        if (!TryGetFloat(scaleXInput, out float x) ||
            !TryGetFloat(scaleYInput, out float y) ||
            !TryGetFloat(scaleZInput, out float z))
        {
            ShowMessage("Enter valid scale numbers.", Color.red);
            return;
        }

        if (x <= 0f || y <= 0f || z <= 0f)
        {
            ShowMessage(
                "Invalid scale! Values must be greater than zero.",
                Color.red);
            return;
        }

        Transform obj = currentSelection.transform;
        obj.localScale = new Vector3(x, y, z);

        UpdateScaleDisplay(obj);
        UpdateScaleInputs(obj);

        ShowMessage("Scale applied successfully.", Color.green);
    }

    // HELPERS
    bool HasSelection()
    {
        if (currentSelection != null)
            return true;

        ShowMessage("Select an object first.", Color.red);
        return false;
    }

    bool TryGetFloat(TMP_InputField field, out float value)
    {
        value = 0f;

        if (field == null)
            return false;

        return float.TryParse(
            field.text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value
        );
    }

    void ShowMessage(string message, Color color)
    {
        if (validationMessage == null)
            return;

        validationMessage.text = message;
        validationMessage.color = color;
    }

    string GetObjectType(string objectName)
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
}