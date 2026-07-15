public class MageTower : TowerBase
{
    protected override void Reset()
    {
        base.Reset();
        towerName = "Mage Tower";
        towerDescription = "Slower tower with high single-target damage.";
        range = 3.5f;
        damage = 14f;
        attackRate = 0.65f;
        sellGoldValue = 55;
        upgradeCost.gold = 90;
        upgradeCost.stone = 10;
    }

    protected override float GetDamageMultiplier()
    {
        return UpgradeSaveManager.GetDamageMultiplier(UpgradeType.MageDamage)
            * LootBoxManager.GetActiveRarityDamageMultiplier(LootItemType.MageTower);
    }
}
