using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Math Runner - Floating Math Symbols Background Animator
/// Spawns and animates floating math symbols (+, -, ×, ÷, =, numbers)
/// on the background to make the main menu feel alive and educational.
/// Attach to the FloatingMathSymbols GameObject.
/// </summary>
public class FloatingSymbolsAnimator : MonoBehaviour
{
    [Header("─── Symbol Settings ───")]
    [Tooltip("Math symbols and numbers that float in background")]
    public string[] mathSymbols = { "+", "-", "×", "÷", "=", "1", "2", "3", "4", "5", "6", "7", "8", "9", "?" };

    [Tooltip("How many symbols appear on screen at once")]
    public int symbolCount = 18;

    [Tooltip("Font size range for symbols")]
    public Vector2 fontSizeRange = new Vector2(28f, 72f);

    [Header("─── Speed ───")]
    public Vector2 riseSpeedRange = new Vector2(40f, 120f);
    public Vector2 driftSpeedRange = new Vector2(-30f, 30f);
    [Tooltip("Gentle wobble frequency")]
    public Vector2 wobbleRange = new Vector2(0.5f, 2f);

    [Header("─── Appearance ───")]
    [Range(0.05f, 0.4f)] public float minAlpha = 0.08f;
    [Range(0.1f, 0.8f)] public float maxAlpha = 0.28f;

    public Color[] symbolColors = new Color[]
    {
        new Color(1f, 0.85f, 0.2f),    // Gold yellow
        new Color(0.4f, 0.9f, 0.6f),   // Mint green
        new Color(0.5f, 0.7f, 1f),     // Sky blue
        new Color(1f, 0.5f, 0.7f),     // Pink
        new Color(1f, 1f, 1f),         // White
    };

    // ──────────────────────────────────────────────────
    private RectTransform rectTransform;
    private List<FloatingSymbol> symbols = new List<FloatingSymbol>();

    private class FloatingSymbol
    {
        public TextMeshProUGUI text;
        public float riseSpeed;
        public float driftSpeed;
        public float wobbleFreq;
        public float wobbleOffset;
        public float startX;
        public float timeAlive;
        public float maxAlpha;
    }

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        for (int i = 0; i < symbolCount; i++)
            SpawnSymbol(randomStartY: true);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float height = rectTransform.rect.height;
        float width = rectTransform.rect.width;

        for (int i = symbols.Count - 1; i >= 0; i--)
        {
            FloatingSymbol sym = symbols[i];
            sym.timeAlive += dt;

            // Rise upward
            Vector2 pos = sym.text.rectTransform.anchoredPosition;
            pos.y += sym.riseSpeed * dt;

            // Gentle horizontal wobble
            pos.x = sym.startX + Mathf.Sin(sym.timeAlive * sym.wobbleFreq * Mathf.PI * 2f) * 25f;

            sym.text.rectTransform.anchoredPosition = pos;

            // Fade in/out at top and bottom
            float topFade = Mathf.Clamp01((height * 0.5f - pos.y) / (height * 0.15f));
            float bottomFade = Mathf.Clamp01((pos.y + height * 0.5f) / (height * 0.12f));
            float alphaMult = topFade * bottomFade;
            Color c = sym.text.color;
            c.a = Mathf.Lerp(sym.text.color.a, sym.maxAlpha * alphaMult, dt * 3f);
            sym.text.color = c;

            // Recycle when above screen
            if (pos.y > height * 0.5f + 80f)
            {
                Destroy(sym.text.gameObject);
                symbols.RemoveAt(i);
                SpawnSymbol(randomStartY: false);
            }
        }
    }

    private void SpawnSymbol(bool randomStartY)
    {
        RectTransform parent = rectTransform;
        float width = parent.rect.width;
        float height = parent.rect.height;

        GameObject go = new GameObject("Sym", typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = mathSymbols[Random.Range(0, mathSymbols.Length)];
        tmp.fontSize = Random.Range(fontSizeRange.x, fontSizeRange.y);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;

        Color baseColor = symbolColors[Random.Range(0, symbolColors.Length)];
        baseColor.a = minAlpha;
        tmp.color = baseColor;

        float startX = Random.Range(-width * 0.45f, width * 0.45f);
        float startY = randomStartY
            ? Random.Range(-height * 0.5f, height * 0.5f)
            : -height * 0.5f - 60f;

        tmp.rectTransform.anchoredPosition = new Vector2(startX, startY);
        tmp.rectTransform.sizeDelta = new Vector2(100f, 100f);

        FloatingSymbol sym = new FloatingSymbol
        {
            text = tmp,
            riseSpeed = Random.Range(riseSpeedRange.x, riseSpeedRange.y),
            driftSpeed = Random.Range(driftSpeedRange.x, driftSpeedRange.y),
            wobbleFreq = Random.Range(wobbleRange.x, wobbleRange.y),
            wobbleOffset = Random.Range(0f, Mathf.PI * 2f),
            startX = startX,
            timeAlive = 0f,
            maxAlpha = Random.Range(minAlpha, maxAlpha)
        };
        symbols.Add(sym);
    }
}
