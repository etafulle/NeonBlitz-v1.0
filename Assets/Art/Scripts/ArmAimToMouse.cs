using UnityEngine;

public class ArmAimNoFlip : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private SpriteRenderer armSprite;

    [Header("Tuning")]
    [SerializeField] private float angleOffset = 0f; // set to 90/-90/180 if needed
    [SerializeField] private bool limitToFrontHalf = true; // prevents aiming behind player

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (armSprite == null) armSprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0f;

        Vector2 dir = mouse - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + angleOffset;

        // Optional: keep the arm aiming only in front of the character
        // (stops it from wrapping behind the back)
        if (limitToFrontHalf)
        {
            angle = Mathf.Clamp(angle, -90f, 90f);
        }

        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Keep arm sprite from going upside down visually
        if (armSprite != null)
        {
            armSprite.flipY = (angle > 90f || angle < -90f);
        }
    }
}