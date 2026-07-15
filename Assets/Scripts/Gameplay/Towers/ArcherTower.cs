public class ArcherTower : TowerBase
{
    protected override void Reset()
    {
        base.Reset();
        towerName = "Archer Tower";
        towerDescription = "Fast single-target tower.";
        range = 4f;
        damage = 5f;
        attackRate = 1.5f;
        sellGoldValue = 35;
        upgradeCost.gold = 60;
        upgradeCost.wood = 10;
    }

    protected override float GetDamageMultiplier()
    {
        return UpgradeSaveManager.GetDamageMultiplier(UpgradeType.ArcherDamage)
            * LootBoxManager.GetActiveRarityDamageMultiplier(LootItemType.ArcherTower);
    }
}
