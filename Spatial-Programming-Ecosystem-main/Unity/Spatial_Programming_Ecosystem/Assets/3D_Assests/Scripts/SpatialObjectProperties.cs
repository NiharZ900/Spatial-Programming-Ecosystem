using UnityEngine;

public class SpatialObjectProperties : MonoBehaviour
{
    [Header("Class Properties")]
    public string className;
    public string accessModifier;
    [TextArea(2, 5)]
    public string classDescription;

    [Header("Method Properties")]
    public string methodName;
    public string returnType;
    public string parameters;
    [TextArea(2, 5)]
    public string methodDescription;

    [Header("Variable Properties")]
    public string variableName;
    public string dataType;
    public string defaultValue;
    [TextArea(2, 5)]
    public string variableDescription;

    [Header("Database Properties")]
    public string databaseName;
    public string databaseType;
    public string connectionString;
    [TextArea(2, 5)]
    public string databaseDescription;
}