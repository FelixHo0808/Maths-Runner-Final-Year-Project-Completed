using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class GoogleAdManager : MonoBehaviour
{
    public static GoogleAdManager Instance;

    // This is the Google TEST ID. 
    private string adUnitId = "ca-app-pub-3940256099942544/5224354917";
    private RewardedAd rewardedAd;

    // Variables to hold the reward until the ad is actually closed
    private Action pendingRewardAction;
    private bool userEarnedReward = false;
    private bool safelyResumeGame = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        // Initialize the Google Mobile Ads SDK
        MobileAds.Initialize(initStatus => { });
        LoadRewardedAd();
    }

    private void Update()
    {
        // We do this in Update to guarantee it runs safely on Unity's Main Thread!
        if (safelyResumeGame)
        {
            safelyResumeGame = false;

            // Resume the game!
            pendingRewardAction?.Invoke();
        }
    }

    public void LoadRewardedAd()
    {
        // Clean up the old ad before loading a new one
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();

        // Send the request to Google to download a video
        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Ad failed to load: " + error);
                return;
            }

            rewardedAd = ad;

            // NEW: Tell Google to notify us when the player clicks the "X" to close the ad
            rewardedAd.OnAdFullScreenContentClosed += HandleAdClosed;
        });
    }

    public void ShowReviveAd(Action onRewardEarned)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            pendingRewardAction = onRewardEarned;
            userEarnedReward = false; // Reset just in case

            rewardedAd.Show((Reward reward) =>
            {
                // The countdown finished! But DO NOT resume the game yet.
                // Just secretly mark that they earned the reward.
                userEarnedReward = true;
            });
        }
        else
        {
            Debug.Log("Ad is not ready yet!");
            // Fallback: If no internet, just revive them anyway so the game doesn't break
            onRewardEarned?.Invoke();
        }
    }

    private void HandleAdClosed()
    {
        // This runs the exact moment the player closes the full-screen ad
        if (userEarnedReward)
        {
            // Tell the Update loop it is finally safe to unpause the game!
            safelyResumeGame = true;
        }

        // Load the next ad in the background so it's ready for next time
        LoadRewardedAd();
    }
}