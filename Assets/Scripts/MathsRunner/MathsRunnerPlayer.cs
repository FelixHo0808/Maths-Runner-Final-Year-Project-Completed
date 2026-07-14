using UnityEngine;

public class MathsRunnerPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float rotationSpeed = 15f;

    [Header("Jump & Gravity")]
    public bool enableJump = true;
    public float jumpVelocity = 8f;
    public float gravity = 20f;
    [Tooltip("How far below the player we check for ground.")]
    public float groundedRayDistance = 0.25f;

    [Header("Ground Detection")]
    public LayerMask groundMask = ~0;

    [Header("Ground Detection Tuning")]
    [Tooltip("Uses a sphere-cast instead of a thin ray for more reliable grounding.")]
    public bool useSphereCast = true;
    [Range(0.1f, 1f)]
    public float sphereCastRadiusFactor = 0.95f;
    [Tooltip("Small padding so we don't miss ground due to floating-point/penetration.")]
    public float groundedSkinWidth = 0.02f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private bool inputEnabled = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        if (rb == null)
        {
            Debug.LogError($"{nameof(MathsRunnerPlayer)} requires a Rigidbody.");
            enabled = false;
            return;
        }

        if (capsule == null)
        {
            Debug.LogError($"{nameof(MathsRunnerPlayer)} requires a CapsuleCollider.");
            enabled = false;
            return;
        }

        // Let the player move freely in the world, but don't allow physical rotation.
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false; // We apply custom gravity in FixedUpdate.

        // If someone set the mask to nothing in the Inspector, jumping will never work.
        if (groundMask.value == 0)
            groundMask = ~0;
    }

    private void Update()
    {
        if (!inputEnabled) return;

        if (enableJump && Input.GetKeyDown(KeyCode.Space))
            TryJump();
    }

    private void FixedUpdate()
    {
        // During UI freeze, also kill horizontal velocity so it doesn't "resume" sliding.
        if (!inputEnabled)
        {
            var v = rb.linearVelocity;
            v.x = 0f;
            v.z = 0f;
            rb.linearVelocity = v;
            return;
        }

        var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f)
            input.Normalize();

        // Move relative to camera (3rd-person style): forward/back/left/right.
        var cam = Camera.main;
        Vector3 forward = cam != null ? cam.transform.forward : transform.forward;
        Vector3 right = cam != null ? cam.transform.right : transform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = (forward * input.y) + (right * input.x);
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            // Smoothly rotate to face movement direction.
            var targetRot = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
        }

        Vector3 vel = rb.linearVelocity;
        vel.x = moveDir.x * moveSpeed;
        vel.z = moveDir.z * moveSpeed;
        rb.linearVelocity = vel;

        // Gravity: keep custom so movement feels consistent with Rigidbody velocity changes.
        if (IsGrounded() && vel.y < 0f)
            vel.y = -2f; // small "stick to ground"
        else
            vel.y -= gravity * Time.fixedDeltaTime;
        rb.linearVelocity = vel;
    }

    private void TryJump()
    {
        if (!IsGrounded()) return;

        var v = rb.linearVelocity;
        v.y = jumpVelocity;
        rb.linearVelocity = v;
    }

    private bool IsGrounded()
    {
        if (capsule == null) return false;

        // Use bounds so this works with scaled capsules too.
        var bounds = capsule.bounds;
        Vector3 origin = bounds.center;
        origin.y = bounds.min.y + groundedSkinWidth;

        float radius = Mathf.Max(0.01f, Mathf.Min(bounds.extents.x, bounds.extents.z) * sphereCastRadiusFactor);
        float distance = groundedRayDistance + groundedSkinWidth;

        if (useSphereCast)
        {
            RaycastHit hit;
            return Physics.SphereCast(
                origin,
                radius,
                Vector3.down,
                out hit,
                distance,
                groundMask,
                QueryTriggerInteraction.Ignore);
        }

        return Physics.Raycast(origin, Vector3.down, distance, groundMask, QueryTriggerInteraction.Ignore);
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    public void ResetToStart(float startY)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        var p = rb.position;
        p.y = startY;
        rb.position = p;
    }
}

