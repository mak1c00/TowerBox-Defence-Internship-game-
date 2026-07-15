using UnityEngine;

public static class StarManager
{
    private const string TotalStarsKey = "Meta_TotalStars";
    private const string KnownLevelsKey = "Meta_KnownStarLevels";
    private const string LevelPrefix = "Meta_LevelStars_";

    public static int TotalStars
    {
        get { return PlayerPrefs.GetInt(TotalStarsKey, 0); }
    }

    public static int GetBestStarsForLevel(string levelId)
    {
        if (string.IsNullOrEmpty(levelId))
        {
            return 0;
        }

        return PlayerPrefs.GetInt(LevelPrefix + levelId, 0);
    }

    public static void AddLevelStars(string levelId, int starsEarned)
    {
        if (string.IsNullOrEmpty(levelId))
        {
            return;
        }

        int clampedStars = Mathf.Clamp(starsEarned, 0, 3);
        int previousBest = GetBestStarsForLevel(levelId);

        if (clampedStars <= previousBest)
        {
            return;
        }

        int bonusStars = clampedStars - previousBest;
        PlayerPrefs.SetInt(LevelPrefix + levelId, clampedStars);
        AddKnownLevel(levelId);
        AddStarsForDebug(bonusStars);
    }

    public static bool TrySpendStars(int amount)
    {
        int cost = Mathf.Max(0, amount);

        if (TotalStars < cost)
        {
            return false;
        }

        PlayerPrefs.SetInt(TotalStarsKey, TotalStars - cost);
        PlayerPrefs.Save();
        return true;
    }

    public static void AddStarsForDebug(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(TotalStarsKey, TotalStars + amount);
        PlayerPrefs.Save();
    }

    public static void ResetAllStarsForDebug()
    {
        string knownLevels = PlayerPrefs.GetString(KnownLevelsKey, string.Empty);
        string[] levels = knownLevels.Split('|');

        for (int i = 0; i < levels.Length; i++)
        {
            if (!string.IsNullOrEmpty(levels[i]))
            {
                PlayerPrefs.DeleteKey(LevelPrefix + levels[i]);
            }
        }

        PlayerPrefs.DeleteKey(TotalStarsKey);
        PlayerPrefs.DeleteKey(KnownLevelsKey);
        PlayerPrefs.Save();
    }

    private static void AddKnownLevel(string levelId)
    {
        string knownLevels = PlayerPrefs.GetString(KnownLevelsKey, string.Empty);
        string token = "|" + levelId + "|";

        if (("|" + knownLevels + "|").Contains(token))
        {
            return;
        }

        if (!string.IsNullOrEmpty(knownLevels))
        {
            knownLevels += "|";
        }

        knownLevels += levelId;
        PlayerPrefs.SetString(KnownLevelsKey, knownLevels);
    }
}
