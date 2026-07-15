using UnityEngine;

public class EntitySeparation : MonoBehaviour
{
    public float separationRadius = 0.45f;
    public float separationStrength = 2f;
    public LayerMask separationLayers = ~0;
    public bool ignoreDeadEntities = true;

    private Enemy enemy;
    private SoldierUnit soldier;
    private HeroUnit hero;
    private Rigidbody2D body;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        soldier = GetComponent<SoldierUnit>();
        hero = GetComponent<HeroUnit>();
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (separationRadius <= 0f || separationStrength <= 0f || IsThisEntityDead() || IsThisEntityInCombat())
        {
            return;
        }

        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, separationRadius, separationLayers);
        Vector2 push = Vector2.zero;

        for (int i = 0; i < nearbyColliders.Length; i++)
        {
            Collider2D otherCollider = nearbyColliders[i];

            if (otherCollider == null || otherCollider.transform == transform || otherCollider.transform.IsChildOf(transform))
            {
                continue;
            }

            Transform otherEntity = GetEntityRoot(otherCollider.transform);

            if (otherEntity == null || otherEntity == transform || otherEntity.IsChildOf(transform))
            {
                continue;
            }

            if (ignoreDeadEntities && IsEntityDead(otherEntity))
            {
                continue;
            }

            if (IsEntityInCombat(otherEntity))
            {
                continue;
            }

            Vector2 away = (Vector2)(transform.position - otherEntity.position);
            float distance = away.magnitude;

            if (distance <= 0.001f)
            {
                float angle = (GetInstanceID() % 360) * Mathf.Deg2Rad;
                away = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                distance = 0.001f;
            }

            float strength = 1f - Mathf.Clamp01(distance / separationRadius);
            push += away.normalized * strength;
        }

        if (push.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        Vector2 offset = push.normalized * separationStrength * Time.fixedDeltaTime;

        if (body != null && body.bodyType != RigidbodyType2D.Static)
        {
            body.MovePosition(body.position + offset);
        }
        else
        {
            transform.position += new Vector3(offset.x, offset.y, 0f);
        }
    }

    private bool IsThisEntityDead()
    {
        if (!ignoreDeadEntities)
        {
            return false;
        }

        if (enemy != null)
        {
            return enemy.IsDead;
        }

        if (soldier != null)
        {
            return soldier.isDead;
        }

        return hero != null && hero.isDead;
    }

    private bool IsThisEntityInCombat()
    {
        if (enemy != null)
        {
            return enemy.IsBlocked;
        }

        if (soldier != null)
        {
            return soldier.IsInCombat;
        }

        return hero != null && hero.IsInCombat;
    }

    private Transform GetEntityRoot(Transform candidate)
    {
        Enemy otherEnemy = candidate.GetComponentInParent<Enemy>();

        if (otherEnemy != null)
        {
            return otherEnemy.transform;
        }

        SoldierUnit otherSoldier = candidate.GetComponentInParent<SoldierUnit>();

        if (otherSoldier != null)
        {
            return otherSoldier.transform;
        }

        HeroUnit otherHero = candidate.GetComponentInParent<HeroUnit>();

        if (otherHero != null)
        {
            return otherHero.transform;
        }

        EntitySeparation otherSeparation = candidate.GetComponentInParent<EntitySeparation>();
        return otherSeparation != null ? otherSeparation.transform : null;
    }

    private bool IsEntityDead(Transform entityRoot)
    {
        Enemy otherEnemy = entityRoot.GetComponent<Enemy>();

        if (otherEnemy != null)
        {
            return otherEnemy.IsDead;
        }

        SoldierUnit otherSoldier = entityRoot.GetComponent<SoldierUnit>();

        if (otherSoldier != null)
        {
            return otherSoldier.isDead;
        }

        HeroUnit otherHero = entityRoot.GetComponent<HeroUnit>();
        return otherHero != null && otherHero.isDead;
    }

    private bool IsEntityInCombat(Transform entityRoot)
    {
        Enemy otherEnemy = entityRoot.GetComponent<Enemy>();

        if (otherEnemy != null)
        {
            return otherEnemy.IsBlocked;
        }

        SoldierUnit otherSoldier = entityRoot.GetComponent<SoldierUnit>();

        if (otherSoldier != null)
        {
            return otherSoldier.IsInCombat;
        }

        HeroUnit otherHero = entityRoot.GetComponent<HeroUnit>();
        return otherHero != null && otherHero.IsInCombat;
    }
}
