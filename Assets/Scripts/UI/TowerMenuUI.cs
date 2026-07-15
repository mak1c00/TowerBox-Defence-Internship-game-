using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerMenuUI : MonoBehaviour
{
    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text statsText;
    public Button upgradeButton;
    public Button sellButton;
    public Button closeButton;
    public Button rallyButton;
    public TMP_Text rallyButtonText;

    private TowerBase selectedTower;
    private BuildManager selectedManager;
    private BarracksTower rallyPlacementTower;
    private Camera mainCamera;

    private void Awake()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (rallyPlacementTower == null)
        {
            return;
        }

        Vector3 screenPosition;

        if (!TryGetPointerDown(out screenPosition) || IsPointerOverUI())
        {
            return;
        }

        Vector3 worldPosition;

        if (!TryGetWorldPosition(screenPosition, out worldPosition))
        {
            return;
        }

        BarracksTower tower = rallyPlacementTower;
        rallyPlacementTower = null;
        tower.SetRallyPoint(worldPosition);
        Show(tower, selectedManager);
    }

    public void Show(TowerBase tower, BuildManager manager)
    {
        if (selectedTower != null && selectedTower != tower)
        {
            selectedTower.HideRange();
        }

        selectedTower = tower;
        selectedManager = manager;

        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        if (selectedTower != null)
        {
            selectedTower.ShowRange();
        }

        if (titleText != null)
        {
            titleText.text = tower != null ? tower.towerName : string.Empty;
        }

        if (statsText != null)
        {
            statsText.text = tower != null ? tower.GetStatsText() : string.Empty;
        }

        WireUpgradeButton(tower, manager);
        WireSellButton(tower, manager);
        WireRallyButton(tower as BarracksTower);
    }

    public void Hide()
    {
        if (selectedTower != null)
        {
            selectedTower.HideRange();
            selectedTower = null;
        }

        selectedManager = null;
        rallyPlacementTower = null;

        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void WireRallyButton(BarracksTower barracks)
    {
        if (rallyButton == null)
        {
            return;
        }

        rallyButton.onClick.RemoveAllListeners();
        rallyButton.gameObject.SetActive(barracks != null);
        rallyButton.interactable = barracks != null;

        if (rallyButtonText != null)
        {
            rallyButtonText.text = "Set Rally";
        }

        if (barracks != null)
        {
            rallyButton.onClick.AddListener(delegate
            {
                BeginRallyPlacement(barracks);
            });
        }
    }

    private void BeginRallyPlacement(BarracksTower barracks)
    {
        rallyPlacementTower = barracks;

        if (rallyButtonText != null)
        {
            rallyButtonText.text = "Click Map";
        }
    }

    private void WireUpgradeButton(TowerBase tower, BuildManager manager)
    {
        if (upgradeButton == null)
        {
            return;
        }

        upgradeButton.onClick.RemoveAllListeners();
        upgradeButton.interactable = tower != null && manager != null && manager.CanUpgradeTower(tower);

        if (upgradeButton.interactable)
        {
            upgradeButton.onClick.AddListener(delegate
            {
                manager.TryUpgradeTower(tower);
            });
        }
    }

    private void WireSellButton(TowerBase tower, BuildManager manager)
    {
        if (sellButton == null)
        {
            return;
        }

        sellButton.onClick.RemoveAllListeners();
        sellButton.interactable = tower != null && manager != null;

        if (sellButton.interactable)
        {
            sellButton.onClick.AddListener(delegate
            {
                manager.TrySellTower(tower);
            });
        }
    }

    private bool TryGetPointerDown(out Vector3 screenPosition)
    {
        screenPosition = Vector3.zero;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                screenPosition = touch.position;
                return true;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            screenPosition = Input.mousePosition;
            return true;
        }

        return false;
    }

    private bool TryGetWorldPosition(Vector3 screenPosition, out Vector3 worldPosition)
    {
        worldPosition = Vector3.zero;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return false;
        }

        screenPosition.z = Mathf.Abs(mainCamera.transform.position.z);
        worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;
        return true;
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
