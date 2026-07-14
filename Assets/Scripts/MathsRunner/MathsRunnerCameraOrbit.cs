using UnityEngine;

/// <summary>
/// Simple mouse-look camera orbit around a target (player).
/// Attach this to your Main Camera.
/// </summary>
public class MathsRunnerCameraOrbit : MonoBehaviour
{
    public Transform target;

    [Header("Orbit")]
    public Vector3 cameraOffsetLocal = new Vector3(0f, 6f, -10f);
    public float followSmooth = 5f;
    public float mouseSensitivity = 3.0f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    [Header("Look Input")]
    public bool requireRightMouseButton = false;
    public bool lockCursor = false;

    private float yaw;
    private float pitch;

    private void Start()
    {
        if (target == null)
        {
            var player = FindAnyObjectByType<MathsRunnerPlayer>();
            if (player != null) target = player.transform;
        }

        var e = transform.rotation.eulerAngles;
        yaw = e.y;
        pitch = e.x;
        if (pitch > 180f) pitch -= 360f;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        if (target == null) return;

        bool allowLook = !requireRightMouseButton || Input.GetMouseButton(1);
        if (allowLook)
        {
            yaw += Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // Build rotation from yaw/pitch, then position camera relative to target.
        var rot = Quaternion.Euler(pitch, yaw, 0f);
        var desiredPos = target.position + rot * cameraOffsetLocal;

        transform.position = Vector3.Lerp(transform.position, desiredPos, followSmooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }
}

