using UnityEngine;

public class ResourceBuildSpot : MonoBehaviour
{
    public Transform buildPoint;
    public ResourceBuilding currentBuilding;
    public BuildManager buildManager;
    public bool isOccupied;

    private void OnMouseDown()
    {
        RefreshOccupiedState();

        if (CanBuild())
        {
            if (buildManager != null)
            {
                buildManager.OpenResourceBuildMenu(this);
            }

            EntityInfoProvider.ShowFor(gameObject);
            return;
        }

        ShowCurrentBuildingInfo();
    }

    public bool CanBuild()
    {
        RefreshOccupiedState();
        return !isOccupied && currentBuilding == null;
    }

    public ResourceBuilding Build(GameObject prefab)
    {
        if (prefab == null || !CanBuild())
        {
            return null;
        }

        Vector3 spawnPosition = buildPoint != null ? buildPoint.position : transform.position;
        GameObject buildingObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        ResourceBuilding building = buildingObject.GetComponent<ResourceBuilding>();

        if (building == null)
        {
            Debug.LogWarning("Built resource prefab is missing a ResourceBuilding component.", buildingObject);
            Destroy(buildingObject);
            return null;
        }

        currentBuilding = building;
        isOccupied = true;
        building.SetBuildSpot(this);
        return building;
    }

    public void ClearSpot()
    {
        currentBuilding = null;
        isOccupied = false;
    }

    private void ShowCurrentBuildingInfo()
    {
        if (currentBuilding == null || EntityInfoPanelUI.Instance == null)
        {
            return;
        }

        EntityInfoPanelUI.Instance.Show(
            currentBuilding.buildingName,
            currentBuilding.description,
            currentBuilding.GetStatsText(),
            currentBuilding.icon);
    }

    private void RefreshOccupiedState()
    {
        if (currentBuilding == null)
        {
            isOccupied = false;
            return;
        }

        isOccupied = true;
    }
}
