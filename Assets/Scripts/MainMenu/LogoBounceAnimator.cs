using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Math Runner - Logo Bounce Animator
/// Makes the MATH RUNNER title bounce and shimmer on the main menu.
/// Attach to the LogoContainer GameObject.
/// </summary>
public class LogoBounceAnimator : MonoBehaviour
{
    [Header("─── References ───")]
    public RectTransform mathText;
    public RectTransform runnerText;

    [Header("─── Intro Drop ───")]
    public float introDropHeight = 300f;
    public float introDuration = 0.7f;
    public AnimationCurve introCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("─── Idle Float ───")]
    public float floatAmplitude = 12f;
    public float floatFrequency = 0.6f;

    [Header("─── Color Shimmer ───")]
    public bool shimmerEnabled = true;
    public Color shimmerColor1 = new Color(1f, 0.86f, 0.2f);
    public Color shimmerColor2 = new Color(1f, 0.55f, 0.1f);
    public float shimmerSpeed = 1.2f;

    // ──────────────────────────────────────────────────
    private Vector2 mathBasePos;
    private Vector2 runnerBasePos;
    private bool introComplete = false;
    private TextMeshProUGUI mathTMP;
    private TextMeshProUGUI runnerTMP;

    void Start()
    {
        if (mathText == null) mathText = transform.GetChild(0) as RectTransform;
        if (runnerText == null && transform.childCount > 1) runnerText = transform.GetChild(1) as RectTransform;
        if (mathText != null) mathTMP = mathText.GetComponent<TextMeshProUGUI>();
        if (runnerText != null) runnerTMP = runnerText.GetComponent<TextMeshProUGUI>();

        mathBasePos = mathText != null ? mathText.anchoredPosition : Vector2.zero;
        runnerBasePos = runnerText != null ? runnerText.anchoredPosition : Vector2.zero;

        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // Start positions off-screen (above)
        if (mathText != null) mathText.anchoredPosition = mathBasePos + Vector2.up * introDropHeight;
        if (runnerText != null) runnerText.anchoredPosition = runnerBasePos + Vector2.up * introDropHeight * 0.6f;

        float elapsed = 0f;
        while (elapsed < introDuration)
        {
            elapsed += Time.deltaTime;
            float t = introCurve.Evaluate(Mathf.Clamp01(elapsed / introDuration));

            if (mathText != null)
                mathText.anchoredPosition = Vector2.Lerp(
                    mathBasePos + Vector2.up * introDropHeight, mathBasePos, t);

            if (runnerText != null)
                runnerText.anchoredPosition = Vector2.Lerp(
                    runnerBasePos + Vector2.up * introDropHeight * 0.6f, runnerBasePos, t);

            yield return null;
        }

        // Overshoot bounce
        float bounceTime = 0.18f;
        float bounceAmt = 20f;
        elapsed = 0f;
        while (elapsed < bounceTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Sin(Mathf.PI * elapsed / bounceTime);
            if (mathText != null)
                mathText.anchoredPosition = mathBasePos + Vector2.down * bounceAmt * t;
            if (runnerText != null)
                runnerText.anchoredPosition = runnerBasePos + Vector2.down * bounceAmt * 0.7f * t;
            yield return null;
        }

        if (mathText != null) mathText.anchoredPosition = mathBasePos;
        if (runnerText != null) runnerText.anchoredPosition = runnerBasePos;
        introComplete = true;
    }

    void Update()
    {
        if (!introComplete) return;

        // Gentle float
        float floatOffset = Mathf.Sin(Time.time * floatFrequency * Mathf.PI * 2f) * floatAmplitude;
        if (mathText != null)
            mathText.anchoredPosition = mathBasePos + Vector2.up * floatOffset;
        if (runnerText != null)
            runnerText.anchoredPosition = runnerBasePos + Vector2.up * floatOffset * 0.7f;

        // Color shimmer on MATH text
        if (shimmerEnabled)
        {
            float t = (Mathf.Sin(Time.time * shimmerSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
            Color shimmerColor = Color.Lerp(shimmerColor1, shimmerColor2, t);

            if (mathTMP != null) mathTMP.color = shimmerColor;
            if (runnerTMP != null) runnerTMP.color = shimmerColor;
        }
    }
}
