using System;
using UnityEngine;

public class MathsRunnerGameManager : MonoBehaviour
{
    public static MathsRunnerGameManager Instance { get; private set; }

    [Header("Run State")]
    [SerializeField] private bool isQuestionActive;
    [SerializeField] private bool isGameOver;

    [Header("Scoring")]
    public int score;

    [Header("References")]
    public MathsRunnerPlayer player;
    public MathsRunnerObstacleSpawner spawner;

    // Question UI state (handled via OnGUI to avoid needing Unity UI prefabs).
    private string currentInput = "";
    private int currentAnswer;
    private string currentQuestionText = "";
    private MathsRunnerObstacle activeObstacle;

    public bool IsQuestionActive => isQuestionActive;
    public bool IsGameOver => isGameOver;
    public int Score => score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // In case you set up the scene manually and forget to wire references:
        // auto-find the player/spawner so gameplay still starts.
        if (player == null) player = FindAnyObjectByType<MathsRunnerPlayer>();
        if (spawner == null) spawner = FindAnyObjectByType<MathsRunnerObstacleSpawner>();
        StartNewRun();
    }

    public void Register(MathsRunnerPlayer playerRef, MathsRunnerObstacleSpawner spawnerRef)
    {
        player = playerRef;
        spawner = spawnerRef;
    }

    public void StartNewRun()
    {
        score = 0;
        isQuestionActive = false;
        isGameOver = false;

        currentInput = "";
        currentAnswer = 0;
        currentQuestionText = "";

        if (spawner != null)
            spawner.ResetRun();

        if (player != null)
        {
            // Keep player hovering at a sensible height.
            // (The exact Y is based on the default capsule collider size.)
            float startY = 1.0f;
            player.ResetToStart(startY);
        }

        Time.timeScale = 1f;
    }

    public void OnObstacleHit(MathsRunnerObstacle obstacle)
    {
        if (isQuestionActive || isGameOver) return;
        if (obstacle == null) return;

        isQuestionActive = true;
        activeObstacle = obstacle;
        Time.timeScale = 0f;

        currentInput = "";
        currentQuestionText = obstacle.QuestionText;
        currentAnswer = obstacle.Answer;

        if (player != null)
            player.SetInputEnabled(false);
    }

    private void ResumeAfterQuestion(bool correct, MathsRunnerObstacle obstacle)
    {
        isQuestionActive = false;
        activeObstacle = null;
        Time.timeScale = 1f;

        if (player != null)
            player.SetInputEnabled(true);

        if (correct)
        {
            score++;
            if (obstacle != null)
                Destroy(obstacle.gameObject);
        }
        else
        {
            isGameOver = true;
            // Keep time frozen on game over.
            Time.timeScale = 0f;
        }
    }

    private void Update()
    {
        // If time is frozen (question active), we still want restart during game over via R.
        if (!isGameOver) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            // Safer than Scene reload if build settings aren't configured.
            StartNewRun();
        }
    }

    private void OnGUI()
    {
        if (isQuestionActive)
        {
            DrawQuestionUI();
            HandleQuestionInput(Event.current);
        }
        else if (isGameOver)
        {
            DrawGameOverUI();
        }
    }

    private void DrawQuestionUI()
    {
        const int width = 520;
        const int height = 220;
        var x = (Screen.width - width) / 2;
        var y = 40;

        GUI.Box(new Rect(x, y, width, height), "Maths Question");

        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(x + 20, y + 40, width - 40, 40), currentQuestionText, style);

        var inputStyle = new GUIStyle(GUI.skin.textField);
        inputStyle.fontSize = 22;

        GUI.Box(new Rect(x + 20, y + 110, width - 40, 40), "Answer: " + (string.IsNullOrEmpty(currentInput) ? "_" : currentInput));

        GUI.Label(new Rect(x + 20, y + 160, width - 40, 30), "Type digits, press Enter (Backspace to delete).", style);
    }

    private void HandleQuestionInput(Event e)
    {
        if (e == null) return;
        if (e.type != EventType.KeyDown) return;

        int digit;
        if (TryGetDigit(e.keyCode, out digit))
        {
            if (currentInput.Length < 10)
            {
                currentInput += digit.ToString();
            }
            e.Use();
            return;
        }

        if (e.keyCode == KeyCode.Backspace)
        {
            if (currentInput.Length > 0)
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
            e.Use();
            return;
        }

        if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
        {
            TrySubmit();
            e.Use();
            return;
        }

        if (e.keyCode == KeyCode.Escape)
        {
            // Optional: cancel the question.
            // We'll treat it like a wrong answer to avoid breaking game flow.
            currentInput = "";
            OnSubmitWrong();
            e.Use();
        }
    }

    private void TrySubmit()
    {
        if (string.IsNullOrWhiteSpace(currentInput)) return;

        if (int.TryParse(currentInput, out int value))
        {
            if (value == currentAnswer)
            {
                ResumeAfterQuestion(true, activeObstacle);
            }
            else
            {
                ResumeAfterQuestion(false, activeObstacle);
            }
        }
        else
        {
            OnSubmitWrong();
        }
    }

    private void OnSubmitWrong()
    {
        ResumeAfterQuestion(false, activeObstacle);
    }

    private void DrawGameOverUI()
    {
        const int width = 520;
        const int height = 200;
        var x = (Screen.width - width) / 2;
        var y = 80;

        GUI.Box(new Rect(x, y, width, height), "Game Over");

        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(x + 20, y + 40, width - 40, 40), $"Score: {score}", style);
        GUI.Label(new Rect(x + 20, y + 95, width - 40, 40), "Press R to restart", style);
    }

    private static bool TryGetDigit(KeyCode keyCode, out int digit)
    {
        // Top-row digits: Alpha0..Alpha9
        if (keyCode >= KeyCode.Alpha0 && keyCode <= KeyCode.Alpha9)
        {
            digit = keyCode - KeyCode.Alpha0;
            return true;
        }

        // Keypad digits: Keypad0..Keypad9
        if (keyCode >= KeyCode.Keypad0 && keyCode <= KeyCode.Keypad9)
        {
            digit = keyCode - KeyCode.Keypad0;
            return true;
        }

        digit = 0;
        return false;
    }

    [Serializable]
    public struct MathQuestion
    {
        public int answer;
        public string questionText;
    }

    public static MathQuestion GenerateQuestion(int currentScore)
    {
        // Simple difficulty scaling: bigger numbers as score increases.
        int difficulty = Mathf.Clamp(currentScore / 3, 0, 10);
        int max = 10 + difficulty * 5;

        // Alternate operations to keep it varied.
        int mode = currentScore % 3;

        int a = UnityEngine.Random.Range(0, max);
        int b = UnityEngine.Random.Range(0, max);

        if (mode == 0)
        {
            // Addition
            int ans = a + b;
            return new MathQuestion { answer = ans, questionText = $"{a} + {b} = ?" };
        }
        else if (mode == 1)
        {
            // Subtraction, avoid negative answers to keep it beginner-friendly.
            int x = Mathf.Max(a, b);
            int y = Mathf.Min(a, b);
            int ans = x - y;
            return new MathQuestion { answer = ans, questionText = $"{x} - {y} = ?" };
        }
        else
        {
            // Multiplication (small values for stability)
            a = Mathf.Clamp(a, 0, 12);
            b = Mathf.Clamp(b, 0, 12);
            int ans = a * b;
            return new MathQuestion { answer = ans, questionText = $"{a} * {b} = ?" };
        }
    }
}

