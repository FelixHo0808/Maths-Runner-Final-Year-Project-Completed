using UnityEngine;
using UnityEngine.UI;

public class MRAchievementUI : MonoBehaviour
{
    [Header("Level Perfect Badges (Assign 5 Images)")]
    public Image[] levelPerfectBadges;

    [Header("Combo Badges (Assign 5 Images)")]
    public Image[] comboBadges;

    [Header("Badge Colors")]
    public Color lockedColor = new Color(0.2f, 0.2f, 0.2f, 1f); // Dark grey/black silhouette
    public Color unlockedColor = Color.white; // Full bright color

    private void OnEnable()
    {
        // This automatically runs every single time the player opens this UI panel!
        RefreshAchievements();
    }

    public void RefreshAchievements()
    {
        // 1. Color the 5 Level Perfect Achievements
        for (int i = 0; i < levelPerfectBadges.Length; i++)
        {
            int levelNum = i + 1;
            // Check if the save file has a "1" for this achievement
            bool isUnlocked = PlayerPrefs.GetInt("Ach_Level_" + levelNum + "_Perfect", 0) == 1;

            // Apply the color
            levelPerfectBadges[i].color = isUnlocked ? unlockedColor : lockedColor;
        }

        // 2. Color the 5 Combo Achievements
        for (int i = 0; i < comboBadges.Length; i++)
        {
            int comboNum = (i + 1) * 10; // This generates 10, 20, 30, 40, 50
            // Check if the save file has a "1" for this achievement
            bool isUnlocked = PlayerPrefs.GetInt("Ach_Combo_" + comboNum, 0) == 1;

            // Apply the color
            comboBadges[i].color = isUnlocked ? unlockedColor : lockedColor;
        }
    }
}