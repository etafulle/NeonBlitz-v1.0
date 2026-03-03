using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    public Transform layerTransform;
    public float scrollSpeed;
}

public class ParallaxScroller : MonoBehaviour
{
    public ParallaxLayer[] layers;

    void Update()
    {
        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
            {
                // Moves each layer using unscaled time to support paused menus
                layer.layerTransform.position += new Vector3(
                    layer.scrollSpeed * Time.unscaledDeltaTime,
                    0f,
                    0f
                );
            }
        }
    }
}




