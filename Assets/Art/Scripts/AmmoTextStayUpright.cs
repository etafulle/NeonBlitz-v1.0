using UnityEngine;
using TMPro;

public class AmmoTextFollow : MonoBehaviour
{
    private Camera mainCamera;
    private RectTransform ammoTextRect;

    private void Start()
    {
        mainCamera = Camera.main;
        ammoTextRect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (mainCamera != null && ammoTextRect != null)
        {
           
            Vector3 screenPosition = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.63f, mainCamera.nearClipPlane));
            ammoTextRect.position = new Vector3(screenPosition.x -10, screenPosition.y -7 );
        }
    }
}


