using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum EnemyMoveType
{
    Ground,
    Flying
}

public class Enemy : MonoBehaviour
{
    public string enemyName = "Enemy";
    public EnemyMoveType moveType = EnemyMoveType.Ground;
    public float maxHealth = 10f;
    [SerializeField] private float currentHealth;
    public float moveSpeed = 2f;
    public int goldReward = 5;
    public int woodReward;
    public int stoneReward;
    public int damageToBase = 1;
    public bool canBeBlocked = true;
    public float meleeDamage = 2f;
    public float attackRate = 1f;
    public float attackRange = 0.55f;
    [SerializeField] private bool isDead;

    public Transform healthBarRoot;
    public Image healthFillImage;

    private LevelManager levelManager;
    private ResourceManager resourceManager;
    private EnemyPathFollower pathFollower;
    private EnemyVisualFeedback visualFeedback;
    private Coroutine speedRoutine;
    private float moveSpeedMultiplier = 1f;
    private SoldierUnit soldierBlocker;
    private HeroUnit heroBlocker;
    private float attackCooldown;

    public bool IsBlocked
    {
        get { return soldierBlocker != null || heroBlocker != null; }
    }

    public float CurrentHealth
    {
        get { return currentHealth; }
    }

    public bool IsDead
    {
        get { return isDead; }
    }

    public float CurrentMoveSpeed
    {
        get { return Mathf.Max(0f, moveSpeed * moveSpeedMultiplier); }
    }

    private void Reset()
    {
        ApplyMoveTypeDefaults();
    }

    private void Awake()
    {
        currentHealth = Mathf.Max(1f, maxHealth);
        isDead = false;
        moveSpeedMultiplier = 1f;
        visualFeedback = GetComponent<EnemyVisualFeedback>();
        SetCollidersEnabled(true);
        ApplyMoveTypeDefaults();
        UpdateHealthBar();
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        moveSpeed = Mathf.Max(0f, moveSpeed);
        goldReward = Mathf.Max(0, goldReward);
        woodReward = Mathf.Max(0, woodReward);
        stoneReward = Mathf.Max(0, stoneReward);
        damageToBase = Mathf.Max(0, damageToBase);
        meleeDamage = Mathf.Max(0f, meleeDamage);
        attackRate = Mathf.Max(0f, attackRate);
        attackRange = Mathf.Max(0f, attackRange);
        currentHealth = Application.isPlaying ? Mathf.Clamp(currentHealth, 0f, maxHealth) : maxHealth;
        ApplyMoveTypeDefaults();
        UpdateHealthBar();
    }

    private void Update()
    {
        HandleBlockedCombat();
    }

    public void Initialize(PathRoute route, LevelManager levelManager, ResourceManager resourceManager)
    {
        this.levelManager = levelManager;
        this.resourceManager = resourceManager;
        currentHealth = Mathf.Max(1f, maxHealth);
        isDead = false;
        moveSpeedMultiplier = 1f;
        SetCollidersEnabled(true);
        GetVisualFeedback();

        if (visualFeedback != null)
        {
            visualFeedback.ResetVisualState();
        }

        ApplyMoveTypeDefaults();
        UpdateHealthBar();

        pathFollower = GetComponent<EnemyPathFollower>();

        if (pathFollower != null)
        {
            pathFollower.Initialize(route, this);
        }
        else
        {
            Debug.LogWarning("EnemyPathFollower is missing on " + name + ".", this);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateHealthBar();

        if (currentHealth > 0f)
        {
            EnemyVisualFeedback feedback = GetVisualFeedback();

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
        UpdateHealthBar();

        if (speedRoutine != null)
        {
            StopCoroutine(speedRoutine);
            speedRoutine = null;
        }

        ReleaseBlocker();

        if (resourceManager != null && goldReward > 0)
        {
            resourceManager.AddGold(goldReward);
        }

        if (resourceManager != null && woodReward > 0)
        {
            resourceManager.AddWood(woodReward);
        }

        if (resourceManager != null && stoneReward > 0)
        {
            resourceManager.AddStone(stoneReward);
        }

        SetCollidersEnabled(false);

        EnemyVisualFeedback feedback = GetVisualFeedback();
        float destroyDelay = 0f;

        if (feedback != null)
        {
            feedback.PlayDeathAnimation();
            destroyDelay = feedback.DeathDuration;
        }

        Destroy(gameObject, destroyDelay);
    }

    public void ReachBase()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        ReleaseBlocker();
        SetCollidersEnabled(false);

        if (levelManager != null && damageToBase > 0)
        {
            levelManager.LoseLife(damageToBase);
        }

        Destroy(gameObject);
    }

    public void SetMoveSpeedMultiplier(float multiplier, float duration)
    {
        if (speedRoutine != null)
        {
            StopCoroutine(speedRoutine);
            speedRoutine = null;
        }

        moveSpeedMultiplier = Mathf.Max(0f, multiplier);

        if (duration > 0f)
        {
            speedRoutine = StartCoroutine(RestoreMoveSpeedAfterDelay(duration));
        }
    }

    public bool TryAssignBlocker(SoldierUnit soldier)
    {
        if (!CanAcceptBlocker() || soldier == null || soldier.isDead)
        {
            return false;
        }

        if (heroBlocker != null || (soldierBlocker != null && soldierBlocker != soldier))
        {
            return false;
        }

        soldierBlocker = soldier;
        SetPathPaused(true);
        return true;
    }

    public bool TryAssignBlocker(HeroUnit hero)
    {
        if (!CanAcceptBlocker() || hero == null || hero.isDead)
        {
            return false;
        }

        if (soldierBlocker != null || (heroBlocker != null && heroBlocker != hero))
        {
            return false;
        }

        heroBlocker = hero;
        SetPathPaused(true);
        return true;
    }

    public void ClearBlocker(SoldierUnit soldier)
    {
        if (soldierBlocker == soldier)
        {
            soldierBlocker = null;
            SetPathPaused(false);
        }
    }

    public void ClearBlocker(HeroUnit hero)
    {
        if (heroBlocker == hero)
        {
            heroBlocker = null;
            SetPathPaused(false);
        }
    }

    private bool CanAcceptBlocker()
    {
        return !isDead && canBeBlocked && !IsBlocked;
    }

    private void HandleBlockedCombat()
    {
        if (!IsBlocked || isDead)
        {
            return;
        }

        attackCooldown -= Time.deltaTime;
        Transform blockerTransform = GetBlockerTransform();

        if (blockerTransform == null || IsBlockerDead())
        {
            ReleaseBlocker();
            return;
        }

        float distance = Vector3.Distance(transform.position, blockerTransform.position);

        if (distance > attackRange * 2.5f)
        {
            ReleaseBlocker();
            return;
        }

        if (distance <= attackRange && attackRate > 0f && attackCooldown <= 0f)
        {
            if (soldierBlocker != null)
            {
                soldierBlocker.TakeDamage(meleeDamage);
            }
            else if (heroBlocker != null)
            {
                heroBlocker.TakeDamage(meleeDamage);
            }

            SoundManager.Instance?.PlayEnemyHit();
            attackCooldown = 1f / attackRate;
        }
    }

    private Transform GetBlockerTransform()
    {
        if (soldierBlocker != null)
        {
            return soldierBlocker.transform;
        }

        return heroBlocker != null ? heroBlocker.transform : null;
    }

    private bool IsBlockerDead()
    {
        if (soldierBlocker != null)
        {
            return soldierBlocker.isDead;
        }

        return heroBlocker == null || heroBlocker.isDead;
    }

    private void ReleaseBlocker()
    {
        SoldierUnit soldier = soldierBlocker;
        HeroUnit hero = heroBlocker;
        soldierBlocker = null;
        heroBlocker = null;
        SetPathPaused(false);

        if (soldier != null)
        {
            soldier.ClearAssignedEnemy(this);
        }

        if (hero != null)
        {
            hero.ClearAssignedEnemy(this);
        }
    }

    private void SetPathPaused(bool paused)
    {
        if (pathFollower == null)
        {
            pathFollower = GetComponent<EnemyPathFollower>();
        }

        if (pathFollower != null)
        {
            pathFollower.SetPaused(paused);
        }
    }

    private IEnumerator RestoreMoveSpeedAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        moveSpeedMultiplier = 1f;
        speedRoutine = null;
    }

    private void UpdateHealthBar()
    {
        float fillAmount = maxHealth <= 0f ? 0f : Mathf.Clamp01(currentHealth / maxHealth);

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = fillAmount;
        }

        if (healthBarRoot != null)
        {
            healthBarRoot.gameObject.SetActive(!isDead && currentHealth > 0f && currentHealth < maxHealth);
        }
    }

    private void ApplyMoveTypeDefaults()
    {
        if (moveType == EnemyMoveType.Ground)
        {
            canBeBlocked = true;
        }
    }

    private EnemyVisualFeedback GetVisualFeedback()
    {
        if (visualFeedback == null)
        {
            visualFeedback = GetComponent<EnemyVisualFeedback>();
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

        if (panel == null)
        {
            return;
        }

        string title = string.IsNullOrEmpty(enemyName) ? gameObject.name : enemyName;
        string description = moveType == EnemyMoveType.Flying ? "Flying enemy" : "Ground enemy";
        string stats = "HP: " + currentHealth.ToString("0") + "/" + maxHealth.ToString("0")
            + "\nSpeed: " + moveSpeed.ToString("0.##")
            + "\nReward: " + GetRewardText()
            + "\nDamage: " + damageToBase
            + "\nType: " + moveType;

        panel.Show(title, description, stats);
    }

    private string GetRewardText()
    {
        string rewardText = goldReward + " Gold";

        if (woodReward > 0)
        {
            rewardText += ", " + woodReward + " Wood";
        }

        if (stoneReward > 0)
        {
            rewardText += ", " + stoneReward + " Stone";
        }

        return rewardText;
    }
}
