using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarracksTower : TowerBase
{
    public GameObject soldierPrefab;
    public Transform[] soldierPoints;
    public int soldierCount = 3;
    public float respawnDelay = 5f;

    [Header("Rally")]
    public Transform rallyFlag;
    public float rallyRadius = 2.5f;
    public float rallySpacing = 0.35f;
    public bool showRuntimeRallyFlag = true;

    private readonly List<SoldierUnit> soldiers = new List<SoldierUnit>();
    private bool[] respawning;
    private bool missingPrefabWarned;
    private Vector3 rallyPoint;
    private bool hasRallyPoint;
    private static Sprite generatedRallyFlagSprite;

    protected override void Reset()
    {
        base.Reset();
        towerName = "Barracks";
        towerDescription = "Deploys melee soldiers near the road.";
        range = 0f;
        damage = 0f;
        attackRate = 0f;
        sellGoldValue = 60;
        projectilePrefab = null;
        upgradeCost.gold = 85;
        upgradeCost.wood = 25;
    }

    protected override void OnValidate()
    {
        base.OnValidate();
        soldierCount = Mathf.Max(0, soldierCount);
        respawnDelay = Mathf.Max(0f, respawnDelay);
        rallyRadius = Mathf.Max(0f, rallyRadius);
        rallySpacing = Mathf.Max(0.05f, rallySpacing);
    }

    private void Start()
    {
        InitializeRallyPoint();
        EnsureRallyFlag();
        EnsureSoldierSlots();
        SpawnInitialSoldiers();
    }

    protected override void Update()
    {
        MaintainSoldiers();
    }

    public void SetRallyPoint(Vector3 position)
    {
        rallyPoint = ClampRallyPoint(position);
        hasRallyPoint = true;
        EnsureRallyFlag();
        UpdateRallyFlag();
        UpdateSoldierHomePositions();
    }

    public override Enemy FindTarget()
    {
        return null;
    }

    public override void Attack(Enemy target)
    {
    }

    public override bool Upgrade()
    {
        bool upgraded = base.Upgrade();

        if (upgraded)
        {
            BuffExistingSoldiers();
        }

        return upgraded;
    }

    public override string GetStatsText()
    {
        return "Level: " + level + "/" + maxLevel
            + "\nSoldiers: " + GetLivingSoldierCount() + "/" + soldierCount
            + "\nRespawn: " + respawnDelay.ToString("0.##") + "s"
            + "\nRally Radius: " + rallyRadius.ToString("0.##")
            + "\nRally: " + GetRallyCenter().x.ToString("0.#") + ", " + GetRallyCenter().y.ToString("0.#")
            + "\nUpgrade: " + (CanUpgrade() && upgradeCost != null ? upgradeCost.ToReadableString() : "Max")
            + "\nSell: " + sellGoldValue + " Gold";
    }

    private void MaintainSoldiers()
    {
        EnsureSoldierSlots();

        if (soldierPrefab == null)
        {
            WarnMissingPrefabOnce();
            return;
        }

        for (int i = 0; i < soldiers.Count; i++)
        {
            if (soldiers[i] == null && !respawning[i])
            {
                StartCoroutine(RespawnSoldier(i));
            }
        }
    }

    private void SpawnInitialSoldiers()
    {
        if (soldierPrefab == null)
        {
            WarnMissingPrefabOnce();
            return;
        }

        for (int i = 0; i < soldiers.Count; i++)
        {
            SpawnSoldier(i);
        }
    }

    private IEnumerator RespawnSoldier(int index)
    {
        respawning[index] = true;
        yield return new WaitForSeconds(respawnDelay);
        SpawnSoldier(index);
        respawning[index] = false;
    }

    private void SpawnSoldier(int index)
    {
        if (soldierPrefab == null || index < 0 || index >= soldiers.Count)
        {
            return;
        }

        Vector3 spawnPosition = GetSoldierPosition(index);
        GameObject soldierObject = Instantiate(soldierPrefab, spawnPosition, Quaternion.identity, transform);
        SoldierUnit soldier = soldierObject.GetComponent<SoldierUnit>();

        if (soldier == null)
        {
            Debug.LogWarning("Soldier prefab is missing a SoldierUnit component.", soldierObject);
            Destroy(soldierObject);
            return;
        }

        soldier.SetHomePosition(spawnPosition);
        ApplyLevelStats(soldier);
        soldiers[index] = soldier;
    }

    private void EnsureSoldierSlots()
    {
        int desiredCount = Mathf.Max(0, soldierCount);

        while (soldiers.Count < desiredCount)
        {
            soldiers.Add(null);
        }

        while (soldiers.Count > desiredCount)
        {
            soldiers.RemoveAt(soldiers.Count - 1);
        }

        if (respawning == null || respawning.Length != desiredCount)
        {
            respawning = new bool[desiredCount];
        }
    }

    private Vector3 GetSoldierPosition(int index)
    {
        if (hasRallyPoint)
        {
            return GetRallySoldierPosition(index);
        }

        if (soldierPoints != null && index >= 0 && index < soldierPoints.Length && soldierPoints[index] != null)
        {
            return soldierPoints[index].position;
        }

        float spacing = 0.45f;
        float centeredIndex = index - (Mathf.Max(1, soldierCount) - 1) * 0.5f;
        return transform.position + new Vector3(centeredIndex * spacing, -0.45f, 0f);
    }

    private Vector3 GetRallyCenter()
    {
        if (!hasRallyPoint)
        {
            InitializeRallyPoint();
        }

        return rallyPoint;
    }

    private Vector3 GetRallySoldierPosition(int index)
    {
        Vector3 center = GetRallyCenter();

        if (soldierCount <= 1)
        {
            return center;
        }

        float angle = (Mathf.PI * 2f * index) / Mathf.Max(1, soldierCount);
        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * rallySpacing;
        offset.y *= 0.65f;
        return center + offset;
    }

    private void InitializeRallyPoint()
    {
        if (hasRallyPoint)
        {
            return;
        }

        if (soldierPoints != null && soldierPoints.Length > 0 && soldierPoints[0] != null)
        {
            rallyPoint = soldierPoints[0].position;
        }
        else
        {
            rallyPoint = transform.position + new Vector3(0f, -0.55f, 0f);
        }

        rallyPoint = ClampRallyPoint(rallyPoint);
        hasRallyPoint = true;
    }

    private Vector3 ClampRallyPoint(Vector3 position)
    {
        position.z = transform.position.z;

        Vector3 center = transform.position;
        center.z = position.z;

        Vector3 offset = position - center;
        offset.z = 0f;

        if (rallyRadius > 0f && offset.magnitude > rallyRadius)
        {
            position = center + offset.normalized * rallyRadius;
        }

        position.z = transform.position.z;
        return position;
    }

    private void UpdateSoldierHomePositions()
    {
        for (int i = 0; i < soldiers.Count; i++)
        {
            if (soldiers[i] != null && !soldiers[i].isDead)
            {
                soldiers[i].SetHomePosition(GetRallySoldierPosition(i));
            }
        }
    }

    private void EnsureRallyFlag()
    {
        if (rallyFlag == null)
        {
            Transform existingFlag = transform.Find("RallyFlag");

            if (existingFlag != null)
            {
                rallyFlag = existingFlag;
            }
        }

        if (rallyFlag == null && showRuntimeRallyFlag)
        {
            GameObject flagObject = new GameObject("RallyFlag");
            flagObject.transform.SetParent(transform);
            rallyFlag = flagObject.transform;
        }

        if (rallyFlag == null)
        {
            return;
        }

        SpriteRenderer spriteRenderer = rallyFlag.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            spriteRenderer = rallyFlag.gameObject.AddComponent<SpriteRenderer>();
        }

        if (spriteRenderer.sprite == null)
        {
            spriteRenderer.sprite = GetGeneratedRallyFlagSprite();
            spriteRenderer.color = new Color(1f, 0.25f, 0.15f, 0.95f);
            spriteRenderer.sortingOrder = 20;
        }

        UpdateRallyFlag();
    }

    private void UpdateRallyFlag()
    {
        if (rallyFlag == null)
        {
            return;
        }

        rallyFlag.position = GetRallyCenter() + new Vector3(0f, 0.25f, 0f);
        rallyFlag.localScale = Vector3.one * 0.45f;
        rallyFlag.gameObject.SetActive(true);
    }

    private static Sprite GetGeneratedRallyFlagSprite()
    {
        if (generatedRallyFlagSprite != null)
        {
            return generatedRallyFlagSprite;
        }

        Texture2D texture = new Texture2D(8, 8);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                bool pole = x == 1;
                bool flag = x >= 2 && y >= 4;
                texture.SetPixel(x, y, pole || flag ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        generatedRallyFlagSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.15f, 0f), 8f);
        return generatedRallyFlagSprite;
    }

    private void ApplyLevelStats(SoldierUnit soldier)
    {
        if (soldier == null)
        {
            return;
        }

        float multiplier = 1f + (level - 1) * 0.25f;
        soldier.maxHealth *= multiplier;
        soldier.currentHealth = soldier.maxHealth;
        soldier.damage *= multiplier;
        soldier.SetDamageMultiplier(GetSoldierDamageMultiplier());
    }

    private void BuffExistingSoldiers()
    {
        for (int i = 0; i < soldiers.Count; i++)
        {
            if (soldiers[i] == null || soldiers[i].isDead)
            {
                continue;
            }

            soldiers[i].maxHealth *= 1.25f;
            soldiers[i].currentHealth = soldiers[i].maxHealth;
            soldiers[i].damage *= 1.25f;
        }
    }

    private int GetLivingSoldierCount()
    {
        int count = 0;

        for (int i = 0; i < soldiers.Count; i++)
        {
            if (soldiers[i] != null && !soldiers[i].isDead)
            {
                count++;
            }
        }

        return count;
    }

    private void WarnMissingPrefabOnce()
    {
        if (missingPrefabWarned)
        {
            return;
        }

        missingPrefabWarned = true;
        Debug.LogWarning("BarracksTower needs a soldier prefab assigned.", this);
    }

    private float GetSoldierDamageMultiplier()
    {
        return UpgradeSaveManager.GetDamageMultiplier(UpgradeType.BarracksSoldierDamage)
            * LootBoxManager.GetActiveRarityDamageMultiplier(LootItemType.BarracksTower);
    }
}
