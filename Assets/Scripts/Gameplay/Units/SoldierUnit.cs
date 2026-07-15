using UnityEngine;

public class SoldierUnit : MonoBehaviour
{
    public string unitName = "Soldier";
    public float maxHealth = 20f;
    public float currentHealth;
    public float damage = 3f;
    public float attackRate = 1f;
    public float detectionRange = 2f;
    public float attackRange = 0.35f;
    public float guardRadius = 1.2f;
    public bool returnToGuardPoint = true;
    public float moveSpeed = 1.5f;
    public LayerMask enemyLayer = ~0;
    public bool isDead;

    private Vector3 homePosition;
    private Enemy currentTarget;
    private float attackCooldown;
    private UnitVisualFeedback visualFeedback;
    private float damageMultiplier = 1f;

    public bool IsInCombat
    {
        get { return currentTarget != null; }
    }

    private void Awake()
    {
        currentHealth = Mathf.Max(1f, maxHealth);
        homePosition = transform.position;
        isDead = false;
        visualFeedback = GetComponent<UnitVisualFeedback>();
        SetCollidersEnabled(true);
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Application.isPlaying ? Mathf.Clamp(currentHealth, 0f, maxHealth) : maxHealth;
        damage = Mathf.Max(0f, damage);
        attackRate = Mathf.Max(0f, attackRate);
        detectionRange = Mathf.Max(0f, detectionRange);
        attackRange = Mathf.Max(0f, attackRange);
        guardRadius = Mathf.Max(0f, guardRadius);
        moveSpeed = Mathf.Max(0f, moveSpeed);
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        attackCooldown -= Time.deltaTime;

        if (!IsValidTarget(currentTarget))
        {
            currentTarget = null;
            TryAssignTarget(FindEnemy());
        }

        if (currentTarget != null)
        {
            HandleTarget();
            return;
        }

        ReturnHome();
    }

    public void SetHomePosition(Vector3 position)
    {
        homePosition = position;
    }

    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0f, multiplier);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - amount);

        if (currentHealth > 0f)
        {
            UnitVisualFeedback feedback = GetVisualFeedback();

            if (feedback != null)
            {
                feedback.PlayHitFlash();
            }
        }
        else
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        currentHealth = 0f;
        ReleaseCurrentTarget();
        SetCollidersEnabled(false);

        UnitVisualFeedback feedback = GetVisualFeedback();
        float destroyDelay = 0f;

        if (feedback != null)
        {
            feedback.PlayDeathAnimation();
            destroyDelay = feedback.DeathDuration;
        }

        Destroy(gameObject, destroyDelay);
    }

    public Enemy FindEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(homePosition, detectionRange, enemyLayer);
        Enemy nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            Enemy enemy = hits[i].GetComponentInParent<Enemy>();

            if (!IsValidTarget(enemy) || enemy.IsBlocked)
            {
                continue;
            }

            float distanceFromGuard = Vector3.Distance(homePosition, enemy.transform.position);

            if (distanceFromGuard > guardRadius)
            {
                continue;
            }

            float distance = (enemy.transform.position - transform.position).sqrMagnitude;

            if (distance < nearestDistance)
            {
                nearestEnemy = enemy;
                nearestDistance = distance;
            }
        }

        return nearestEnemy;
    }

    public string GetStatsText()
    {
        return "HP: " + currentHealth.ToString("0") + "/" + maxHealth.ToString("0")
            + "\nDamage: " + damage.ToString("0.##")
            + "\nAttack Rate: " + attackRate.ToString("0.##") + "/s"
            + "\nDetection: " + detectionRange.ToString("0.##");
    }

    private void HandleTarget()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (!IsValidTarget(currentTarget) || Vector3.Distance(homePosition, currentTarget.transform.position) > guardRadius * 1.2f)
        {
            ReleaseCurrentTarget();
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (distance > attackRange)
        {
            MoveTowards(GetClampedGuardPosition(currentTarget.transform.position));
            return;
        }

        Attack(currentTarget);
    }

    private Vector3 GetClampedGuardPosition(Vector3 targetPosition)
    {
        Vector3 offset = targetPosition - homePosition;
        offset.z = 0f;

        if (offset.magnitude > guardRadius)
        {
            targetPosition = homePosition + offset.normalized * guardRadius;
        }

        targetPosition.z = transform.position.z;
        return targetPosition;
    }

    private void Attack(Enemy enemy)
    {
        if (enemy == null || enemy.IsDead || attackRate <= 0f)
        {
            return;
        }

        if (attackCooldown > 0f)
        {
            return;
        }

        enemy.TakeDamage(GetAttackDamage());
        SoundManager.Instance?.PlayHeroHit();
        attackCooldown = 1f / attackRate;
    }

    private void ReturnHome()
    {
        if (!returnToGuardPoint)
        {
            return;
        }

        if (Vector3.Distance(transform.position, homePosition) <= 0.02f)
        {
            return;
        }

        MoveTowards(homePosition);
    }

    private void MoveTowards(Vector3 position)
    {
        float step = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, position, step);
    }

    private bool IsValidTarget(Enemy enemy)
    {
        return enemy != null && !enemy.IsDead;
    }

    private void TryAssignTarget(Enemy enemy)
    {
        if (enemy != null && enemy.TryAssignBlocker(this))
        {
            currentTarget = enemy;
        }
    }

    public void ClearAssignedEnemy(Enemy enemy)
    {
        if (currentTarget == enemy)
        {
            currentTarget = null;
        }
    }

    private void ReleaseCurrentTarget()
    {
        Enemy enemy = currentTarget;
        currentTarget = null;

        if (enemy != null)
        {
            enemy.ClearBlocker(this);
        }
    }

    private float GetAttackDamage()
    {
        return damage * damageMultiplier;
    }

    private UnitVisualFeedback GetVisualFeedback()
    {
        if (visualFeedback == null)
        {
            visualFeedback = GetComponent<UnitVisualFeedback>();
        }

        return visualFeedback;
    }

    private void SetCollidersEnabled(bool enabled)
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = enabled;
        }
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
            panel.Show(unitName, "Allied melee unit.", GetStatsText());
        }
    }
}
