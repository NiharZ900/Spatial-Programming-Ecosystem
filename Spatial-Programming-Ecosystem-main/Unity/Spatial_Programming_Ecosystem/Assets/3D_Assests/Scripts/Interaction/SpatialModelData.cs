using System;
using System.Collections.Generic;

[Serializable]
public class SpatialProjectData
{
    public string projectName = "SpatialProject";
    public List<SpatialClassData> classes = new List<SpatialClassData>();
    public List<SpatialConnectionData> connections = new List<SpatialConnectionData>();
}

[Serializable]
public class SpatialClassData
{
    public string id;
    public string name;

    public List<SpatialVariableData> variables = new List<SpatialVariableData>();
    public List<SpatialMethodData> methods = new List<SpatialMethodData>();
}

[Serializable]
public class SpatialVariableData
{
    public string name;
    public string type;
    public string defaultValue;
    public string accessModifier;
}

[Serializable]
public class SpatialMethodData
{
    public string name;
    public string returnType;
    public string accessModifier;
    public List<SpatialParameterData> parameters = new List<SpatialParameterData>();
}

[Serializable]
public class SpatialParameterData
{
    public string name;
    public string type;
}

[Serializable]
public class SpatialConnectionData
{
    public string fromId;
    public string toId;
    public string relationship;
}