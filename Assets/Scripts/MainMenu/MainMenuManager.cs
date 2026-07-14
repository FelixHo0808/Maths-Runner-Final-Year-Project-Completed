using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("─── Scene Names ───")]
    public string gameSceneName = "GameScene";
    public string settingsSceneName = "";

    [Header("─── UI Panels ───")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject leaderboardPanel;
    public GameObject loadingScreen;

    [Header("─── Cloud Leaderboard UI ───")]
    public TMP_InputField playerNameInput;

    [Header("─── Animations ───")]
    public Animator logoAnimator;
    public float panelFadeTime = 0.35f;

    void Start()
    {
        AnimateLogo();
        ShowPanel(mainPanel);
    }

    // ──────────────────────────── BUTTON CALLBACKS ─────────────────────────────

    public void OnPlayButtonClicked()
    {
        TriggerClickSound();
        StartCoroutine(LoadGameWithTransition());
    }

    public void OnLeaderboardButtonClicked()
    {
        TriggerClickSound();
        ShowPanel(leaderboardPanel);

        if (MRLeaderboardManager.Instance != null)
        {
            MRLeaderboardManager.Instance.FetchLeaderboard();
        }
    }

    public void OnSettingsButtonClicked()
    {
        TriggerClickSound();
        if (!string.IsNullOrEmpty(settingsSceneName))
            SceneManager.LoadScene(settingsSceneName);
        else
            ShowPanel(settingsPanel);
    }

    public void OnBackButtonClicked()
    {
        TriggerClickSound();
        ShowPanel(mainPanel);
    }

    public void OnQuitButtonClicked()
    {
        TriggerClickSound();
        Application.Quit();
    }

    public void SavePlayerName()
    {
        TriggerClickSound();
        if (MRLeaderboardManager.Instance != null && playerNameInput != null)
        {
            MRLeaderboardManager.Instance.SetPlayerName(playerNameInput.text);
        }
    }

    // ──────────────────────────── PANEL MANAGEMENT ─────────────────────────────

    private void ShowPanel(GameObject target)
    {
        if (mainPanel != null) mainPanel.SetActive(target == mainPanel);
        if (settingsPanel != null) settingsPanel.SetActive(target == settingsPanel);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(target == leaderboardPanel);

        if (target != null)
            StartCoroutine(FadeInPanel(target));
    }

    private IEnumerator FadeInPanel(GameObject panel)
    {
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        float t = 0f;
        while (t < panelFadeTime)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(t / panelFadeTime);
            yield return null;
        }
        cg.alpha = 1f;
    }

    // ──────────────────────────── SCENE LOADING ────────────────────────────────

    private IEnumerator LoadGameWithTransition()
    {
        if (loadingScreen != null)
            loadingScreen.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        AsyncOperation op = SceneManager.LoadSceneAsync(gameSceneName);
        while (!op.isDone)
        {
            yield return null;
        }
    }

    // ──────────────────────────── AUDIO INTEGRATION ────────────────────────────

    private void TriggerClickSound()
    {
        // One single connection to the global audio manager!
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayUIClick();
        }
    }

    private void AnimateLogo()
    {
        if (logoAnimator != null)
            logoAnimator.SetTrigger("Bounce");
    }
}