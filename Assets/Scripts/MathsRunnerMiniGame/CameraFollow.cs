using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -10);
    public float smoothSpeed = 0.125f;
    private Vector3 currentVelocity = Vector3.zero;

    // We will use this to remember your perfect camera angle
    private Quaternion lockedRotation;
    private bool isRotationLocked = false;

    public void SnapToTarget()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            currentVelocity = Vector3.zero;

            // Calculate your original perfect angle
            transform.LookAt(target);

            // THE FIX: Lock this exact angle in so it never shakes!
            lockedRotation = transform.rotation;
            isRotationLocked = true;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Use your original SmoothDamp for the buttery smooth movement
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothSpeed);

        // THE FIX: Override only the Z-axis (forward movement) so it perfectly tracks the player's speed
        smoothedPosition.z = desiredPosition.z;

        transform.position = smoothedPosition;

        // Instead of calculating LookAt every frame (which causes jitter), use the locked rotation
        if (isRotationLocked)
        {
            transform.rotation = lockedRotation;
        }
        else
        {
            transform.LookAt(target);
        }
    }
}