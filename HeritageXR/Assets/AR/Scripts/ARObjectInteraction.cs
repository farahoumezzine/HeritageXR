using UnityEngine;

public class ARObjectInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float rotationSpeed = 0.2f;
    public float zoomSpeed = 0.005f;
    public float minScale = 0.05f; // Minimum size (5cm)
    public float maxScale = 0.5f;  // Maximum size (50cm)

    private void Update()
    {
        // --- 1. ROTATION (One Finger) ---
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                // Rotate around Y axis (Left/Right) based on finger movement
                // We multiply by -1 to make the movement feel natural (drag to spin)
                float rotX = touch.deltaPosition.x * rotationSpeed * -1;

                // Optional: Rotate Up/Down too? Usually for paintings, just Y is better.
                // transform.Rotate(touch.deltaPosition.y * rotationSpeed, 0, 0, Space.World);

                transform.Rotate(0, rotX, 0, Space.Self);
            }
        }

        // --- 2. ZOOM (Two Fingers - Pinch) ---
        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            // Find the position in the previous frame of each touch.
            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            // Find the magnitude of the vector (the distance) between the touches in each frame.
            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

            // Find the difference in the distances between each frame.
            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            // Calculate new scale
            float scaleChange = deltaMagnitudeDiff * zoomSpeed;
            Vector3 currentScale = transform.localScale;

            // Apply scale (inverted because pinch-in usually means shrink)
            float newScaleVal = currentScale.x - scaleChange;

            // Clamp the scale so it doesn't disappear or get too huge
            newScaleVal = Mathf.Clamp(newScaleVal, minScale, maxScale);

            transform.localScale = new Vector3(newScaleVal, newScaleVal, newScaleVal);
        }
    }
}
