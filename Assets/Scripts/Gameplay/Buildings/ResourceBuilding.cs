using TMPro;
using UnityEngine;

public class ResourceBuilding : MonoBehaviour
{
    public string buildingName = "Resource Building";
    public ResourceType producedResource = ResourceType.Wood;
    public ResourceManager resourceManager;
    public int level = 1;
    public int maxLevel = 3;
    public int amountPerTick = 5;
    public float tickInterval = 5f;
    public ResourceCost upgradeCost = new ResourceCost();
    public Sprite icon;
    [TextArea] public string description = "Produces resources over time.";
    public TMP_Text floatingText;
    public ResourceBuildingUI productionUI;
    public bool autoCreateProductionUI = true;
    public Vector3 productionUIOffset = new Vector3(0f, 0.85f, 0f);
    public FloatingResourceIcon floatingIconPrefab;
    public Sprite floatingIconSprite;
    public Vector3 floatingIconOffset = new Vector3(0f, 0.95f, 0f);
    public float amountUpgradeMultiplier = 1.5f;

    [HideInInspector] public ResourceBuildSpot buildSpot;

    private float tickTimer;

    private void Start()
    {
        tickTimer = Mathf.Max(0.1f, tickInterval);
        EnsureProductionUI();
        UpdateProductionTimer();
        UpdateFloatingText(string.Empty);
    }

    private void OnValidate()
    {
        if (producedResource == ResourceType.Gold)
        {
            producedResource = ResourceType.Wood;
        }

        maxLevel = Mathf.Max(1, maxLevel);
        level = Mathf.Clamp(level, 1, maxLevel);
        amountPerTick = Mathf.Max(0, amountPerTick);
        tickInterval = Mathf.Max(0.1f, tickInterval);
        amountUpgradeMultiplier = Mathf.Max(1f, amountUpgradeMultiplier);

        if (upgradeCost == null)
        {
            upgradeCost = new ResourceCost();
        }
    }

    private void Update()
    {
        if (resourceManager == null || amountPerTick <= 0)
        {
            UpdateProductionTimer();
            return;
        }

        tickTimer -= Time.deltaTime;

        if (tickTimer > 0f)
        {
            UpdateProductionTimer();
            return;
        }

        ProduceResource();
        tickTimer = Mathf.Max(0.1f, tickInterval);
        UpdateProductionTimer();
    }

    public bool CanUpgrade()
    {
        return level < maxLevel;
    }

    public bool Upgrade()
    {
        if (!CanUpgrade())
        {
            return false;
        }

        level++;
        amountPerTick = Mathf.Max(amountPerTick + 1, Mathf.CeilToInt(amountPerTick * amountUpgradeMultiplier));
        return true;
    }

    public string GetStatsText()
    {
        string upgradeText = CanUpgrade() && upgradeCost != null ? upgradeCost.ToReadableString() : "Max";

        return "Level: " + level + "/" + maxLevel
            + "\nProduces: +" + amountPerTick + " " + GetResourceName()
            + "\nEvery: " + tickInterval.ToString("0.##") + "s"
            + "\nUpgrade: " + upgradeText;
    }

    public void SetBuildSpot(ResourceBuildSpot spot)
    {
        buildSpot = spot;
    }

    private void ProduceResource()
    {
        ResourceType resource = producedResource == ResourceType.Stone ? ResourceType.Stone : ResourceType.Wood;
        resourceManager.AddResource(resource, amountPerTick);
        UpdateFloatingText("+" + amountPerTick + " " + GetResourceName());
        SpawnFloatingIcon();
    }

    private void EnsureProductionUI()
    {
        if (productionUI != null || !autoCreateProductionUI)
        {
            return;
        }

        Transform existing = transform.Find("ProductionTimer");

        if (existing != null)
        {
            productionUI = existing.GetComponent<ResourceBuildingUI>();
        }

        if (productionUI == null)
        {
            GameObject timerObject = new GameObject("ProductionTimer");
            timerObject.transform.SetParent(transform);
            timerObject.transform.localPosition = productionUIOffset;
            timerObject.transform.localRotation = Quaternion.identity;
            timerObject.transform.localScale = Vector3.one;
            productionUI = timerObject.AddComponent<ResourceBuildingUI>();
        }
    }

    private void UpdateProductionTimer()
    {
        EnsureProductionUI();

        if (productionUI != null)
        {
            productionUI.SetRemaining(tickTimer);
        }
    }

    private void SpawnFloatingIcon()
    {
        Sprite sprite = floatingIconSprite != null ? floatingIconSprite : icon;
        Vector3 spawnPosition = transform.position + floatingIconOffset;
        FloatingResourceIcon effect = null;

        if (floatingIconPrefab != null)
        {
            effect = Instantiate(floatingIconPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            GameObject effectObject = new GameObject("FloatingResourceIcon");
            effectObject.transform.position = spawnPosition;
            effect = effectObject.AddComponent<FloatingResourceIcon>();
        }

        if (effect != null)
        {
            effect.Initialize(sprite);
        }
    }

    private void UpdateFloatingText(string text)
    {
        if (floatingText != null)
        {
            floatingText.text = text;
        }
    }

    private string GetResourceName()
    {
        return producedResource == ResourceType.Stone ? "Stone" : "Wood";
    }

    private void OnMouseDown()
    {
        if (EntityInfoProvider.ShowFor(gameObject))
        {
            return;
        }

        EntityInfoPanelUI panel = EntityInfoPanelUI.Instance;

        if (panel != null)
        {
            panel.Show(buildingName, description, GetStatsText(), icon);
        }
    }
}
