using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Math Runner - Button Scale Animator
/// Adds satisfying pop/bounce animation to any UI button.
/// Attach to each button GameObject alongside the Unity Button component.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ButtonScaleAnimator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [Header("─── Hover ───")]
    public float hoverScale = 1.08f;
    public float hoverSpeed = 8f;

    [Header("─── Press ───")]
    public float pressScale = 0.92f;
    public float releaseBounceMult = 1.12f;
    public float bounceSpeed = 16f;

    [Header("─── Idle Bob ───")]
    public bool idleBob = true;
    public float bobAmplitude = 0.012f;
    public float bobFrequency = 1.4f;

    // ──────────────────────────────────────────────────
    private RectTransform rt;
    private Vector3 baseScale;
    private float targetScale = 1f;
    private float currentScale = 1f;
    private bool isHovered = false;
    private bool isPressed = false;
    private float bobOffset;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        baseScale = rt.localScale;
        bobOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        // Idle bob (only when not hovered/pressed)
        float bobMult = 1f;
        if (idleBob && !isHovered && !isPressed)
            bobMult = 1f + Mathf.Sin((Time.time * bobFrequency + bobOffset) * Mathf.PI * 2f) * bobAmplitude;

        float speed = isPressed ? bounceSpeed : hoverSpeed;
        currentScale = Mathf.Lerp(currentScale, targetScale, Time.deltaTime * speed);
        rt.localScale = baseScale * currentScale * bobMult;
    }

    void OnDisable()
    {
        // Reset everything to normal when the panel is hidden
        isHovered = false;
        isPressed = false;
        targetScale = 1f;
        currentScale = 1f;

        if (rt != null)
        {
            rt.localScale = baseScale;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        targetScale = hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
        targetScale = 1f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        targetScale = pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        // Overshoot bounce
        StartCoroutine(BounceRelease());
    }

    private IEnumerator BounceRelease()
    {
        targetScale = releaseBounceMult;
        yield return new WaitForSeconds(0.08f);
        targetScale = isHovered ? hoverScale : 1f;
    }
}
