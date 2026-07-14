using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MRMiniGameManager : MonoBehaviour
{
    public static MRMiniGameManager Instance { get; private set; }

    public MRRunnerPlayer player;
    public MRWorldSpawner worldSpawner;
    public Transform playerStart;

    [Header("Gameplay UI")]
    public GameObject gameplayHUD;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public GameObject[] heartIcons;
    public TextMeshProUGUI questionText;

    [Header("Control Settings UI")]
    public GameObject onScreenButtonsContainer;
    public Toggle controlModeToggle;

    [Header("Tutorial UI")]
    public GameObject startTutorialPanel;
    public GameObject appTutorialPanel;

    [Header("Time Controls UI")]
    public TextMeshProUGUI timerText;
    public GameObject slowButton;
    public GameObject fastButton;

    [Header("Game Over & Revive UI")]
    public GameObject revivePanel;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Pause UI")]
    public GameObject pauseMenuPanel;
    public GameObject optionsMenuPanel;

    [Header("Game Loop")]
    public int highScore;
    public enum GameState { StartMenu, Playing, Paused, GameOver, Tutorial, RevivePrompt }
    public GameState currentState = GameState.StartMenu;

    [Header("State")]
    public int currentLevel = 1;
    public int currentQuestionInLevel = 1;
    public int questionsPerLevel = 10;

    private bool hasShownAppTutorialThisLevel = false;
    private bool hasUsedRevive = false;

    public int score;
    public int combo;
    public bool perfectCurrentLevel = true;
    public int lives = 3;
    public bool IsGameOver { get; private set; }

    public int correctZoneIndex;
    public bool currentSegmentIsBoss;
    public int consecutiveCorrect;

    private int[] currentAnswers = new int[3];

    [Header("Time Limit Settings")]
    public float questionTimeLimit = 30f;
    public float currentTimer;
    public bool isFastHeld;

    [Header("Time Controls Tuning")]
    public float defaultTimeScale = 1.25f;
    public float tapSlowPower = 0.35f;
    public float timeRecoveryRate = 1.2f;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        if (player == null) player = FindAnyObjectByType<MRRunnerPlayer>();
        if (worldSpawner == null) worldSpawner = FindAnyObjectByType<MRWorldSpawner>();

        highScore = PlayerPrefs.GetInt("MR_HighScore", 0);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (revivePanel != null) revivePanel.SetActive(false);
        StartRun();
    }

    public void StartRun()
    {
        perfectCurrentLevel = true;
        bool savedSwipeSetting = PlayerPrefs.GetInt("MR_UseSwipe", 0) == 1;

        if (controlModeToggle != null) controlModeToggle.isOn = savedSwipeSetting;
        ApplyControlMode(savedSwipeSetting);

        score = 0;
        combo = 0;
        lives = 3;
        currentLevel = 1;
        currentQuestionInLevel = 1;
        consecutiveCorrect = 0;
        currentSegmentIsBoss = false;
        hasShownAppTutorialThisLevel = false;
        hasUsedRevive = false;
        currentState = GameState.Playing;
        IsGameOver = false;

        currentTimer = questionTimeLimit;
        isFastHeld = false;
        Time.timeScale = defaultTimeScale;

        if (slowButton != null) slowButton.SetActive(true);
        if (fastButton != null) fastButton.SetActive(true);
        if (timerText != null) timerText.gameObject.SetActive(true);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (optionsMenuPanel != null) optionsMenuPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (revivePanel != null) revivePanel.SetActive(false);
        if (gameplayHUD != null) gameplayHUD.SetActive(true);

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayBGM(AudioManager.instance.bgmStreetRunSunny);
            AudioManager.instance.SetMusicMuffled(false); 
        }

        GenerateNewQuestion();
        UpdateUI();

        if (player != null)
        {
            Vector3 startPos = playerStart != null ? playerStart.position : new Vector3(0f, 1f, 0f);
            player.ResetPlayer(startPos);
            player.SetInputEnabled(true);
        }

        if (Camera.main != null)
        {
            var camFollow = Camera.main.GetComponent<CameraFollow>();
            if (camFollow != null) camFollow.SnapToTarget();
        }

        if (worldSpawner != null) worldSpawner.BuildInitialWorld();

        currentState = GameState.Tutorial;
        Time.timeScale = 0f;
        if (player != null) player.SetInputEnabled(false);
        if (startTutorialPanel != null) startTutorialPanel.SetActive(true);
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            if (isFastHeld) Time.timeScale = Mathf.Lerp(Time.timeScale, 3.5f, Time.unscaledDeltaTime * 10f);
            else Time.timeScale = Mathf.MoveTowards(Time.timeScale, defaultTimeScale, Time.unscaledDeltaTime * timeRecoveryRate);

            currentTimer -= Time.deltaTime;
            if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(currentTimer) + "s";
            if (currentTimer <= 0f) OnTimeOut();
        }

        if (IsGameOver && Input.GetKeyDown(KeyCode.R)) StartRun();
    }

    public void Button_TapSlow()
    {
        if (currentState != GameState.Playing) return;
        Time.timeScale = Mathf.Max(0.15f, Time.timeScale - tapSlowPower);
    }

    public void PointerDown_Fast() { isFastHeld = true; }
    public void PointerUp_Fast() { isFastHeld = false; }
    public int[] GetCurrentAnswers() { return currentAnswers; }

    public void GenerateNewQuestion()
    {
        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);
        int c = Random.Range(1, 10);
        int correctAnswer = 0;
        string questionStr = "";

        bool isInfinity = currentLevel > 5;
        int op = currentLevel;
        bool isApplication = false;

        if (isInfinity)
        {
            op = Random.Range(1, 6);
            isApplication = Random.value < 0.3f;
        }
        else
        {
            isApplication = currentQuestionInLevel > 7;
            if (isApplication && currentQuestionInLevel == 8 && !hasShownAppTutorialThisLevel)
            {
                hasShownAppTutorialThisLevel = true;
                currentState = GameState.Tutorial;
                Time.timeScale = 0f;
                if (player != null) player.SetInputEnabled(false);
                if (appTutorialPanel != null) appTutorialPanel.SetActive(true);
            }
        }

        if (isApplication)
        {
            if (op == 1) { correctAnswer = a + b; questionStr = $"Ali has {a} apples.\nSara gives him {b} more.\nHow many apples total?"; }
            else if (op == 2) { if (b > a) { int t = a; a = b; b = t; } correctAnswer = a - b; questionStr = $"Emma has {a} candies.\nShe eats {b}.\nHow many are left?"; }
            else if (op == 3) { if (Random.value > 0.5f) { correctAnswer = a + b + c; questionStr = $"You have {a} coins. Find {b} more,\nthen win {c}. How many total?"; } else { int sum = a + b; if (c > sum) c = Random.Range(1, sum); correctAnswer = sum - c; questionStr = $"You bake {a} pies, buy {b} more.\nThen you eat {c}. How many left?"; } }
            else if (op == 4) { correctAnswer = a * b; questionStr = $"There are {a} boxes.\nEach box has {b} toys.\nHow many toys total?"; }
            else if (op >= 5) { int total = a * b; correctAnswer = a; questionStr = $"John has {total} books.\nShares equally with {b} friends.\nHow many books each?"; }
        }
        else
        {
            if (op == 1) { correctAnswer = a + b; questionStr = $"{a} + {b} = ?"; }
            else if (op == 2) { if (b > a) { int t = a; a = b; b = t; } correctAnswer = a - b; questionStr = $"{a} - {b} = ?"; }
            else if (op == 3) { int subType = Random.Range(0, 4); if (subType == 0) { correctAnswer = a + b + c; questionStr = $"{a} + {b} + {c} = ?"; } else if (subType == 1) { int sum = a + b; if (c > sum) c = Random.Range(1, sum + 1); correctAnswer = sum - c; questionStr = $"{a} + {b} - {c} = ?"; } else if (subType == 2) { if (b > a) { int t = a; a = b; b = t; } correctAnswer = a - b + c; questionStr = $"{a} - {b} + {c} = ?"; } else if (subType == 3) { int sumBC = b + c; if (sumBC > a) a = sumBC + Random.Range(1, 6); correctAnswer = a - b - c; questionStr = $"{a} - {b} - {c} = ?"; } }
            else if (op == 4) { correctAnswer = a * b; questionStr = $"{a} × {b} = ?"; }
            else if (op >= 5) { int total = a * b; correctAnswer = a; questionStr = $"{total} ÷ {b} = ?"; }
        }

        if (isInfinity && currentLevel == 6 && currentQuestionInLevel == 1)
            questionStr = "<color=#FFDB33><b>LEVEL INFINITY!</b>\nScore as high as you can!</color>\n\n" + questionStr;

        if (questionText != null) questionText.text = questionStr;
        correctZoneIndex = Random.Range(0, 3);

        System.Collections.Generic.HashSet<int> usedAnswers = new System.Collections.Generic.HashSet<int>();
        usedAnswers.Add(correctAnswer);

        for (int i = 0; i < 3; i++)
        {
            if (i == correctZoneIndex) currentAnswers[i] = correctAnswer;
            else
            {
                int wrongAnswer = 0;
                int safetyNet = 0;
                do
                {
                    wrongAnswer = correctAnswer + Random.Range(1, 6) * (Random.value > 0.5f ? 1 : -1);
                    if (wrongAnswer < 0) wrongAnswer = 0;
                    safetyNet++;
                }
                while (usedAnswers.Contains(wrongAnswer) && safetyNet < 100);

                usedAnswers.Add(wrongAnswer);
                currentAnswers[i] = wrongAnswer;
            }
        }

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.questionAppear);
    }

    private void AdvanceQuestionAndLevel()
    {
        currentQuestionInLevel++;
        if (currentQuestionInLevel > questionsPerLevel)
        {
            if (perfectCurrentLevel && currentLevel <= 5)
            {
                if (MRAchievementManager.Instance != null)
                {
                    MRAchievementManager.Instance.UnlockAchievement("Ach_Level_" + currentLevel + "_Perfect");
                }
            }

            currentQuestionInLevel = 1;
            currentLevel++;
            perfectCurrentLevel = true;
            hasShownAppTutorialThisLevel = false;

            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.levelComplete);
            }
        }
    }

    private void HandleDeath()
    {
        if (!hasUsedRevive)
        {
            currentState = GameState.RevivePrompt;
            Time.timeScale = 0f;
            player?.SetInputEnabled(false);

            if (gameplayHUD != null) gameplayHUD.SetActive(false);
            if (slowButton != null) slowButton.SetActive(false);
            if (fastButton != null) fastButton.SetActive(false);
            if (revivePanel != null) revivePanel.SetActive(true);

            if (AudioManager.instance != null) AudioManager.instance.SetMusicMuffled(true);
        }
        else
        {
            GameOver();
        }
    }

    public void OnPassedGate(bool isCorrect)
    {
        if (IsGameOver) return;

        if (isCorrect)
        {
            if (AudioManager.instance != null) 
            {
                float pitchMultiplier = 1f + (Mathf.Min(combo, 10) * 0.05f);
                AudioManager.instance.PlaySFX(AudioManager.instance.correctAnswer, pitchMultiplier);
            }

            score += 10 + (combo * 2);
            combo++;
            consecutiveCorrect++;

            if (MRAchievementManager.Instance != null)
            {
                if (combo == 10) MRAchievementManager.Instance.UnlockAchievement("Ach_Combo_10");
                else if (combo == 20) MRAchievementManager.Instance.UnlockAchievement("Ach_Combo_20");
                else if (combo == 30) MRAchievementManager.Instance.UnlockAchievement("Ach_Combo_30");
                else if (combo == 40) MRAchievementManager.Instance.UnlockAchievement("Ach_Combo_40");
                else if (combo == 50) MRAchievementManager.Instance.UnlockAchievement("Ach_Combo_50");
            }

            AdvanceQuestionAndLevel();

            if (consecutiveCorrect >= 3)
            {
                currentSegmentIsBoss = true;
                if (player != null) player.ApplySpeedMultiplier(1.35f);
            }
        }
        else
        {
            perfectCurrentLevel = false;

            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.wrongAnswer);
            combo = 0;
            consecutiveCorrect = 0;
            currentSegmentIsBoss = false;
            if (player != null) player.ApplySpeedMultiplier(1f);

            lives--;
            if (lives <= 0)
            {
                HandleDeath();
                return;
            }
            AdvanceQuestionAndLevel();
        }

        UpdateUI();
        GenerateNewQuestion();
        Time.timeScale = defaultTimeScale;
        currentTimer = questionTimeLimit;

        if (worldSpawner != null && player != null) worldSpawner.SpawnWallBatch(player.transform.position.z + 80f);
    }

    public void OnPlayerHitObstacle()
    {
        perfectCurrentLevel = false;
        if (IsGameOver) return;

        if (AudioManager.instance != null) 
        {
            // --- 【新增】：伤害反馈声音分层 ---
            // 1. 播放沉闷真实的物理碰撞声
            AudioManager.instance.PlaySFX(AudioManager.instance.obstacleHit);
            // 2. 播放系统的“答错/扣分”提示声
            AudioManager.instance.PlaySFX(AudioManager.instance.wrongAnswer);
        }
        
        combo = 0;
        consecutiveCorrect = 0;
        currentSegmentIsBoss = false;
        if (player != null) player.ApplySpeedMultiplier(1f);

        lives--;
        UpdateUI();

        if (lives <= 0) HandleDeath();
        else
        {
            AdvanceQuestionAndLevel();
            GenerateNewQuestion();
            Time.timeScale = defaultTimeScale;
            currentTimer = questionTimeLimit;
            if (worldSpawner != null && player != null) worldSpawner.SpawnWallBatch(player.transform.position.z + 80f);
        }
    }

    private void OnTimeOut()
    {
        perfectCurrentLevel = false;
        if (IsGameOver) return;

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.wrongAnswer);
        lives--;
        combo = 0;
        consecutiveCorrect = 0;
        UpdateUI();

        if (lives <= 0) HandleDeath();
        else
        {
            var oldWall = FindAnyObjectByType<MRMathWall>();
            if (oldWall != null) Destroy(oldWall.gameObject);

            AdvanceQuestionAndLevel();
            GenerateNewQuestion();
            Time.timeScale = defaultTimeScale;
            currentTimer = questionTimeLimit;
            if (worldSpawner != null && player != null) worldSpawner.SpawnWallBatch(player.transform.position.z + 80f);
        }
    }

    public void Button_DeclineRevive()
    {
        if (revivePanel != null) revivePanel.SetActive(false);
        GameOver();
    }

    public void Button_WatchAdToRevive()
    {
        if (GoogleAdManager.Instance != null)
        {
            GoogleAdManager.Instance.ShowReviveAd(ExecuteRevive);
        }
        else
        {
            ExecuteRevive();
        }
    }

    private void ExecuteRevive()
    {
        hasUsedRevive = true;
        lives = 1;

        if (revivePanel != null) revivePanel.SetActive(false);
        if (gameplayHUD != null) gameplayHUD.SetActive(true);
        if (slowButton != null) slowButton.SetActive(true);
        if (fastButton != null) fastButton.SetActive(true);

        var oldWall = FindAnyObjectByType<MRMathWall>();
        if (oldWall != null) Destroy(oldWall.gameObject);

        UpdateUI();
        AdvanceQuestionAndLevel();
        GenerateNewQuestion();

        Time.timeScale = defaultTimeScale;
        currentTimer = questionTimeLimit;

        if (worldSpawner != null && player != null)
        {
            worldSpawner.SpawnWallBatch(player.transform.position.z + 80f);
        }

        currentState = GameState.Playing;
        player?.SetInputEnabled(true);

        if (AudioManager.instance != null) AudioManager.instance.SetMusicMuffled(false);
    }

    private void UpdateUI()
    {
        if (levelText != null)
        {
            if (currentLevel > 5) levelText.text = "Level: INFINITY";
            else levelText.text = "Level " + currentLevel;
        }

        if (scoreText != null) scoreText.text = "Score: " + score;
        if (comboText != null) comboText.text = "Combo: x" + combo;

        if (heartIcons != null)
        {
            for (int i = 0; i < heartIcons.Length; i++)
            {
                heartIcons[i].SetActive(i < lives);
            }
        }
    }

    private void GameOver()
    {
        IsGameOver = true;
        currentState = GameState.GameOver;
        Time.timeScale = 0f;
        player?.SetInputEnabled(false);

        if (slowButton != null) slowButton.SetActive(false);
        if (fastButton != null) fastButton.SetActive(false);
        if (gameplayHUD != null) gameplayHUD.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetMusicMuffled(false); 
            AudioManager.instance.PlayBGM(AudioManager.instance.bgmGameOver, false); 
        }

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("MR_HighScore", highScore);
            PlayerPrefs.Save();

            if (MRLeaderboardManager.Instance != null)
            {
                MRLeaderboardManager.Instance.SubmitScore(highScore);
            }
        }

        if (finalScoreText != null) finalScoreText.text = "Score: " + score;
        if (highScoreText != null) highScoreText.text = "Highest Score: " + highScore;
    }

    public void Button_RestartRun() { StartRun(); }
    public void Button_BackToMenu()
    {
        Time.timeScale = 1f;
        Destroy(gameObject);
        SceneManager.LoadScene(0);
    }

    public void Button_PauseGame()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.Paused;
        Time.timeScale = 0f;
        player?.SetInputEnabled(false);

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (optionsMenuPanel != null) optionsMenuPanel.SetActive(false);

        if (AudioManager.instance != null) AudioManager.instance.SetMusicMuffled(true);
    }

    public void Button_ResumeGame()
    {
        if (currentState != GameState.Paused) return;

        currentState = GameState.Playing;
        Time.timeScale = defaultTimeScale;
        player?.SetInputEnabled(true);

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (optionsMenuPanel != null) optionsMenuPanel.SetActive(false);

        if (AudioManager.instance != null) AudioManager.instance.SetMusicMuffled(false);
    }

    public void Button_OpenOptions() { if (optionsMenuPanel != null) optionsMenuPanel.SetActive(true); }
    public void Button_CloseOptions() { if (optionsMenuPanel != null) optionsMenuPanel.SetActive(false); }

    public void Button_CloseStartTutorial()
    {
        if (startTutorialPanel != null) startTutorialPanel.SetActive(false);
        ResumeFromTutorial();
    }

    public void Button_CloseAppTutorial()
    {
        if (appTutorialPanel != null) appTutorialPanel.SetActive(false);
        ResumeFromTutorial();
    }

    private void ResumeFromTutorial()
    {
        currentState = GameState.Playing;
        Time.timeScale = defaultTimeScale;
        if (player != null) player.SetInputEnabled(true);
    }

    public void Toggle_ControlMode(bool isSwipeMode)
    {
        PlayerPrefs.SetInt("MR_UseSwipe", isSwipeMode ? 1 : 0);
        PlayerPrefs.Save();
        ApplyControlMode(isSwipeMode);
    }

    private void ApplyControlMode(bool isSwipeMode)
    {
        if (player != null) player.useSwipeControls = isSwipeMode;
        if (onScreenButtonsContainer != null) onScreenButtonsContainer.SetActive(!isSwipeMode);
    }
}