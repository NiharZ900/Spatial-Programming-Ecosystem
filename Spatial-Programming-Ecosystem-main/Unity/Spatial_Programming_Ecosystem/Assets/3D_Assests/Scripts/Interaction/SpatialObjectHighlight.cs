using UnityEngine;

public class SpatialObjectHighlight : MonoBehaviour
{
    private Renderer[] objectRenderers;
    private MaterialPropertyBlock propertyBlock;

    public Color highlightColor = Color.yellow;

    void Awake()
    {
        objectRenderers = GetComponentsInChildren<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    public void SetHighlight(bool active)
    {
        foreach (Renderer renderer in objectRenderers)
        {
            if (active)
            {
                renderer.GetPropertyBlock(propertyBlock);

                propertyBlock.SetColor(
                    "_BaseColor",
                    highlightColor
                );

                renderer.SetPropertyBlock(propertyBlock);
            }
            else
            {
                renderer.SetPropertyBlock(null);
            }
        }
    }
}