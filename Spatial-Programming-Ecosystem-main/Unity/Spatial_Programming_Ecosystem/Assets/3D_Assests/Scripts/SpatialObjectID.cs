using UnityEngine;
using System;

public class SpatialObjectID : MonoBehaviour
{
    [SerializeField]
    private string objectID;

    public string ObjectID => objectID;

    private void Awake()
    {
        GenerateID();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        GenerateID();
    }
#endif

    private void GenerateID()
    {
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = Guid.NewGuid().ToString();
        }
    }
}