using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnerTest : MonoBehaviour
{
    public SpatialObjectSpawner spawner;

    void Update()
    {
        if (Keyboard.current == null || spawner == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            spawner.CreateClass();

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            spawner.CreateMethod();

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            spawner.CreateVariable();

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            spawner.CreateDatabase();
    }
}