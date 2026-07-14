using UnityEngine;

public class MRBossEnvironment : MonoBehaviour
{
    [Header("Lighting")]
    public Light directionalLight;
    public Color normalLightColor = Color.white;
    public Color bossLightColor = new Color(0.8f, 0.4f, 0.8f); // A tense purple/magenta

    [Header("Camera Background")]
    public Camera mainCamera;
    public Color normalSkyColor = new Color(0.5f, 0.7f, 1.0f);
    public Color bossSkyColor = new Color(0.2f, 0.1f, 0.3f);

    public float transitionSpeed = 2f;

    private void Start()
    {
        if (directionalLight == null) directionalLight = FindAnyObjectByType<Light>();
        if (mainCamera == null) mainCamera = Camera.main;

        // Ensure camera uses solid color so we can change it easily
        if (mainCamera != null) mainCamera.clearFlags = CameraClearFlags.SolidColor;
    }

    private void Update()
    {
        var gm = MRMiniGameManager.Instance;
        if (gm == null || gm.currentState != MRMiniGameManager.GameState.Playing) return;

        // Determine target colors based on boss state
        // (You'll need to make 'currentSegmentIsBoss' public in MRMiniGameManager for this to work)
        Color targetLight = gm.currentSegmentIsBoss ? bossLightColor : normalLightColor;
        Color targetSky = gm.currentSegmentIsBoss ? bossSkyColor : normalSkyColor;

        // Smoothly lerp towards the target colors
        if (directionalLight != null)
            directionalLight.color = Color.Lerp(directionalLight.color, targetLight, Time.deltaTime * transitionSpeed);

        if (mainCamera != null)
            mainCamera.backgroundColor = Color.Lerp(mainCamera.backgroundColor, targetSky, Time.deltaTime * transitionSpeed);
    }
}