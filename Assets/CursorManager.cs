using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D customCursor; // Drag your cursor texture here in the Inspector!
    public Vector2 hotSpot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;

    void Awake()
    {
        Cursor.SetCursor(customCursor, hotSpot, cursorMode);
    }
}