using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpatialProgrammingPropertiesBinder : MonoBehaviour
{
    [Header("Class Properties")]
    public TMP_InputField classNameInput;
    public TMP_Dropdown accessModifierDropdown;
    public TMP_InputField classDescriptionInput;
    public Button applyClassButton;

    [Header("Method Properties")]
    public TMP_InputField methodNameInput;
    public TMP_Dropdown returnTypeDropdown;
    public TMP_InputField parametersInput;
    public TMP_InputField methodDescriptionInput;
    public Button applyMethodButton;

    [Header("Variable Properties")]
    public TMP_InputField variableNameInput;
    public TMP_Dropdown dataTypeDropdown;
    public TMP_InputField defaultValueInput;
    public TMP_InputField variableDescriptionInput;
    public Button applyVariableButton;

    [Header("Database Properties")]
    public TMP_InputField databaseNameInput;
    public TMP_Dropdown databaseTypeDropdown;
    public TMP_InputField connectionStringInput;
    public TMP_InputField databaseDescriptionInput;
    public Button applyDatabaseButton;

    private SpatialObjectProperties currentProperties;
    private string currentObjectType;

    [Header("Validation")]
    public SpatialInputValidator inputValidator;

    private void Start()
    {
        if (applyClassButton != null)
            applyClassButton.onClick.AddListener(ApplyClassProperties);

        if (applyMethodButton != null)
            applyMethodButton.onClick.AddListener(ApplyMethodProperties);

        if (applyVariableButton != null)
            applyVariableButton.onClick.AddListener(ApplyVariableProperties);

        if (applyDatabaseButton != null)
            applyDatabaseButton.onClick.AddListener(ApplyDatabaseProperties);
    }

    public void LoadProperties(GameObject selectedObject, string objectType)
    {
        if (selectedObject == null)
            return;

        currentProperties =
            selectedObject.GetComponent<SpatialObjectProperties>();

        if (currentProperties == null)
        {
            currentProperties =
                selectedObject.AddComponent<SpatialObjectProperties>();

            Debug.LogWarning(
                "SpatialObjectProperties was added to " +
                selectedObject.name
            );
        }

        currentObjectType = objectType.ToLower();

        switch (currentObjectType)
        {
            case "class":
                LoadClassProperties();
                break;

            case "method":
                LoadMethodProperties();
                break;

            case "variable":
                LoadVariableProperties();
                break;

            case "database":
                LoadDatabaseProperties();
                break;
        }
    }

    private void LoadClassProperties()
    {
        SetText(classNameInput, currentProperties.className);
        SetDropdown(accessModifierDropdown, currentProperties.accessModifier);
        SetText(classDescriptionInput, currentProperties.classDescription);
    }

    private void LoadMethodProperties()
    {
        SetText(methodNameInput, currentProperties.methodName);
        SetDropdown(returnTypeDropdown, currentProperties.returnType);
        SetText(parametersInput, currentProperties.parameters);
        SetText(methodDescriptionInput, currentProperties.methodDescription);
    }

    private void LoadVariableProperties()
    {
        SetText(variableNameInput, currentProperties.variableName);
        SetDropdown(dataTypeDropdown, currentProperties.dataType);
        SetText(defaultValueInput, currentProperties.defaultValue);
        SetText(variableDescriptionInput, currentProperties.variableDescription);
    }

    private void LoadDatabaseProperties()
    {
        SetText(databaseNameInput, currentProperties.databaseName);
        SetDropdown(databaseTypeDropdown, currentProperties.databaseType);
        SetText(connectionStringInput, currentProperties.connectionString);
        SetText(databaseDescriptionInput, currentProperties.databaseDescription);
    }

    private void ApplyClassProperties()
    {
        if (!CanApply("class")) return;

        currentProperties.className = GetText(classNameInput);
        currentProperties.accessModifier = GetDropdown(accessModifierDropdown);
        currentProperties.classDescription = GetText(classDescriptionInput);

        Debug.Log("Class properties saved: " + currentProperties.className);
    }

    private void ApplyMethodProperties()
    {
        if (!CanApply("method")) return;

        currentProperties.methodName = GetText(methodNameInput);
        currentProperties.returnType = GetDropdown(returnTypeDropdown);
        currentProperties.parameters = GetText(parametersInput);
        currentProperties.methodDescription = GetText(methodDescriptionInput);

        Debug.Log("Method properties saved: " + currentProperties.methodName);
    }

    private void ApplyVariableProperties()
    {
        if (!CanApply("variable")) return;

        currentProperties.variableName = GetText(variableNameInput);
        currentProperties.dataType = GetDropdown(dataTypeDropdown);
        currentProperties.defaultValue = GetText(defaultValueInput);
        currentProperties.variableDescription = GetText(variableDescriptionInput);

        Debug.Log("Variable properties saved: " + currentProperties.variableName);
    }

    private void ApplyDatabaseProperties()
    {
        if (!CanApply("database")) return;

        currentProperties.databaseName = GetText(databaseNameInput);
        currentProperties.databaseType = GetDropdown(databaseTypeDropdown);
        currentProperties.connectionString = GetText(connectionStringInput);
        currentProperties.databaseDescription = GetText(databaseDescriptionInput);

        Debug.Log("Database properties saved: " + currentProperties.databaseName);
    }

    private bool CanApply(string requiredType)
    {
        if (currentProperties == null)
        {
            Debug.LogWarning("Select a spatial object first.");
            return false;
        }

        if (currentObjectType != requiredType)
        {
            Debug.LogWarning(
                "The selected object is not a " + requiredType + "."
            );
            return false;
        }

        if (inputValidator == null)
        {
            Debug.LogError(
                "SpatialInputValidator is not assigned to the Binder!"
            );
            return false;
        }

        bool isValid = false;

        switch (requiredType)
        {
            case "class":
                isValid = inputValidator.ValidateClassForApply();
                break;

            case "method":
                isValid = inputValidator.ValidateMethodForApply();
                break;

            case "variable":
                isValid = inputValidator.ValidateVariableForApply();
                break;

            case "database":
                isValid = inputValidator.ValidateDatabaseForApply();
                break;
        }

        if (!isValid)
        {
            Debug.LogWarning(
                "Cannot save " + requiredType +
                " properties. Please correct the validation errors."
            );

            return false;
        }

        return true;
    }

    private void SetText(TMP_InputField field, string value)
    {
        if (field != null)
            field.SetTextWithoutNotify(value ?? "");
    }

    private void SetDropdown(TMP_Dropdown dropdown, string value)
    {
        if (dropdown == null || dropdown.options.Count == 0)
            return;

        int index = dropdown.options.FindIndex(
            option => option.text == value
        );

        dropdown.SetValueWithoutNotify(index >= 0 ? index : 0);
        dropdown.RefreshShownValue();
    }

    private string GetText(TMP_InputField field)
    {
        return field != null ? field.text : "";
    }

    private string GetDropdown(TMP_Dropdown dropdown)
    {
        if (dropdown == null || dropdown.options.Count == 0)
            return "";

        return dropdown.options[dropdown.value].text;
    }
}