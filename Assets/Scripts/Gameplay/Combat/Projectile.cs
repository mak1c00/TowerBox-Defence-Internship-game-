using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 8f;
    public float damage = 1f;
    public bool areaDamage;
    public float areaRadius;
    public LayerMask enemyLayer = ~0;
    public Enemy target;
    public bool rotateToTarget = true;
    public float rotationOffset = 0f;
    public TrailRenderer trailRenderer;
    public GameObject hitEffectPrefab;

    private const float HitDistance = 0.08f;

    private void Awake()
    {
        if (trailRenderer == null)
        {
            trailRenderer = GetComponent<TrailRenderer>();
        }
    }

    public void Initialize(Enemy target, float damage, bool areaDamage = false, float areaRadius = 0f)
    {
        this.target = target;
        this.damage = Mathf.Max(0f, damage);
        this.areaDamage = areaDamage;
        this.areaRadius = Mathf.Max(0f, areaRadius);

        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.enabled = true;
        }
    }

    private void Update()
    {
        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPosition = target.transform.position;
        float step = Mathf.Max(0f, speed) * Time.deltaTime;
        Vector3 nextPosition = Vector3.MoveTowards(transform.position, targetPosition, step);
        Vector3 direction = nextPosition - transform.position;

        if (rotateToTarget && direction.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + rotationOffset;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        transform.position = nextPosition;

        if (Vector3.Distance(transform.position, targetPosition) <= HitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 hitPosition = target.transform.position;

        if (areaDamage && areaRadius > 0f)
        {
            DamageArea(hitPosition);
        }
        else
        {
            target.TakeDamage(damage);
        }

        SpawnHitEffect(hitPosition);
        Destroy(gameObject);
    }

    private void DamageArea(Vector3 center)
    {
        bool damagedTarget = false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, areaRadius, enemyLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            Enemy enemy = hits[i].GetComponentInParent<Enemy>();

            if (enemy == null || enemy.IsDead)
            {
                continue;
            }

            if (enemy == target)
            {
                damagedTarget = true;
            }

            enemy.TakeDamage(damage);
        }

        if (!damagedTarget && target != null && !target.IsDead)
        {
            target.TakeDamage(damage);
        }
    }

    private void SpawnHitEffect(Vector3 position)
    {
        if (hitEffectPrefab == null)
        {
            return;
        }

        GameObject hitEffect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
        Destroy(hitEffect, 2f);
    }
}
