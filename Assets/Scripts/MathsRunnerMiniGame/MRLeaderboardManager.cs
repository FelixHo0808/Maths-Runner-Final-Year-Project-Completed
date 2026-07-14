using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

public class MRLeaderboardManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject rowPrefab;
    public Transform contentContainer;

    public static MRLeaderboardManager Instance;

    private readonly string leaderboardID = "HighScoreBoard";

    // UNITY 6 FIX: Keep Awake completely synchronous 
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // UNITY 6 FIX: Keep Start synchronous and invoke the setup method safely
    private void Start()
    {
        InitializeUGS();
    }

    // Moving this to its own custom function bypasses the engine initialization bug
    private async void InitializeUGS()
    {
        try
        {
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log("Successfully logged in anonymously! Player ID: " + AuthenticationService.Instance.PlayerId);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("UGS Initialization Failed: " + e.Message);
        }
    }

    public async void SetPlayerName(string playerName)
    {
        try
        {
            if (AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.UpdatePlayerNameAsync(playerName);
                Debug.Log("Player name set to: " + playerName);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to set player name: " + e.Message);
        }
    }

    public async void SubmitScore(int score)
    {
        try
        {
            if (AuthenticationService.Instance.IsSignedIn)
            {
                await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardID, score);
                Debug.Log("Score successfully uploaded to Global Leaderboard: " + score);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to upload score: " + e.Message);
        }
    }

    public async void FetchLeaderboard()
    {
        try
        {
            // 1. Clear any old scores from the list first
            foreach (Transform child in contentContainer)
            {
                Destroy(child.gameObject);
            }

            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            var scoresResponse = await LeaderboardsService.Instance.GetScoresAsync(leaderboardID);

            // 2. Loop through the downloaded scores and spawn a row for each one
            foreach (var entry in scoresResponse.Results)
            {
                // Spawn the prefab inside the Content container
                GameObject newRow = Instantiate(rowPrefab, contentContainer);

                // Get the 3 Text elements inside the row (Rank, Name, Score)
                TMPro.TextMeshProUGUI[] texts = newRow.GetComponentsInChildren<TMPro.TextMeshProUGUI>();

                string nameToDisplay = string.IsNullOrEmpty(entry.PlayerName) ? "Anonymous" : entry.PlayerName.Split('#')[0];

                // Assign the data to the text fields
                texts[0].text = (entry.Rank + 1).ToString() + ".";
                texts[1].text = nameToDisplay;
                texts[2].text = entry.Score.ToString();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to fetch scores: " + e.Message);
        }
    }
}