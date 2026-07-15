using UnityEngine;

public enum UpgradeType
{
    ArcherDamage,
    MageDamage,
    CannonDamage,
    BarracksSoldierDamage,
    HeroDamage
}

public static class UpgradeSaveManager
{
    public static int MaxLevel = 5;

    private const string UpgradePrefix = "Meta_Upgrade_";

    public static int GetUpgradeLevel(UpgradeType type)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(GetKey(type), 0), 0, MaxLevel);
    }

    public static bool TryBuyUpgrade(UpgradeType type, int cost)
    {
        if (IsMaxLevel(type))
        {
            return false;
        }

        if (!StarManager.TrySpendStars(Mathf.Max(0, cost)))
        {
            return false;
        }

        PlayerPrefs.SetInt(GetKey(type), GetUpgradeLevel(type) + 1);
        PlayerPrefs.Save();
        return true;
    }

    public static float GetDamageMultiplier(UpgradeType type)
    {
        return 1f + GetUpgradeLevel(type) * 0.1f;
    }

    public static bool IsMaxLevel(UpgradeType type)
    {
        return GetUpgradeLevel(type) >= MaxLevel;
    }

    private static string GetKey(UpgradeType type)
    {
        return UpgradePrefix + type;
    }
}
