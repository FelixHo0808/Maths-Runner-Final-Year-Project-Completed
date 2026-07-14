using UnityEngine;

public class MRAchievementManager : MonoBehaviour
{
    public static MRAchievementManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void UnlockAchievement(string achievementID)
    {
        // Check if they already have this achievement. If it equals 0, they don't have it yet!
        if (PlayerPrefs.GetInt(achievementID, 0) == 0)
        {
            // Save the achievement as unlocked (1)
            PlayerPrefs.SetInt(achievementID, 1);
            PlayerPrefs.Save();

            // For now, let's print it to the console so we know it works!
            Debug.Log("🏆 ACHIEVEMENT UNLOCKED: " + achievementID + " 🏆");
        }
    }

    // A helper method you can use later for your UI panel to check if an icon should be colored in
    public bool IsAchievementUnlocked(string achievementID)
    {
        return PlayerPrefs.GetInt(achievementID, 0) == 1;
    }
}