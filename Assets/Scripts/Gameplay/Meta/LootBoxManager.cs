using UnityEngine;

public enum LootRarity
{
    Common,
    Rare,
    Legendary
}

public enum LootItemType
{
    ArcherTower,
    MageTower,
    CannonTower,
    BarracksTower,
    Hero
}

public enum ChestType
{
    Basic,
    Rare,
    Legendary,
    Tower,
    Hero
}

public class LootReward
{
    public LootItemType itemType;
    public LootRarity rarity;
    public bool isDuplicate;
    public int duplicateStarsReward = 1;
}

public static class LootBoxManager
{
    private const string UnlockPrefix = "Meta_LootUnlocked_";
    private const string ActivePrefix = "Meta_LootActive_";
    private const string ChestPrefix = "Meta_ChestCount_";

    private static readonly LootItemType[] AllItems =
    {
        LootItemType.ArcherTower,
        LootItemType.MageTower,
        LootItemType.CannonTower,
        LootItemType.BarracksTower,
        LootItemType.Hero
    };

    private static readonly LootItemType[] TowerItems =
    {
        LootItemType.ArcherTower,
        LootItemType.MageTower,
        LootItemType.CannonTower,
        LootItemType.BarracksTower
    };

    public static LootReward OpenChest(ChestType chestType)
    {
        if (!TryConsumeChest(chestType))
        {
            return null;
        }

        LootItemType itemType = RollItemType(chestType);
        LootRarity rarity = RollRarity(chestType);
        bool duplicate = IsUnlocked(itemType, rarity);

        LootReward reward = new LootReward
        {
            itemType = itemType,
            rarity = rarity,
            isDuplicate = duplicate,
            duplicateStarsReward = 1
        };

        if (duplicate)
        {
            StarManager.AddStarsForDebug(reward.duplicateStarsReward);
        }
        else
        {
            Unlock(itemType, rarity);
        }

        PlayerPrefs.Save();
        return reward;
    }

    public static bool IsUnlocked(LootItemType itemType, LootRarity rarity)
    {
        if (rarity == LootRarity.Common)
        {
            return true;
        }

        return PlayerPrefs.GetInt(GetUnlockKey(itemType, rarity), 0) == 1;
    }

    public static void Unlock(LootItemType itemType, LootRarity rarity)
    {
        if (rarity == LootRarity.Common)
        {
            return;
        }

        PlayerPrefs.SetInt(GetUnlockKey(itemType, rarity), 1);
        PlayerPrefs.Save();
    }

    public static LootRarity GetActiveRarity(LootItemType itemType)
    {
        LootRarity rarity = (LootRarity)PlayerPrefs.GetInt(ActivePrefix + itemType, (int)LootRarity.Common);
        return IsUnlocked(itemType, rarity) ? rarity : LootRarity.Common;
    }

    public static void SetActiveRarity(LootItemType itemType, LootRarity rarity)
    {
        if (!IsUnlocked(itemType, rarity))
        {
            return;
        }

        PlayerPrefs.SetInt(ActivePrefix + itemType, (int)rarity);
        PlayerPrefs.Save();
    }

    public static float GetActiveRarityDamageMultiplier(LootItemType itemType)
    {
        LootRarity rarity = GetActiveRarity(itemType);

        if (rarity == LootRarity.Rare)
        {
            return 1.03f;
        }

        if (rarity == LootRarity.Legendary)
        {
            return 1.05f;
        }

        return 1f;
    }

    public static int GetChestCount(ChestType chestType)
    {
        return PlayerPrefs.GetInt(ChestPrefix + chestType, 0);
    }

    public static void AddChest(ChestType chestType, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(ChestPrefix + chestType, GetChestCount(chestType) + amount);
        PlayerPrefs.Save();
    }

    public static bool TryConsumeChest(ChestType chestType)
    {
        int count = GetChestCount(chestType);

        if (count <= 0)
        {
            return false;
        }

        PlayerPrefs.SetInt(ChestPrefix + chestType, count - 1);
        PlayerPrefs.Save();
        return true;
    }

    public static void AddTestChestsForDebug()
    {
        AddChest(ChestType.Basic, 3);
        AddChest(ChestType.Rare, 2);
        AddChest(ChestType.Legendary, 1);
        AddChest(ChestType.Tower, 2);
        AddChest(ChestType.Hero, 2);
    }

    public static string GetItemDisplayName(LootItemType itemType)
    {
        switch (itemType)
        {
            case LootItemType.ArcherTower:
                return "Archer Tower";
            case LootItemType.MageTower:
                return "Mage Tower";
            case LootItemType.CannonTower:
                return "Cannon Tower";
            case LootItemType.BarracksTower:
                return "Barracks Tower";
            case LootItemType.Hero:
                return "Hero";
            default:
                return itemType.ToString();
        }
    }

    public static string GetRarityDisplayName(LootRarity rarity)
    {
        return rarity.ToString();
    }

    public static string GetChestDisplayName(ChestType chestType)
    {
        return chestType + " Chest";
    }

    private static LootItemType RollItemType(ChestType chestType)
    {
        if (chestType == ChestType.Hero)
        {
            return LootItemType.Hero;
        }

        LootItemType[] pool = chestType == ChestType.Tower ? TowerItems : AllItems;
        return pool[Random.Range(0, pool.Length)];
    }

    private static LootRarity RollRarity(ChestType chestType)
    {
        float roll = Random.value;

        switch (chestType)
        {
            case ChestType.Rare:
                if (roll < 0.4f)
                {
                    return LootRarity.Common;
                }

                return roll < 0.9f ? LootRarity.Rare : LootRarity.Legendary;
            case ChestType.Legendary:
                return roll < 0.6f ? LootRarity.Rare : LootRarity.Legendary;
            case ChestType.Tower:
                if (roll < 0.65f)
                {
                    return LootRarity.Common;
                }

                return roll < 0.95f ? LootRarity.Rare : LootRarity.Legendary;
            case ChestType.Hero:
                if (roll < 0.6f)
                {
                    return LootRarity.Common;
                }

                return roll < 0.95f ? LootRarity.Rare : LootRarity.Legendary;
            default:
                if (roll < 0.75f)
                {
                    return LootRarity.Common;
                }

                return roll < 0.98f ? LootRarity.Rare : LootRarity.Legendary;
        }
    }

    private static string GetUnlockKey(LootItemType itemType, LootRarity rarity)
    {
        return UnlockPrefix + itemType + "_" + rarity;
    }
}
