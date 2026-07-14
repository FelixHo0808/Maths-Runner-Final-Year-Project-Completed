using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CharacterController))]
public class MRRunnerPlayer : MonoBehaviour
{
    [Header("Forward Run")]
    public float forwardSpeed = 8f;
    [SerializeField] private float speedMultiplier = 1f;

    [Header("Lanes")]
    public float laneWidth = 2.5f;
    public int laneCount = 3;
    public float laneSwitchSpeed = 10f;

    [Header("Jump & Slide")]
    public float jumpHeight = 2.2f;
    public float gravity = -25f;
    public float slideDuration = 1.0f;

    private Animator anim;

    [Header("Controls")]
    public bool useSwipeControls = false;

    [Header("Input")]
    public KeyCode leftKey = KeyCode.LeftArrow;
    public KeyCode rightKey = KeyCode.RightArrow;
    public KeyCode jumpKey = KeyCode.UpArrow;
    public KeyCode slideKey = KeyCode.DownArrow;

    [Header("Touch")]
    public float swipeMinPixels = 80f;

    private CharacterController controller;
    private int currentLane;
    private float verticalVelocity;
    private bool inputEnabled = true;
    private Vector2 touchStart;
    private bool touchTracking;

    private bool isSliding;
    private float slideTimer;

    [Header("Footstep Settings")]
    public float footstepInterval = 0.7f;
    private float footstepTimer;

    public int CurrentLane => currentLane;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        currentLane = laneCount / 2;
    }

    private void Update()
    {
        if (!inputEnabled) return;

        HandleKeyboard();
        HandleTouchSwipe();
        HandlePlayerTap();
        HandleSlideTimer();
        HandleFootstep();

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.unscaledDeltaTime;

        float runSpeed = forwardSpeed * speedMultiplier;
        Vector3 pos = transform.position;
        float targetX = LaneToX(currentLane);

        float moveX = (targetX - pos.x) * laneSwitchSpeed * Time.unscaledDeltaTime;
        float moveY = verticalVelocity * Time.unscaledDeltaTime;
        float moveZ = runSpeed * Time.deltaTime;

        Vector3 move = new Vector3(moveX, moveY, moveZ);
        controller.Move(move);
    }

    private void HandleFootstep()
    {
        // Only play footsteps when grounded and not sliding
        if (controller.isGrounded && !isSliding)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                if (AudioManager.instance != null)
                {
                    // Generate a random pitch to make steps sound organic
                    float randomPitch = Random.Range(0.85f, 1.15f);
                    AudioManager.instance.PlaySFX(AudioManager.instance.footstep, randomPitch);
                }
                
                // Add slight timing variation so the rhythm isn't perfectly robotic
                footstepTimer = footstepInterval + Random.Range(-0.05f, 0.05f);
            }
        }
        else
        {
            // Reset timer when airborne so footstep plays immediately on landing
            footstepTimer = 0f;
        }
    }

    private void HandlePlayerTap()
    {
        // 1. Prevent clicking through UI panels! (Like your Question Panel)
        if (EventSystem.current != null)
        {
            // Check for Mobile Touches hitting UI
            if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                return;
            // Check for PC Mouse hitting UI
            else if (EventSystem.current.IsPointerOverGameObject())
                return;
        }

        // 2. Changed to "GetMouseButtonDown" so it only triggers EXACTLY once per tap, 
        // instead of spamming 60 times a second if you hold your finger down.
        if (Input.GetMouseButtonDown(0))
        {
            if (Camera.main != null)
            {
                // 3. Shoot an invisible 3D laser from the camera to where you tapped
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                // 4. If the laser hits a physical object in the game...
                if(Physics.Raycast(ray, out hit, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    // 5. Check if the exact object we hit was the Player (or its child arms/legs)
                    if (hit.transform == this.transform || hit.transform.IsChildOf(this.transform))
                    {
                        MRMiniGameManager.Instance?.Button_TapSlow();
                    }
                }
            }
        }
    }

    private void HandleKeyboard()
    {
        if (Input.GetKeyDown(leftKey) || Input.GetKeyDown(KeyCode.A)) MoveLane(-1);
        if (Input.GetKeyDown(rightKey) || Input.GetKeyDown(KeyCode.D)) MoveLane(1);

        if ((Input.GetKeyDown(jumpKey) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && controller.isGrounded)
            TryJump();

        if ((Input.GetKeyDown(slideKey) || Input.GetKeyDown(KeyCode.S)) && controller.isGrounded && !isSliding)
            TrySlide();
    }

    private void HandleTouchSwipe()
    {
        if (!useSwipeControls) return;

        if (Input.touchCount == 0)
        {
            touchTracking = false;
            return;
        }

        var t = Input.GetTouch(0);

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId))
            return;

        if (t.phase == TouchPhase.Began)
        {
            touchStart = t.position;
            touchTracking = true;
        }
        else if (t.phase == TouchPhase.Ended && touchTracking)
        {
            float dx = t.position.x - touchStart.x;
            float dy = t.position.y - touchStart.y;

            if (Mathf.Abs(dx) > Mathf.Abs(dy))
            {
                if (dx > swipeMinPixels) MoveLane(1);
                else if (dx < -swipeMinPixels) MoveLane(-1);
            }
            else
            {
                if (dy > swipeMinPixels && controller.isGrounded) TryJump();
                else if (dy < -swipeMinPixels && controller.isGrounded && !isSliding) TrySlide();
            }
            touchTracking = false;
        }
    }

    private void TryJump()
    {
        if (isSliding) StopSlide();
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        if (anim != null) anim.SetTrigger("JumpTrigger");

        // Jump SFX and Trigger Audio Ducking (BGM goes quiet)
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.jump, 1f);
            AudioManager.instance.TriggerAudioDucking();
        }
    }

    private void TrySlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        transform.localScale = new Vector3(1f, 0.5f, 1f);

        // Crouch/Slide SFX and Trigger Audio Ducking (BGM goes quiet)
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.crouch, 0.9f);
            AudioManager.instance.TriggerAudioDucking();
        }
    }

    private void HandleSlideTimer()
    {
        if (isSliding)
        {
            slideTimer -= Time.unscaledDeltaTime;
            if (slideTimer <= 0) StopSlide();
        }
    }

    private void StopSlide()
    {
        isSliding = false;
        transform.localScale = new Vector3(1f, 1f, 1f);
    }

    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!inputEnabled) return;
        if (hit.collider != null && hit.collider.GetComponent<MRObstacle>() != null)
        {
            MRMiniGameManager.Instance?.OnPlayerHitObstacle();
            Destroy(hit.collider.transform.parent.gameObject);
        }
    }

    public void ApplySpeedMultiplier(float mult) { speedMultiplier = Mathf.Max(0.6f, mult); }
    public void SetInputEnabled(bool enabled) { inputEnabled = enabled; }

    public void ResetPlayer(Vector3 startPosition)
    {
        currentLane = laneCount / 2;
        verticalVelocity = 0f;
        speedMultiplier = 1f;
        footstepTimer = 0f;
        StopSlide();

        if (controller != null) controller.enabled = false;
        transform.position = startPosition;
        if (controller != null) controller.enabled = true;
    }

    private void MoveLane(int dir)
    {
        currentLane = Mathf.Clamp(currentLane + dir, 0, laneCount - 1);
    }

    public float LaneToX(int lane)
    {
        return (lane - ((laneCount - 1) * 0.5f)) * laneWidth;
    }

    public void Button_MoveLeft()
    {
        if (!inputEnabled) return;
        MoveLane(-1);
    }

    public void Button_MoveRight()
    {
        if (!inputEnabled) return;
        MoveLane(1);
    }

    public void Button_Jump()
    {
        if (!inputEnabled) return;
        if (controller.isGrounded) TryJump();
    }

    public void Button_Crouch()
    {
        if (!inputEnabled) return;
        if (controller.isGrounded && !isSliding) TrySlide();
    }
}