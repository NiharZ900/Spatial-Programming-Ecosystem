using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

public class SpatialInputValidator : MonoBehaviour
{
    // =========================================================
    // CLASS VALIDATION
    // =========================================================

    [Header("Class Validation")]

    public TMP_InputField classNameInput;
    public TMP_Text classNameValidationMessage;


    // =========================================================
    // METHOD VALIDATION
    // =========================================================

    [Header("Method Validation")]

    public TMP_InputField methodNameInput;
    public TMP_Text methodNameValidationMessage;

    public TMP_InputField parametersInput;
    public TMP_Text parametersValidationMessage;


    // =========================================================
    // VARIABLE VALIDATION
    // =========================================================

    [Header("Variable Validation")]

    public TMP_InputField variableNameInput;
    public TMP_Text variableNameValidationMessage;

    public TMP_Dropdown dataTypeDropdown;

    public TMP_InputField defaultValueInput;
    public TMP_Text defaultValueValidationMessage;


    // =========================================================
    // DATABASE VALIDATION
    // =========================================================

    [Header("Database Validation")]

    public TMP_InputField databaseNameInput;
    public TMP_Text databaseNameValidationMessage;

    public TMP_Dropdown databaseTypeDropdown;

    public TMP_InputField connectionStringInput;
    public TMP_Text connectionStringValidationMessage;


    // =========================================================
    // VALIDATION COLORS
    // =========================================================

    [Header("Validation Colors")]

    public Color validColor = new Color32(34, 197, 94, 255);

    public Color invalidColor = new Color32(239, 68, 68, 255);


    // =========================================================
    // PYTHON KEYWORDS
    // =========================================================

    private readonly HashSet<string> pythonKeywords =
        new HashSet<string>
    {
        "False", "None", "True", "and", "as", "assert",
        "async", "await", "break", "class", "continue",
        "def", "del", "elif", "else", "except", "finally",
        "for", "from", "global", "if", "import", "in",
        "is", "lambda", "nonlocal", "not", "or", "pass",
        "raise", "return", "try", "while", "with", "yield"
    };


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        InitializeClassValidation();

        InitializeMethodValidation();

        InitializeVariableValidation();

        InitializeDatabaseValidation();
    }


    // =========================================================
    // INITIALIZE CLASS VALIDATION
    // =========================================================

    private void InitializeClassValidation()
    {
        if (classNameInput != null)
        {
            classNameInput.onValueChanged.AddListener(
                ValidateClassName
            );
        }

        HideMessage(classNameValidationMessage);
    }


    // =========================================================
    // INITIALIZE METHOD VALIDATION
    // =========================================================

    private void InitializeMethodValidation()
    {
        if (methodNameInput != null)
        {
            methodNameInput.onValueChanged.AddListener(
                ValidateMethodName
            );
        }

        if (parametersInput != null)
        {
            parametersInput.onValueChanged.AddListener(
                ValidateParameters
            );
        }

        HideMessage(methodNameValidationMessage);
        HideMessage(parametersValidationMessage);
    }


    // =========================================================
    // INITIALIZE VARIABLE VALIDATION
    // =========================================================

    private void InitializeVariableValidation()
    {
        if (variableNameInput != null)
        {
            variableNameInput.onValueChanged.AddListener(
                ValidateVariableName
            );
        }

        if (defaultValueInput != null)
        {
            defaultValueInput.onValueChanged.AddListener(
                ValidateDefaultValue
            );
        }

        if (dataTypeDropdown != null)
        {
            dataTypeDropdown.onValueChanged.AddListener(
                OnDataTypeChanged
            );
        }

        HideMessage(variableNameValidationMessage);
        HideMessage(defaultValueValidationMessage);
    }


    // =========================================================
    // INITIALIZE DATABASE VALIDATION
    // =========================================================

    private void InitializeDatabaseValidation()
    {
        if (databaseNameInput != null)
        {
            databaseNameInput.onValueChanged.AddListener(
                ValidateDatabaseName
            );
        }

        if (connectionStringInput != null)
        {
            connectionStringInput.onValueChanged.AddListener(
                ValidateConnectionString
            );
        }

        if (databaseTypeDropdown != null)
        {
            databaseTypeDropdown.onValueChanged.AddListener(
                OnDatabaseTypeChanged
            );
        }

        HideMessage(databaseNameValidationMessage);
        HideMessage(connectionStringValidationMessage);
    }


    // =========================================================
    // COMMON MESSAGE HANDLING
    // =========================================================

    private void HideMessage(TMP_Text message)
    {
        if (message != null)
        {
            message.text = "";
            message.gameObject.SetActive(false);
        }
    }

    private void ShowMessage(
        TMP_Text message,
        string text,
        bool isValid)
    {
        if (message == null)
            return;

        message.gameObject.SetActive(true);

        message.text = text;

        message.color = isValid
            ? validColor
            : invalidColor;
    }


    // =========================================================
    // COMMON PYTHON IDENTIFIER VALIDATION
    // =========================================================

    private bool IsValidPythonIdentifier(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Regex.IsMatch(
            value,
            @"^[A-Za-z_][A-Za-z0-9_]*$"))
        {
            return false;
        }

        if (pythonKeywords.Contains(value))
            return false;

        return true;
    }


    // =========================================================
    // 1. CLASS NAME VALIDATION
    // =========================================================

    public void ValidateClassName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(classNameValidationMessage);
            return;
        }

        if (!IsValidPythonIdentifier(value))
        {
            ShowMessage(
                classNameValidationMessage,
                "Invalid class name. Use letters, numbers and underscores.",
                false
            );

            return;
        }

        ShowMessage(
            classNameValidationMessage,
            "Valid class name.",
            true
        );
    }


    // =========================================================
    // 2. METHOD NAME VALIDATION
    // =========================================================

    public void ValidateMethodName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(methodNameValidationMessage);
            return;
        }

        if (!IsValidPythonIdentifier(value))
        {
            ShowMessage(
                methodNameValidationMessage,
                "Invalid method name. Use letters, numbers and underscores.",
                false
            );

            return;
        }

        ShowMessage(
            methodNameValidationMessage,
            "Valid method name.",
            true
        );
    }


    // =========================================================
    // 3. METHOD PARAMETERS VALIDATION
    // =========================================================

    public void ValidateParameters(string value)
{
    if (string.IsNullOrWhiteSpace(value))
    {
        HideMessage(parametersValidationMessage);
        return;
    }

    string[] parameters = value.Split(',');

    bool hasDefault = false;
    bool hasVarArgs = false;
    bool hasKwargs = false;

    HashSet<string> parameterNames = new HashSet<string>();

    for (int i = 0; i < parameters.Length; i++)
    {
        string parameter = parameters[i].Trim();

        if (string.IsNullOrEmpty(parameter))
        {
            ShowMessage(parametersValidationMessage,
                "Remove empty parameters or extra commas.", false);
            return;
        }

        // **kwargs

        if (parameter.StartsWith("**"))
        {
            string name = parameter.Substring(2).Trim();

            if (hasKwargs ||
                !IsValidPythonIdentifier(name) ||
                parameterNames.Contains(name))
            {
                ShowMessage(parametersValidationMessage,
                    "Invalid **kwargs parameter.", false);
                return;
            }

            hasKwargs = true;
            parameterNames.Add(name);
            continue;
        }

        // *args

        if (parameter.StartsWith("*"))
        {
            string name = parameter.Substring(1).Trim();

            if (hasVarArgs || hasKwargs ||
                !IsValidPythonIdentifier(name) ||
                parameterNames.Contains(name))
            {
                ShowMessage(parametersValidationMessage,
                    "Invalid *args parameter.", false);
                return;
            }

            hasVarArgs = true;
            parameterNames.Add(name);
            continue;
        }

        // Regular parameters

        if (hasVarArgs || hasKwargs)
        {
            ShowMessage(parametersValidationMessage,
                "Regular parameters cannot follow *args or **kwargs.", false);
            return;
        }

        // Separate default value

        string[] assignmentParts = parameter.Split('=');

        if (assignmentParts.Length > 2)
        {
            ShowMessage(parametersValidationMessage,
                "Invalid parameter assignment.", false);
            return;
        }

        string parameterDeclaration = assignmentParts[0].Trim();

        // Separate parameter name and type annotation

        string[] annotationParts = parameterDeclaration.Split(':');

        if (annotationParts.Length > 2)
        {
            ShowMessage(parametersValidationMessage,
                "Invalid type annotation.", false);
            return;
        }

        string parameterName = annotationParts[0].Trim();

        if (!IsValidPythonIdentifier(parameterName))
        {
            ShowMessage(parametersValidationMessage,
                "Invalid parameter name: " + parameterName, false);
            return;
        }

        if (parameterNames.Contains(parameterName))
        {
            ShowMessage(parametersValidationMessage,
                "Duplicate parameter name: " + parameterName, false);
            return;
        }

        // Validate type annotation

        if (annotationParts.Length == 2 &&
            string.IsNullOrWhiteSpace(annotationParts[1]))
        {
            ShowMessage(parametersValidationMessage,
                "Type annotation cannot be empty.", false);
            return;
        }

        parameterNames.Add(parameterName);

        // Validate default value

        if (assignmentParts.Length == 2)
        {
            if (string.IsNullOrWhiteSpace(assignmentParts[1]))
            {
                ShowMessage(parametersValidationMessage,
                    "A default value is required after '='.", false);
                return;
            }

            hasDefault = true;
        }
        else if (hasDefault)
        {
            ShowMessage(parametersValidationMessage,
                "Required parameters cannot follow default parameters.", false);
            return;
        }
    }

    ShowMessage(parametersValidationMessage,
        "Valid parameter format.", true);
}


    // =========================================================
    // 4. VARIABLE NAME VALIDATION
    // =========================================================

    public void ValidateVariableName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(variableNameValidationMessage);
            return;
        }

        if (!IsValidPythonIdentifier(value))
        {
            ShowMessage(
                variableNameValidationMessage,
                "Invalid variable name. Avoid spaces and special characters.",
                false
            );

            return;
        }

        ShowMessage(
            variableNameValidationMessage,
            "Valid variable name.",
            true
        );
    }


    // =========================================================
    // 5. DATA TYPE CHANGE
    // =========================================================

    public void OnDataTypeChanged(int index)
    {
        if (defaultValueInput == null)
            return;

        if (!string.IsNullOrWhiteSpace(defaultValueInput.text))
        {
            ValidateDefaultValue(defaultValueInput.text);
        }
    }


    // =========================================================
    // 6. DEFAULT VALUE VALIDATION
    // =========================================================

    public void ValidateDefaultValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(defaultValueValidationMessage);
            return;
        }

        if (dataTypeDropdown == null ||
            dataTypeDropdown.options.Count == 0)
        {
            ShowMessage(
                defaultValueValidationMessage,
                "Please select a data type.",
                false
            );

            return;
        }

        string dataType = dataTypeDropdown.options[
            dataTypeDropdown.value
        ].text.Trim().ToLowerInvariant();

        bool isValid = false;
        string expectedFormat = "";

        switch (dataType)
        {
            case "int":
            case "integer":

                isValid = int.TryParse(
                    value,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out _
                );

                expectedFormat = "Enter a whole number, e.g. 25.";

                break;


            case "float":
            case "double":

                isValid = double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double floatValue
                );

                isValid = isValid &&
                    !double.IsInfinity(floatValue) &&
                    !double.IsNaN(floatValue);

                expectedFormat = "Enter a decimal number, e.g. 12.5.";

                break;


            case "str":
            case "string":

                isValid = true;

                expectedFormat = "Enter text.";

                break;


            case "bool":
            case "boolean":

                isValid =
                    value.Trim().Equals(
                        "true",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    value.Trim().Equals(
                        "false",
                        StringComparison.OrdinalIgnoreCase
                    );

                expectedFormat = "Enter true or false.";

                break;


            case "list":

                isValid = HasMatchingBrackets(
                    value,
                    '[',
                    ']'
                );

                expectedFormat = "Enter a list, e.g. [1, 2, 3].";

                break;


            case "dict":
            case "dictionary":

                isValid = HasMatchingBrackets(
                    value,
                    '{',
                    '}'
                );

                expectedFormat =
                    "Enter a dictionary, e.g. {'name': 'John'}.";

                break;


            case "tuple":

                isValid = HasMatchingBrackets(
                    value,
                    '(',
                    ')'
                );

                expectedFormat = "Enter a tuple, e.g. (1, 2, 3).";

                break;


            case "set":

                isValid = HasMatchingBrackets(
                    value,
                    '{',
                    '}'
                );

                expectedFormat = "Enter a set, e.g. {1, 2, 3}.";

                break;


            case "none":

                isValid = value.Trim().Equals(
                    "None",
                    StringComparison.OrdinalIgnoreCase
                );

                expectedFormat = "Enter None.";

                break;


            default:

                ShowMessage(
                    defaultValueValidationMessage,
                    "Unsupported data type for automatic validation.",
                    false
                );

                return;
        }


        if (isValid)
        {
            ShowMessage(
                defaultValueValidationMessage,
                "Default value format is valid.",
                true
            );
        }
        else
        {
            ShowMessage(
                defaultValueValidationMessage,
                expectedFormat,
                false
            );
        }
    }


    // =========================================================
    // 7. DATABASE NAME VALIDATION
    // =========================================================

    public void ValidateDatabaseName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(databaseNameValidationMessage);
            return;
        }

        string name = value.Trim();

        if (name.Length > 64)
        {
            ShowMessage(
                databaseNameValidationMessage,
                "Database name must not exceed 64 characters.",
                false
            );

            return;
        }

        if (Regex.IsMatch(name, @"[\x00-\x1F]"))
        {
            ShowMessage(
                databaseNameValidationMessage,
                "Database name contains invalid control characters.",
                false
            );

            return;
        }

        ShowMessage(
            databaseNameValidationMessage,
            "Database name format is valid.",
            true
        );
    }


    // =========================================================
    // 8. DATABASE TYPE CHANGE
    // =========================================================

    public void OnDatabaseTypeChanged(int index)
    {
        if (connectionStringInput == null)
            return;

        if (!string.IsNullOrWhiteSpace(connectionStringInput.text))
        {
            ValidateConnectionString(connectionStringInput.text);
        }
    }


    // =========================================================
    // 9. CONNECTION STRING VALIDATION
    // =========================================================

    public void ValidateConnectionString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            HideMessage(connectionStringValidationMessage);
            return;
        }

        if (databaseTypeDropdown == null ||
            databaseTypeDropdown.options.Count == 0)
        {
            ShowMessage(
                connectionStringValidationMessage,
                "Please select a database type.",
                false
            );

            return;
        }

        string databaseType = databaseTypeDropdown.options[
            databaseTypeDropdown.value
        ].text.Trim().ToLowerInvariant();

        string connection = value.Trim();

        bool isValid = false;
        string expectedFormat = "";

        switch (databaseType)
        {
            // SQLITE

            case "sqlite":

                isValid =
                    connection.StartsWith(
                        "Data Source=",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "URI=file:",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "Filename=",
                        StringComparison.OrdinalIgnoreCase
                    );

                expectedFormat =
                    "Use Data Source=database.db or URI=file:database.db.";

                break;


            // MYSQL

            case "mysql":

                isValid =
                    connection.StartsWith(
                        "mysql://",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "Server=",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "Host=",
                        StringComparison.OrdinalIgnoreCase
                    );

                expectedFormat =
                    "Use mysql://... or Server=localhost;Database=...;";

                break;


            // POSTGRESQL

            case "postgresql":

                isValid =
                    connection.StartsWith(
                        "postgres://",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "postgresql://",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "Host=",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "Server=",
                        StringComparison.OrdinalIgnoreCase
                    );

                expectedFormat =
                    "Use postgresql://... or Host=localhost;Database=...;";

                break;


            // MONGODB

            case "mongodb":

                isValid =
                    connection.StartsWith(
                        "mongodb://",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    connection.StartsWith(
                        "mongodb+srv://",
                        StringComparison.OrdinalIgnoreCase
                    );

                expectedFormat =
                    "Use mongodb://... or mongodb+srv://...";

                break;


            // FIREBASE

            case "firebase":

                Uri firebaseUri;

                bool isHttpsUrl = Uri.TryCreate(
                    connection,
                    UriKind.Absolute,
                    out firebaseUri
                )
                &&
                firebaseUri.Scheme.Equals(
                    Uri.UriSchemeHttps,
                    StringComparison.OrdinalIgnoreCase
                );

                bool isProjectId = Regex.IsMatch(
                    connection,
                    @"^[a-zA-Z0-9][a-zA-Z0-9-]{3,62}$"
                );

                isValid = isHttpsUrl || isProjectId;

                expectedFormat =
                    "Enter a Firebase HTTPS URL or a valid project ID.";

                break;


            // CUSTOM

            case "custom":

                isValid = !string.IsNullOrWhiteSpace(connection);

                expectedFormat =
                    "Enter a custom connection string.";

                break;


            // UNKNOWN TYPE

            default:

                ShowMessage(
                    connectionStringValidationMessage,
                    "Unsupported database type.",
                    false
                );

                return;
        }


        if (isValid)
        {
            ShowMessage(
                connectionStringValidationMessage,
                "Connection string format is valid.",
                true
            );
        }
        else
        {
            ShowMessage(
                connectionStringValidationMessage,
                expectedFormat,
                false
            );
        }
    }

    // =========================================================
    // CLEAR ALL VALIDATION MESSAGES
    // =========================================================

    public void ClearAllValidationMessages()
    {
        HideMessage(classNameValidationMessage);

        HideMessage(methodNameValidationMessage);
        HideMessage(parametersValidationMessage);

        HideMessage(variableNameValidationMessage);
        HideMessage(defaultValueValidationMessage);

        HideMessage(databaseNameValidationMessage);
        HideMessage(connectionStringValidationMessage);
    }
    
    // =========================================================
    // 10. BRACKET VALIDATION
    // =========================================================

    private bool HasMatchingBrackets(
        string value,
        char opening,
        char closing)
    {
        string trimmed = value.Trim();

        return trimmed.Length >= 2
            && trimmed[0] == opening
            && trimmed[trimmed.Length - 1] == closing;
    }

    // =========================================================
    // APPLY-TIME VALIDATION
    // =========================================================

    private bool IsMessageInvalid(TMP_Text message)
    {
        return message != null &&
            message.gameObject.activeSelf &&
            message.color == invalidColor;
    }

    public bool ValidateClassForApply()
    {
        if (string.IsNullOrWhiteSpace(classNameInput.text))
        {
            ShowMessage(
                classNameValidationMessage,
                "Class Name is required.",
                false
            );
            return false;
        }

        ValidateClassName(classNameInput.text);

        return !IsMessageInvalid(classNameValidationMessage);
    }

    public bool ValidateMethodForApply()
    {
        if (string.IsNullOrWhiteSpace(methodNameInput.text))
        {
            ShowMessage(
                methodNameValidationMessage,
                "Method Name is required.",
                false
            );
            return false;
        }

        ValidateMethodName(methodNameInput.text);

        if (IsMessageInvalid(methodNameValidationMessage))
            return false;

        if (!string.IsNullOrWhiteSpace(parametersInput.text))
        {
            ValidateParameters(parametersInput.text);

            if (IsMessageInvalid(parametersValidationMessage))
                return false;
        }

        return true;
    }

    public bool ValidateVariableForApply()
    {
        if (string.IsNullOrWhiteSpace(variableNameInput.text))
        {
            ShowMessage(
                variableNameValidationMessage,
                "Variable Name is required.",
                false
            );
            return false;
        }

        ValidateVariableName(variableNameInput.text);

        if (IsMessageInvalid(variableNameValidationMessage))
            return false;

        if (!string.IsNullOrWhiteSpace(defaultValueInput.text))
        {
            ValidateDefaultValue(defaultValueInput.text);

            if (IsMessageInvalid(defaultValueValidationMessage))
                return false;
        }

        return true;
    }

    public bool ValidateDatabaseForApply()
    {
        if (string.IsNullOrWhiteSpace(databaseNameInput.text))
        {
            ShowMessage(
                databaseNameValidationMessage,
                "Database Name is required.",
                false
            );
            return false;
        }

        ValidateDatabaseName(databaseNameInput.text);

        if (IsMessageInvalid(databaseNameValidationMessage))
            return false;

        if (!string.IsNullOrWhiteSpace(connectionStringInput.text))
        {
            ValidateConnectionString(connectionStringInput.text);

            if (IsMessageInvalid(connectionStringValidationMessage))
                return false;
        }

        return true;
    }
}

