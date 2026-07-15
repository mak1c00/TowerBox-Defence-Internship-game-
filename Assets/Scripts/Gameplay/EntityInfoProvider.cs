using UnityEngine;
using UnityEngine.EventSystems;

public class EntityInfoProvider : MonoBehaviour
{
    public Sprite icon;
    public string displayName;
    [TextArea] public string description;
    public bool autoGenerateStats = true;

    public static bool ShowFor(GameObject target)
    {
        if (target == null)
        {
            return false;
        }

        EntityInfoProvider provider = target.GetComponentInParent<EntityInfoProvider>();

        if (provider == null)
        {
            return false;
        }

        provider.ShowInfo();
        return true;
    }

    public void ShowInfo()
    {
        EntityInfoPanelUI panel = EntityInfoPanelUI.Instance;

        if (panel == null)
        {
            return;
        }

        panel.Show(GetDisplayName(), GetDescription(), autoGenerateStats ? GetGeneratedStats() : string.Empty, GetIcon());
    }

    private void OnMouseDown()
    {
        if (HasNativeClickHandler() || IsPointerOverUI())
        {
            return;
        }

        ShowInfo();
    }

    private string GetDisplayName()
    {
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            return displayName;
        }

        TowerBase tower = GetComponentInParent<TowerBase>();
        if (tower != null && !string.IsNullOrWhiteSpace(tower.towerName)) return tower.towerName;

        ResourceBuilding building = GetComponentInParent<ResourceBuilding>();
        if (building != null && !string.IsNullOrWhiteSpace(building.buildingName)) return building.buildingName;

        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy != null && !string.IsNullOrWhiteSpace(enemy.enemyName)) return enemy.enemyName;

        HeroUnit hero = GetComponentInParent<HeroUnit>();
        if (hero != null && !string.IsNullOrWhiteSpace(hero.heroName)) return hero.heroName;

        SoldierUnit soldier = GetComponentInParent<SoldierUnit>();
        if (soldier != null && !string.IsNullOrWhiteSpace(soldier.unitName)) return soldier.unitName;

        if (GetComponentInParent<TowerBuildSpot>() != null) return "Tower Build Spot";
        if (GetComponentInParent<ResourceBuildSpot>() != null) return "Resource Build Spot";

        return gameObject.name;
    }

    private string GetDescription()
    {
        if (!string.IsNullOrWhiteSpace(description))
        {
            return description;
        }

        TowerBase tower = GetComponentInParent<TowerBase>();
        if (tower != null) return tower.towerDescription;

        ResourceBuilding building = GetComponentInParent<ResourceBuilding>();
        if (building != null) return building.description;

        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy != null) return enemy.moveType == EnemyMoveType.Flying ? "Flying enemy." : "Ground enemy.";

        if (GetComponentInParent<HeroUnit>() != null) return "Hero melee fighter.";
        if (GetComponentInParent<SoldierUnit>() != null) return "Allied melee unit.";
        if (GetComponentInParent<TowerBuildSpot>() != null) return "Build a combat tower here.";
        if (GetComponentInParent<ResourceBuildSpot>() != null) return "Build a resource production building here.";

        return string.Empty;
    }

    private string GetGeneratedStats()
    {
        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            return "HP: " + enemy.CurrentHealth.ToString("0") + "/" + enemy.maxHealth.ToString("0")
                + "\nDamage: " + enemy.meleeDamage.ToString("0.##")
                + "\nBase Damage: " + enemy.damageToBase
                + "\nSpeed: " + enemy.moveSpeed.ToString("0.##")
                + "\nRewards: " + GetEnemyRewardText(enemy);
        }

        HeroUnit hero = GetComponentInParent<HeroUnit>();
        if (hero != null) return hero.GetStatsText();

        SoldierUnit soldier = GetComponentInParent<SoldierUnit>();
        if (soldier != null) return soldier.GetStatsText();

        TowerBase tower = GetComponentInParent<TowerBase>();
        if (tower != null) return tower.GetStatsText();

        ResourceBuilding building = GetComponentInParent<ResourceBuilding>();
        if (building != null) return building.GetStatsText();

        TowerBuildSpot towerSpot = GetComponentInParent<TowerBuildSpot>();
        if (towerSpot != null) return "Occupied: " + (towerSpot.CanBuild() ? "No" : "Yes");

        ResourceBuildSpot resourceSpot = GetComponentInParent<ResourceBuildSpot>();
        if (resourceSpot != null) return "Occupied: " + (resourceSpot.CanBuild() ? "No" : "Yes");

        return string.Empty;
    }

    private Sprite GetIcon()
    {
        if (icon != null)
        {
            return icon;
        }

        TowerBase tower = GetComponentInParent<TowerBase>();
        if (tower != null && tower.icon != null) return tower.icon;

        ResourceBuilding building = GetComponentInParent<ResourceBuilding>();
        if (building != null && building.icon != null) return building.icon;

        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        return spriteRenderer != null ? spriteRenderer.sprite : null;
    }

    private string GetEnemyRewardText(Enemy enemy)
    {
        string text = enemy.goldReward + " Gold";

        if (enemy.woodReward > 0)
        {
            text += ", " + enemy.woodReward + " Wood";
        }

        if (enemy.stoneReward > 0)
        {
            text += ", " + enemy.stoneReward + " Stone";
        }

        return text;
    }

    private bool HasNativeClickHandler()
    {
        return GetComponent<TowerBase>() != null
            || GetComponent<ResourceBuilding>() != null
            || GetComponent<Enemy>() != null
            || GetComponent<HeroUnit>() != null
            || GetComponent<SoldierUnit>() != null
            || GetComponent<TowerBuildSpot>() != null
            || GetComponent<ResourceBuildSpot>() != null;
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        if (Input.touchCount > 0)
        {
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        }

        return EventSystem.current.IsPointerOverGameObject();
    }
}
