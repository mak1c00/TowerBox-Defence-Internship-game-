using System.Collections;
using UnityEngine;

public enum HeroState
{
    Idle,
    Moving,
    Attacking,
    Dead
}

public class HeroUnit : MonoBehaviour
{
    public string heroName = "Hero";

    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isDead;
    public float respawnDelay = 8f;
    public Transform homePoint;

    [Header("Combat")]
    public float damage = 8f;
    public float attackRate = 1f;

    [Tooltip("Hero attacks only enemies inside this range. He does NOT chase enemies.")]
    public float attackRange = 0.7f;

    public LayerMask enemyLayer = ~0;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float stopDistance = 0.06f;

    [Header("State")]
    public HeroState currentState = HeroState.Idle;

    private Vector3 moveDestination;
    private bool hasMoveDestination;

    private Enemy currentTarget;
    private float attackCooldown;
    private Coroutine respawnRoutine;
    private UnitVisualFeedback visualFeedback;

    public bool IsInCombat
    {
        get { return currentTarget != null; }
    }

    private void Awake()
    {
        currentHealth = Mathf.Max(1f, maxHealth);

        moveDestination = transform.position;
        isDead = false;

        visualFeedback = GetComponent<UnitVisualFeedback>();

        SetCollidersEnabled(true);
        SetState(HeroState.Idle);
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Application.isPlaying ? Mathf.Clamp(currentHealth, 0f, maxHealth) : maxHealth;

        damage = Mathf.Max(0f, damage);
        attackRate = Mathf.Max(0f, attackRate);
        attackRange = Mathf.Max(0f, attackRange);

        moveSpeed = Mathf.Max(0f, moveSpeed);
        stopDistance = Mathf.Max(0.01f, stopDistance);
        respawnDelay = Mathf.Max(0f, respawnDelay);
    }

    private void Update()
    {
        if (isDead)
        {
            SetState(HeroState.Dead);
            return;
        }

        attackCooldown -= Time.deltaTime;

        if (hasMoveDestination)
        {
            if (currentTarget != null)
            {
                ReleaseCurrentTarget();
            }

            MoveToDestination();
            return;
        }

        if (currentTarget != null)
        {
            HandleCurrentTarget();
            return;
        }

        TryAssignTarget(FindEnemyInAttackRange());

        if (currentTarget != null)
        {
            HandleCurrentTarget();
            return;
        }

        SetState(HeroState.Idle);
    }

    public void MoveTo(Vector3 position)
    {
        if (isDead)
        {
            return;
        }

        position.z = transform.position.z;

        moveDestination = position;
        hasMoveDestination = true;
        ReleaseCurrentTarget();

        SetState(HeroState.Moving);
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
        hasMoveDestination = false;

        SetState(HeroState.Dead);
        SetCollidersEnabled(false);

        UnitVisualFeedback feedback = GetVisualFeedback();

        if (feedback != null)
        {
            feedback.PlayDeathAnimation();
        }

        if (respawnDelay > 0f && respawnRoutine == null)
        {
            respawnRoutine = StartCoroutine(RespawnAfterDelay());
        }
    }

    public void Respawn()
    {
        isDead = false;
        currentHealth = Mathf.Max(1f, maxHealth);
        ReleaseCurrentTarget();
        hasMoveDestination = false;

        if (homePoint != null)
        {
            Vector3 homePosition = homePoint.position;
            homePosition.z = transform.position.z;
            transform.position = homePosition;
        }

        UnitVisualFeedback feedback = GetVisualFeedback();

        if (feedback != null)
        {
            feedback.ResetVisualState();
        }

        moveDestination = transform.position;
        respawnRoutine = null;

        SetCollidersEnabled(true);
        SetState(HeroState.Idle);
    }

    public Enemy FindEnemy()
    {
        return FindEnemyInAttackRange();
    }

    private Enemy FindEnemyInAttackRange()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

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

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    public void Attack(Enemy enemy)
    {
        if (!IsValidTarget(enemy) || attackRate <= 0f || attackCooldown > 0f)
        {
            return;
        }

        enemy.TakeDamage(GetAttackDamage());
        SoundManager.Instance?.PlayHeroHit();
        attackCooldown = 1f / attackRate;
    }

    private void HandleCurrentTarget()
    {
        if (!IsValidTarget(currentTarget))
        {
            ReleaseCurrentTarget();
            SetState(HeroState.Idle);
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (distance > attackRange * 1.25f)
        {
            ReleaseCurrentTarget();
            SetState(HeroState.Idle);
            return;
        }

        StopMoving();
        SetState(HeroState.Attacking);
        Attack(currentTarget);
    }

    private void MoveToDestination()
    {
        if (Vector3.Distance(transform.position, moveDestination) <= stopDistance)
        {
            StopMoving();
            SetState(HeroState.Idle);
            return;
        }

        SetState(HeroState.Moving);
        MoveTowards(moveDestination);
    }

    private void MoveTowards(Vector3 position)
    {
        position.z = transform.position.z;

        float step = moveSpeed * Time.deltaTime;
        Vector3 oldPosition = transform.position;

        transform.position = Vector3.MoveTowards(transform.position, position, step);

        bool moved = (transform.position - oldPosition).sqrMagnitude > 0.000001f;
        SetMovingVisual(moved);
    }

    private void StopMoving()
    {
        hasMoveDestination = false;
        moveDestination = transform.position;
        SetMovingVisual(false);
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
        return damage
            * UpgradeSaveManager.GetDamageMultiplier(UpgradeType.HeroDamage)
            * LootBoxManager.GetActiveRarityDamageMultiplier(LootItemType.Hero);
    }

    public string GetStatsText()
    {
        return "State: " + currentState
            + "\nHP: " + currentHealth.ToString("0") + "/" + maxHealth.ToString("0")
            + "\nDamage: " + GetAttackDamage().ToString("0.##")
            + "\nAttack Rate: " + attackRate.ToString("0.##") + "/s"
            + "\nAttack Range: " + attackRange.ToString("0.##")
            + "\nRespawn: " + respawnDelay.ToString("0.##") + "s";
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        Respawn();
    }

    private UnitVisualFeedback GetVisualFeedback()
    {
        if (visualFeedback == null)
        {
            visualFeedback = GetComponent<UnitVisualFeedback>();
        }

        return visualFeedback;
    }

    private void SetState(HeroState newState)
    {
        currentState = newState;

        if (currentState == HeroState.Moving)
        {
            SetMovingVisual(true);
        }
        else
        {
            SetMovingVisual(false);
        }
    }

    private void SetMovingVisual(bool moving)
    {
        UnitVisualFeedback feedback = GetVisualFeedback();

        if (feedback != null)
        {
            feedback.SetMoving(moving);
        }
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
            panel.Show(heroName, "Hero melee fighter.", GetStatsText());
        }
    }
}
