using UnityEngine;
using TMPro;

public class ReloadTextFollow : MonoBehaviour
{
    private Camera mainCamera;
    private RectTransform reloadTextRect;

    private void Start()
    {
        mainCamera = Camera.main;
        reloadTextRect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (mainCamera != null && reloadTextRect != null)
        {
            // Lower the reload text a bit (from 0.9f to 0.75f)
            Vector3 screenPosition = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.63f, mainCamera.nearClipPlane));
            reloadTextRect.position = new Vector3(screenPosition.x, screenPosition.y, 0);
        }
    }
}


