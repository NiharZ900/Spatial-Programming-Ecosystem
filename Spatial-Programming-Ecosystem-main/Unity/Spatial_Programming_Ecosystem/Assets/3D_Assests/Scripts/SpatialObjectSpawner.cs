using UnityEngine;

public class SpatialObjectSpawner : MonoBehaviour
{
    [Header("Spatial Object Prefabs")]
    public GameObject classPrefab;
    public GameObject methodPrefab;
    public GameObject variablePrefab;
    public GameObject databasePrefab;

    [Header("Workspace")]
    public Transform workspace;
    public float spawnSpacing = 3f;
    public float spawnHeight = 0f;

    private int classCount = 0;
    private int methodCount = 0;
    private int variableCount = 0;
    private int databaseCount = 0;

    private Vector3 nextSpawnPosition;

    void Start()
    {
        nextSpawnPosition = Vector3.zero;
    }

    public void CreateClass()
    {
        SpawnObject(classPrefab, "Class", ref classCount);
    }

    public void CreateMethod()
    {
        SpawnObject(methodPrefab, "Method", ref methodCount);
    }

    public void CreateVariable()
    {
        SpawnObject(variablePrefab, "Variable", ref variableCount);
    }

    public void CreateDatabase()
    {
        SpawnObject(databasePrefab, "Database", ref databaseCount);
    }

    private void SpawnObject(
        GameObject prefab,
        string objectType,
        ref int objectCount)
    {
        if (prefab == null)
        {
            Debug.LogError(objectType + " prefab is not assigned!");
            return;
        }

        if (workspace == null)
        {
            Debug.LogError("Workspace is not assigned!");
            return;
        }

        objectCount++;

        Vector3 spawnPosition =
            workspace.position +
            new Vector3(
                nextSpawnPosition.x,
                spawnHeight,
                nextSpawnPosition.z
            );

        GameObject newObject = Instantiate(
            prefab,
            spawnPosition,
            prefab.transform.rotation,
            workspace
        );

        newObject.name = objectType + "_" + objectCount;

        if (newObject.GetComponent<SpatialObjectHighlight>() == null)
        {
            newObject.AddComponent<SpatialObjectHighlight>();
        }

        if (newObject.GetComponent<SpatialObjectProperties>() == null)
        {
            newObject.AddComponent<SpatialObjectProperties>();
        }

        Debug.Log(objectType + " created successfully: " + newObject.name);

        nextSpawnPosition.x += spawnSpacing;

        if (nextSpawnPosition.x >= spawnSpacing * 4)
        {
            nextSpawnPosition.x = 0;
            nextSpawnPosition.z += spawnSpacing;
        }
    }
}