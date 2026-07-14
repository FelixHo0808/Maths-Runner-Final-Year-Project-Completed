using UnityEngine;

public class MathsRunnerBootstrap : MonoBehaviour
{
    [Header("Scene Setup")]
    public float playerStartY = 1.0f;
    // Local-space offset from the player (0,6,-10) = behind + above.
    public Vector3 cameraOffset = new Vector3(0f, 6f, -10f);
    public float cameraFollowSmooth = 5f;

    [Header("Mouse Look Camera")]
    public bool enableMouseLook = true;
    public float mouseSensitivity = 3.0f;
    public float minPitch = -20f;
    public float maxPitch = 60f;
    public bool requireRightMouseButton = false; // hold RMB to look
    public bool lockCursor = false;

    private float yaw;
    private float pitch;

    [Header("Ground")]
    public float groundScale = 10f;

    [Header("Debug")]
    public bool createPrimitivesIfMissing = true;

    private MathsRunnerGameManager gm;
    private MathsRunnerPlayer player;
    private MathsRunnerObstacleSpawner spawner;
    private Transform cam;

    private void Awake()
    {
        cam = Camera.main != null ? Camera.main.transform : null;
    }

    private void Start()
    {
        // If a game manager already exists, don't create duplicates.
        gm = MathsRunnerGameManager.Instance;
        if (gm == null)
        {
            var gmObj = new GameObject("MathsRunnerGameManager");
            gm = gmObj.AddComponent<MathsRunnerGameManager>();
            spawner = gmObj.AddComponent<MathsRunnerObstacleSpawner>();
        }
        else
        {
            spawner = gm.spawner;
        }

        if (createPrimitivesIfMissing)
        {
            SetupGroundIfMissing();
            SetupPlayerIfMissing();
        }

        if (player != null && spawner != null)
        {
            gm.Register(player, spawner);
            gm.StartNewRun();
        }

        if (cam != null)
        {
            // Initialize yaw/pitch based on current camera rotation.
            var e = cam.transform.rotation.eulerAngles;
            yaw = e.y;
            pitch = e.x;
            // Convert pitch from 0..360 into -180..180 range for clamping.
            if (pitch > 180f) pitch -= 360f;
        }

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void SetupGroundIfMissing()
    {
        // Create a simple floor plane. We'll keep it on Y=0.
        var ground = GameObject.Find("Ground");
        if (ground != null) return;

        ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(groundScale, 1f, groundScale);
    }

    private void SetupPlayerIfMissing()
    {
        player = FindAnyObjectByType<MathsRunnerPlayer>();
        if (player != null) return;

        var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        capsule.name = "Player";
        capsule.transform.position = new Vector3(0f, playerStartY, 0f);

        var rb = capsule.GetComponent<Rigidbody>();
        if (rb == null) rb = capsule.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.05f;

        // Keep capsule collider as-is.
        capsule.GetComponent<Collider>().isTrigger = false;

        player = capsule.AddComponent<MathsRunnerPlayer>();
        player.ResetToStart(playerStartY);
    }

    private void Update()
    {
        if (cam == null || player == null) return;

        if (enableMouseLook)
        {
            bool allowLook = !requireRightMouseButton || Input.GetMouseButton(1);
            if (allowLook)
            {
                yaw += Input.GetAxisRaw("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
        }

        // Orbit the camera around the player using yaw/pitch.
        var rot = Quaternion.Euler(pitch, yaw, 0f);
        var targetPos = player.transform.position + rot * cameraOffset;

        cam.position = Vector3.Lerp(cam.position, targetPos, cameraFollowSmooth * Time.deltaTime);
        cam.LookAt(player.transform.position + Vector3.up * 1.2f);
    }
}

