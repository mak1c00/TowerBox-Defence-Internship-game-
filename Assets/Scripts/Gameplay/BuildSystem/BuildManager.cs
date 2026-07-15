using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BuildOption
{
    public string optionName;
    public GameObject prefab;
    public Sprite icon;
    public ResourceCost cost = new ResourceCost();
    [TextArea] public string description;
}

public class BuildManager : MonoBehaviour
{
    public ResourceManager resourceManager;
    public BuildMenuUI buildMenuUI;
    public TowerMenuUI towerMenuUI;
    public ResourceBuildMenuUI resourceBuildMenuUI;
    public List<BuildOption> towerOptions = new List<BuildOption>();
    public List<BuildOption> resourceOptions = new List<BuildOption>();

    public void OpenTowerBuildMenu(TowerBuildSpot spot)
    {
        if (spot == null || buildMenuUI == null)
        {
            return;
        }

        HideMenus();
        buildMenuUI.Show(spot, towerOptions, this);
    }

    public void OpenTowerMenu(TowerBase tower)
    {
        if (tower == null || towerMenuUI == null)
        {
            return;
        }

        HideMenus();
        towerMenuUI.Show(tower, this);
    }

    public void OpenResourceBuildMenu(ResourceBuildSpot spot)
    {
        if (spot == null || resourceBuildMenuUI == null)
        {
            return;
        }

        HideMenus();
        resourceBuildMenuUI.Show(spot, resourceOptions, this);
    }

    public bool TryBuildTower(TowerBuildSpot spot, BuildOption option)
    {
        if (spot == null || option == null || option.prefab == null)
        {
            return false;
        }

        if (!spot.CanBuild())
        {
            return false;
        }

        if (option.prefab.GetComponent<TowerBase>() == null)
        {
            Debug.LogWarning("Tower build option prefab must have a TowerBase component.", this);
            return false;
        }

        if (!SpendCost(option.cost))
        {
            return false;
        }

        TowerBase tower = spot.Build(option.prefab);

        if (tower == null)
        {
            RefundCost(option.cost);
            return false;
        }

        if (buildMenuUI != null)
        {
            buildMenuUI.Hide();
        }

        SoundManager.Instance?.PlayTowerBuild();
        return true;
    }

    public bool TryBuildResourceBuilding(ResourceBuildSpot spot, BuildOption option)
    {
        if (spot == null || option == null || option.prefab == null)
        {
            return false;
        }

        if (!spot.CanBuild())
        {
            return false;
        }

        if (option.prefab.GetComponent<ResourceBuilding>() == null)
        {
            Debug.LogWarning("Resource build option prefab must have a ResourceBuilding component.", this);
            return false;
        }

        if (!SpendCost(option.cost))
        {
            return false;
        }

        ResourceBuilding building = spot.Build(option.prefab);

        if (building == null)
        {
            RefundCost(option.cost);
            return false;
        }

        if (building.resourceManager == null)
        {
            building.resourceManager = resourceManager;
        }

        if (resourceBuildMenuUI != null)
        {
            resourceBuildMenuUI.Hide();
        }

        return true;
    }

    public bool TryUpgradeTower(TowerBase tower)
    {
        if (tower == null || !tower.CanUpgrade())
        {
            return false;
        }

        if (!SpendCost(tower.upgradeCost))
        {
            return false;
        }

        bool upgraded = tower.Upgrade();

        if (!upgraded)
        {
            RefundCost(tower.upgradeCost);
            return false;
        }

        if (towerMenuUI != null)
        {
            towerMenuUI.Show(tower, this);
        }

        SoundManager.Instance?.PlayUpgrade();
        return true;
    }

    public bool TrySellTower(TowerBase tower)
    {
        if (tower == null)
        {
            return false;
        }

        if (resourceManager != null && tower.sellGoldValue > 0)
        {
            resourceManager.AddGold(tower.sellGoldValue);
        }

        tower.Sell();

        if (towerMenuUI != null)
        {
            towerMenuUI.Hide();
        }

        return true;
    }

    public bool CanAfford(ResourceCost cost)
    {
        if (cost == null || cost.IsFree())
        {
            return true;
        }

        return resourceManager != null && resourceManager.CanAfford(cost);
    }

    public bool CanUpgradeTower(TowerBase tower)
    {
        return tower != null && tower.CanUpgrade() && CanAfford(tower.upgradeCost);
    }

    private bool SpendCost(ResourceCost cost)
    {
        if (cost == null || cost.IsFree())
        {
            return true;
        }

        if (resourceManager == null)
        {
            Debug.LogWarning("BuildManager needs a ResourceManager to spend resources.", this);
            return false;
        }

        return resourceManager.Spend(cost);
    }

    private void RefundCost(ResourceCost cost)
    {
        if (resourceManager == null || cost == null)
        {
            return;
        }

        if (cost.gold > 0)
        {
            resourceManager.AddGold(cost.gold);
        }

        if (cost.wood > 0)
        {
            resourceManager.AddWood(cost.wood);
        }

        if (cost.stone > 0)
        {
            resourceManager.AddStone(cost.stone);
        }
    }

    private void HideMenus()
    {
        if (buildMenuUI != null)
        {
            buildMenuUI.Hide();
        }

        if (towerMenuUI != null)
        {
            towerMenuUI.Hide();
        }

        if (resourceBuildMenuUI != null)
        {
            resourceBuildMenuUI.Hide();
        }
    }
}
