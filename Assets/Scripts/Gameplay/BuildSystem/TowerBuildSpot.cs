using UnityEngine;

public class TowerBuildSpot : MonoBehaviour
{
    public Transform buildPoint;
    public TowerBase currentTower;
    public BuildManager buildManager;
    public bool isOccupied;

    private void OnMouseDown()
    {
        RefreshOccupiedState();

        if (CanBuild())
        {
            if (buildManager != null)
            {
                buildManager.OpenTowerBuildMenu(this);
            }

            EntityInfoProvider.ShowFor(gameObject);
            return;
        }

        if (currentTower != null && buildManager != null)
        {
            buildManager.OpenTowerMenu(currentTower);
        }
    }

    public bool CanBuild()
    {
        RefreshOccupiedState();
        return !isOccupied && currentTower == null;
    }

    public TowerBase Build(GameObject towerPrefab)
    {
        if (towerPrefab == null || !CanBuild())
        {
            return null;
        }

        Vector3 spawnPosition = buildPoint != null ? buildPoint.position : transform.position;
        GameObject towerObject = Instantiate(towerPrefab, spawnPosition, Quaternion.identity);
        TowerBase tower = towerObject.GetComponent<TowerBase>();

        if (tower == null)
        {
            Debug.LogWarning("Built tower prefab is missing a TowerBase component.", towerObject);
            Destroy(towerObject);
            return null;
        }

        currentTower = tower;
        isOccupied = true;
        tower.SetBuildSpot(this);
        return tower;
    }

    public void ClearSpot()
    {
        currentTower = null;
        isOccupied = false;
    }

    private void RefreshOccupiedState()
    {
        if (currentTower == null)
        {
            isOccupied = false;
            return;
        }

        isOccupied = true;
    }
}
