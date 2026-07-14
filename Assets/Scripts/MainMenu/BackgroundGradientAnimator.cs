using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Math Runner - Background Gradient Animator
/// Creates a slow animated gradient that shifts between deep purple shades,
/// giving the menu a "living" cosmic feel without requiring a shader.
/// Attach to the BackgroundGradient Image GameObject.
/// </summary>
[RequireComponent(typeof(Image))]
public class BackgroundGradientAnimator : MonoBehaviour
{
    [Header("─── Gradient Colors ───")]
    public Color colorA = new Color(0.094f, 0.071f, 0.200f); // Deep purple
    public Color colorB = new Color(0.050f, 0.120f, 0.280f); // Deep blue-purple
    public Color colorC = new Color(0.150f, 0.060f, 0.180f); // Rich violet

    [Header("─── Pulse Settings ───")]
    [Tooltip("How fast the background color cycles")]
    public float cycleSpeed = 0.18f;

    [Header("─── Star Twinkle ───")]
    public bool spawnStars = true;
    public int starCount = 40;
    [Range(0.01f, 0.1f)] public float starMinAlpha = 0.02f;
    [Range(0.05f, 0.8f)] public float starMaxAlpha = 0.15f;

    // ──────────────────────────────────────────────────
    private Image bg;
    private float t = 0f;

    // Star data
    private struct StarDot
    {
        public RectTransform rect;
        public Image img;
        public float twinkleOffset;
        public float twinkleSpeed;
        public float baseAlpha;
    }
    private StarDot[] stars;

    void Awake()
    {
        bg = GetComponent<Image>();
    }

    void Start()
    {
        if (spawnStars) SpawnStars();
    }

    void Update()
    {
        t += Time.deltaTime * cycleSpeed;

        // Ping-pong between colorA→B→C→A
        float phase = Mathf.Repeat(t, 3f);
        Color blended;
        if (phase < 1f)
            blended = Color.Lerp(colorA, colorB, Mathf.SmoothStep(0f, 1f, phase));
        else if (phase < 2f)
            blended = Color.Lerp(colorB, colorC, Mathf.SmoothStep(0f, 1f, phase - 1f));
        else
            blended = Color.Lerp(colorC, colorA, Mathf.SmoothStep(0f, 1f, phase - 2f));

        bg.color = blended;

        // Animate stars
        if (stars != null)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                float a = stars[i].baseAlpha +
                    Mathf.Sin((Time.time * stars[i].twinkleSpeed + stars[i].twinkleOffset) * Mathf.PI * 2f)
                    * (starMaxAlpha - starMinAlpha) * 0.5f;
                Color sc = stars[i].img.color;
                sc.a = Mathf.Clamp(a, starMinAlpha, starMaxAlpha);
                stars[i].img.color = sc;
            }
        }
    }

    private void SpawnStars()
    {
        RectTransform parent = GetComponent<RectTransform>();
        float w = parent.rect.width;
        float h = parent.rect.height;

        stars = new StarDot[starCount];
        for (int i = 0; i < starCount; i++)
        {
            GameObject go = new GameObject($"Star_{i}", typeof(RectTransform));
            go.transform.SetParent(parent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            float size = Random.Range(6f, 15f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(
                Random.Range(-w * 0.5f, w * 0.5f),
                Random.Range(-h * 0.5f, h * 0.5f));

            Image img = go.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, Random.Range(starMinAlpha, starMaxAlpha));
            img.raycastTarget = false;

            stars[i] = new StarDot
            {
                rect = rt,
                img = img,
                twinkleOffset = Random.Range(0f, Mathf.PI * 2f),
                twinkleSpeed = Random.Range(0.4f, 1.8f),
                baseAlpha = (starMinAlpha + starMaxAlpha) * 0.5f
            };
        }
    }
}
