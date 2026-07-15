using UnityEngine;

public class MeteorPowerUp : MonoBehaviour
{
    public string powerUpName = "Meteor";
    public float cooldown = 20f;
    public float damage = 40f;
    public float radius = 1.75f;
    public LayerMask enemyLayer = ~0;
    public GameObject effectPrefab;
    public GameObject targetMarkerPrefab;
    public GameObject simpleEffectPrefab;
    public Color targetMarkerColor = new Color(1f, 0.45f, 0.1f, 0.55f);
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
        damage = Mathf.Max(0f, damage);
        radius = Mathf.Max(0f, radius);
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

        SpawnTargetMarker(worldPosition);
        SoundManager.Instance?.PlayMeteor();
        DamageEnemies(worldPosition);
        SpawnEffect(worldPosition);
        StartCooldown();
        return true;
    }

    private void DamageEnemies(Vector3 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, radius, enemyLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            Enemy enemy = hits[i].GetComponentInParent<Enemy>();

            if (enemy != null && !enemy.IsDead)
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    private void SpawnEffect(Vector3 worldPosition)
    {
        if (effectPrefab == null)
        {
            if (spawnSimpleEffect)
            {
                SpawnSimpleEffect(worldPosition);
            }

            return;
        }

        GameObject effect = Instantiate(effectPrefab, worldPosition, Quaternion.identity);
        Destroy(effect, 5f);

        if (spawnSimpleEffect)
        {
            SpawnSimpleEffect(worldPosition);
        }
    }

    private void SpawnTargetMarker(Vector3 worldPosition)
    {
        PowerUpTargetMarker.Spawn(worldPosition, targetMarkerPrefab, targetMarkerColor);
    }

    private void SpawnSimpleEffect(Vector3 worldPosition)
    {
        GameObject effectObject;

        if (simpleEffectPrefab != null)
        {
            effectObject = Instantiate(simpleEffectPrefab, worldPosition, Quaternion.identity);
        }
        else
        {
            effectObject = new GameObject("MeteorSimpleEffect");
            effectObject.transform.position = worldPosition;
        }

        if (effectObject.GetComponent<MeteorSimpleEffect>() == null)
        {
            MeteorSimpleEffect effect = effectObject.AddComponent<MeteorSimpleEffect>();
            effect.impactRadius = Mathf.Max(0.1f, radius);
        }
    }

    private void StartCooldown()
    {
        remainingCooldown = Mathf.Max(0f, cooldown);
        IsReady = remainingCooldown <= 0f;
    }
}
