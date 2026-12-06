using UnityEngine;
using System;
using System.Collections.Generic;

public class SpatialModelExporter : MonoBehaviour
{
    [Header("Workspace")]
    public Transform workspaceRoot;

    [Header("Connections")]
    public SpatialConnectionManager connectionManager;

    private Dictionary<GameObject, string> objectIDs =
        new Dictionary<GameObject, string>();

    private Dictionary<string, SpatialClassData> classLookup =
        new Dictionary<string, SpatialClassData>();

    public SpatialProjectData ExportProject()
    {
        SpatialProjectData project = new SpatialProjectData();
        project.projectName = "SpatialProject";

        if (workspaceRoot == null)
        {
            Debug.LogError("Workspace Root is not assigned!");
            return project;
        }

        objectIDs.Clear();
        classLookup.Clear();

        // PASS 1: Find all actual spatial objects.
        SpatialObjectProperties[] objects =
            workspaceRoot.GetComponentsInChildren<SpatialObjectProperties>(true);

        foreach (SpatialObjectProperties properties in objects)
        {
            GameObject obj = properties.gameObject;

            bool isClass = obj.name.StartsWith("Class_");
            bool isMethod = obj.name.StartsWith("Method_");
            bool isVariable = obj.name.StartsWith("Variable_");

            if (!isClass && !isMethod && !isVariable)
                continue;

            SpatialObjectID objectID =
                obj.GetComponent<SpatialObjectID>();

            if (objectID == null)
                objectID = obj.AddComponent<SpatialObjectID>();

            objectIDs[obj] = objectID.ObjectID;

            if (isClass)
            {
                SpatialClassData classData = new SpatialClassData();

                classData.id = objectID.ObjectID;

                classData.name =
                    string.IsNullOrEmpty(properties.className)
                    ? obj.name
                    : properties.className;

                project.classes.Add(classData);
                classLookup[classData.id] = classData;

                Debug.Log("Exported Class: " + classData.name);
            }
        }

        Debug.Log("Spatial objects detected: " + objectIDs.Count);

        // PASS 2: Find connections in the scene.
        // This also works if Connection_Root is outside Workspace_Root.
        SpatialConnection[] connections =
            FindObjectsByType<SpatialConnection>(
                FindObjectsSortMode.None
            );

        Debug.Log("Connections detected in scene: " + connections.Length);

        HashSet<string> exportedRelationships =
            new HashSet<string>();

        foreach (SpatialConnection connection in connections)
        {
            if (connection == null ||
                connection.startPoint == null ||
                connection.endPoint == null)
                continue;

            // Find the actual spatial objects.
            SpatialObjectProperties startProperties =
                connection.startPoint.GetComponentInParent<SpatialObjectProperties>();

            SpatialObjectProperties endProperties =
                connection.endPoint.GetComponentInParent<SpatialObjectProperties>();

            if (startProperties == null || endProperties == null)
            {
                Debug.LogWarning("Connection endpoint is not a spatial object.");
                continue;
            }

            GameObject start = startProperties.gameObject;
            GameObject end = endProperties.gameObject;

            // Ignore objects outside this workspace.
            if (!objectIDs.ContainsKey(start) ||
                !objectIDs.ContainsKey(end))
            {
                Debug.LogWarning(
                    "Connection objects not found in exporter: " +
                    start.name + " -> " + end.name
                );

                continue;
            }

            string startID = objectIDs[start];
            string endID = objectIDs[end];

            string relationshipKey = startID + "_" + endID;

            if (exportedRelationships.Contains(relationshipKey))
                continue;

            exportedRelationships.Add(relationshipKey);

            // Export connection.
            SpatialConnectionData connectionData =
                new SpatialConnectionData();

            connectionData.fromId = startID;
            connectionData.toId = endID;
            connectionData.relationship = "contains";

            project.connections.Add(connectionData);

            Debug.Log(
                "Exported Connection: " +
                start.name + " -> " + end.name
            );

            // Identify Class and its connected object.
            GameObject classObject = null;
            GameObject childObject = null;

            if (start.name.StartsWith("Class_"))
            {
                classObject = start;
                childObject = end;
            }
            else if (end.name.StartsWith("Class_"))
            {
                classObject = end;
                childObject = start;
            }

            if (classObject == null || childObject == null)
                continue;

            string classID = objectIDs[classObject];

            if (!classLookup.ContainsKey(classID))
                continue;

            SpatialClassData targetClass = classLookup[classID];

            SpatialObjectProperties childProperties =
                childObject.GetComponent<SpatialObjectProperties>();

            if (childProperties == null)
                continue;

            // EXPORT VARIABLES.
            if (childObject.name.StartsWith("Variable_"))
            {
                SpatialVariableData variable =
                    new SpatialVariableData();

                variable.name =
                    string.IsNullOrEmpty(childProperties.variableName)
                    ? childObject.name
                    : childProperties.variableName;

                variable.type =
                    string.IsNullOrEmpty(childProperties.dataType)
                    ? "int"
                    : childProperties.dataType;

                variable.defaultValue = childProperties.defaultValue;
                variable.accessModifier = "private";

                targetClass.variables.Add(variable);

                Debug.Log("Exported Variable: " + variable.name);
            }

            // EXPORT METHODS.
            else if (childObject.name.StartsWith("Method_"))
            {
                SpatialMethodData method =
                    new SpatialMethodData();

                method.name =
                    string.IsNullOrEmpty(childProperties.methodName)
                    ? childObject.name
                    : childProperties.methodName;

                method.returnType =
                    string.IsNullOrEmpty(childProperties.returnType)
                    ? "void"
                    : childProperties.returnType;

                method.accessModifier = "public";

                method.parameters = ParseParameters(
                    childProperties.parameters
                );

                targetClass.methods.Add(method);

                Debug.Log("Exported Method: " + method.name);
            }
        }

        Debug.Log(
            "Final export: " +
            project.classes.Count + " classes, " +
            project.connections.Count + " connections"
        );

        return FinishExport(project);
    }

    private List<SpatialParameterData> ParseParameters(
        string parameterText)
    {
        List<SpatialParameterData> result =
            new List<SpatialParameterData>();

        if (string.IsNullOrWhiteSpace(parameterText))
            return result;

        string[] parameters = parameterText.Split(',');

        foreach (string parameter in parameters)
        {
            string[] parts = parameter.Trim().Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (parts.Length >= 2)
            {
                SpatialParameterData data =
                    new SpatialParameterData();

                data.type = parts[0];
                data.name = parts[1];

                result.Add(data);
            }
        }

        return result;
    }

    private SpatialProjectData FinishExport(SpatialProjectData project)
    {
        Debug.Log("Spatial Project Exported!");
        Debug.Log(JsonUtility.ToJson(project, true));

        return project;
    }

    [ContextMenu("Export Spatial Project")]
    public string ExportToJson()
    {
        SpatialProjectData project = ExportProject();

        return JsonUtility.ToJson(project, true);
    }

    [ContextMenu("Export And Validate")]
    public void ExportAndValidate()
    {
        SpatialBackendConnector connector =
            GetComponent<SpatialBackendConnector>();

        if (connector == null)
        {
            Debug.LogError(
                "Spatial Backend Connector not found!"
            );
            return;
        }

        connector.ExportAndValidate();
    }
}