using UnityEngine;

public class SummonHelpersPowerUp : MonoBehaviour
{
    public string powerUpName = "Summon Helpers";
    public float cooldown = 30f;
    public GameObject helperTypeA_Prefab;
    public GameObject helperTypeB_Prefab;
    public int helperTypeA_Count = 1;
    public int helperTypeB_Count = 1;
    public float helperLifetime = 15f;
    public float spawnRadius = 1.5f;
    public GameObject targetMarkerPrefab;
    public GameObject summonEffectPrefab;
    public Color targetMarkerColor = new Color(0.35f, 0.85f, 1f, 0.55f);
    public bool spawnSimpleEffect = true;
    public bool IsReady = true;

    private float remainingCooldown;

    public float RemainingCooldown
    {
        get { return remainingCooldown; }
    }

    public float CooldownProgress
    {
        get
        {
            if (cooldown <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(remainingCooldown / cooldown);
        }
    }

    private void OnValidate()
    {
        cooldown = Mathf.Max(0f, cooldown);
        helperTypeA_Count = Mathf.Max(0, helperTypeA_Count);
        helperTypeB_Count = Mathf.Max(0, helperTypeB_Count);
        helperLifetime = Mathf.Max(0.1f, helperLifetime);
        spawnRadius = Mathf.Max(0f, spawnRadius);
    }

    private void Update()
    {
        if (remainingCooldown <= 0f)
        {
            IsReady = true;
            return;
        }

        remainingCooldown = Mathf.Max(0f, remainingCooldown - Time.deltaTime);
        IsReady = remainingCooldown <= 0f;
    }

    public bool TryCast(Vector3 worldPosition)
    {
        if (!IsReady)
        {
            return false;
        }

        int spawnedCount = 0;
        spawnedCount += SpawnHelpers(helperTypeA_Prefab, helperTypeA_Count, worldPosition);
        spawnedCount += SpawnHelpers(helperTypeB_Prefab, helperTypeB_Count, worldPosition);

        if (spawnedCount <= 0)
        {
            Debug.LogWarning("SummonHelpersPowerUp has no helper prefabs or counts to spawn.", this);
            return false;
        }

        SpawnTargetMarker(worldPosition);
        SoundManager.Instance?.PlaySummonHelpers();
        SpawnSummonEffect(worldPosition);
        StartCooldown();
        return true;
    }

    private int SpawnHelpers(GameObject prefab, int count, Vector3 center)
    {
        if (prefab == null || count <= 0)
        {
            return 0;
        }

        int spawnedCount = 0;

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPosition = center + new Vector3(offset.x, offset.y, 0f);
            GameObject helper = Instantiate(prefab, spawnPosition, Quaternion.identity);
            SoldierUnit soldier = helper.GetComponent<SoldierUnit>();

            if (soldier != null)
            {
                soldier.SetHomePosition(spawnPosition);
            }

            TemporaryHelperLifetime lifetime = helper.GetComponent<TemporaryHelperLifetime>();

            if (lifetime == null)
            {
                lifetime = helper.AddComponent<TemporaryHelperLifetime>();
            }

            lifetime.lifetime = helperLifetime;
            spawnedCount++;
        }

        return spawnedCount;
    }

    private void SpawnTargetMarker(Vector3 worldPosition)
    {
        PowerUpTargetMarker.Spawn(worldPosition, targetMarkerPrefab, targetMarkerColor);
    }

    private void SpawnSummonEffect(Vector3 worldPosition)
    {
        if (!spawnSimpleEffect)
        {
            return;
        }

        GameObject effectObject;

        if (summonEffectPrefab != null)
        {
            effectObject = Instantiate(summonEffectPrefab, worldPosition, Quaternion.identity);
        }
        else
        {
            effectObject = new GameObject("SummonSimpleEffect");
            effectObject.transform.position = worldPosition;
        }

        if (effectObject.GetComponent<SummonSimpleEffect>() == null)
        {
            effectObject.AddComponent<SummonSimpleEffect>();
        }
    }

    private void StartCooldown()
    {
        remainingCooldown = Mathf.Max(0f, cooldown);
        IsReady = remainingCooldown <= 0f;
    }
}
