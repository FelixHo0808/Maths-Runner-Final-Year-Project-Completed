using UnityEngine;

/// <summary>
/// Math Runner – Color Palette & Style Constants
/// 
/// Reference these colors throughout the project for a consistent look.
/// 
/// DESIGN BRIEF:
///   Target Audience : Primary school students (ages 6–12)
///   Mood            : Energetic, fun, encouraging, safe
///   Visual Direction: Deep cosmic purple background with neon accents —
///                     feels like "math in space", mysterious yet exciting
/// </summary>
public static class MathRunnerColors
{
    // ── Background ────────────────────────────────────────────────────────────
    /// <summary>Deep cosmic purple — the main background color</summary>
    public static readonly Color BackgroundDeep     = new Color(0.094f, 0.071f, 0.200f); // #18123F
    /// <summary>Slightly lighter purple for panel overlays</summary>
    public static readonly Color BackgroundMid      = new Color(0.137f, 0.122f, 0.255f); // #231F41
    /// <summary>Semi-transparent dark panel overlay</summary>
    public static readonly Color PanelOverlay       = new Color(0f, 0f, 0f, 0.55f);

    // ── Brand / Title ─────────────────────────────────────────────────────────
    /// <summary>Bright star-gold for "MATH" title text and highlights</summary>
    public static readonly Color GoldYellow         = new Color(1.000f, 0.859f, 0.200f); // #FFDB33
    /// <summary>Warm amber shimmer variant</summary>
    public static readonly Color GoldAmber          = new Color(1.000f, 0.549f, 0.098f); // #FF8C19
    /// <summary>Pure white for "RUNNER" subtitle and body text</summary>
    public static readonly Color White              = Color.white;

    // ── Buttons ───────────────────────────────────────────────────────────────
    /// <summary>Play button — vibrant green (GO!)</summary>
    public static readonly Color PlayGreen          = new Color(0.200f, 0.800f, 0.400f); // #33CC66
    public static readonly Color PlayGreenHover     = new Color(0.280f, 0.900f, 0.480f);
    public static readonly Color PlayGreenPress     = new Color(0.150f, 0.650f, 0.320f);

    /// <summary>Leaderboard button — warm coral orange (excitement)</summary>
    public static readonly Color LeaderboardOrange  = new Color(0.980f, 0.502f, 0.200f); // #FA8033
    public static readonly Color LeaderboardHover   = new Color(1.000f, 0.600f, 0.300f);
    public static readonly Color LeaderboardPress   = new Color(0.820f, 0.400f, 0.140f);

    /// <summary>Settings button — soft sky blue (calm, informational)</summary>
    public static readonly Color SettingsBlue       = new Color(0.400f, 0.600f, 1.000f); // #669FFF
    public static readonly Color SettingsHover      = new Color(0.500f, 0.700f, 1.000f);
    public static readonly Color SettingsPress      = new Color(0.300f, 0.500f, 0.900f);

    // ── Difficulty ────────────────────────────────────────────────────────────
    /// <summary>Easy — mint green (safe, encouraging)</summary>
    public static readonly Color DiffEasy           = new Color(0.400f, 0.900f, 0.400f); // #66E666
    /// <summary>Medium — warm amber (motivating)</summary>
    public static readonly Color DiffMedium         = new Color(1.000f, 0.749f, 0.098f); // #FFBF19
    /// <summary>Hard — fiery red-orange (challenging!)</summary>
    public static readonly Color DiffHard           = new Color(1.000f, 0.349f, 0.200f); // #FF5933

    // ── Floating Symbol Colors ─────────────────────────────────────────────────
    public static readonly Color[] FloatingSymbolColors = {
        new Color(1f, 0.85f, 0.2f,  0.20f),
        new Color(0.4f, 0.9f, 0.6f, 0.18f),
        new Color(0.5f, 0.7f, 1f,   0.16f),
        new Color(1f, 0.5f, 0.7f,   0.14f),
        new Color(1f, 1f, 1f,       0.12f),
    };

    // ── Score / UI Chrome ─────────────────────────────────────────────────────
    public static readonly Color StarGold           = new Color(1.000f, 0.859f, 0.200f);
    public static readonly Color TextSubtle         = new Color(1f, 1f, 1f, 0.7f);
    public static readonly Color TextDisabled       = new Color(1f, 1f, 1f, 0.35f);

    // ── Helper ────────────────────────────────────────────────────────────────
    /// <summary>Returns a color with modified alpha</summary>
    public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);
}

/// <summary>
/// UI font size constants to use for consistent typography.
/// </summary>
public static class MathRunnerFontSizes
{
    public const float TitleLarge   = 96f;  // "MATH"
    public const float TitleMedium  = 72f;  // "RUNNER"
    public const float ButtonPrimary = 42f; // Play button
    public const float ButtonSecondary = 36f; // Leaderboard / Settings
    public const float ScoreValue   = 32f;
    public const float Label        = 22f;
    public const float LabelSmall   = 18f;
    public const float Caption      = 14f;
}
