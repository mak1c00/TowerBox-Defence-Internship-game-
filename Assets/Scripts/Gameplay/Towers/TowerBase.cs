using UnityEngine;
using UnityEngine.EventSystems;

public class TowerBase : MonoBehaviour
{
    public string towerName = "Tower";
    [TextArea] public string towerDescription;
    public Sprite icon;
    public int level = 1;
    public int maxLevel = 3;
    public float range = 3f;
    public float damage = 5f;
    public float attackRate = 1f;
    public ResourceCost upgradeCost = new ResourceCost();
    public int sellGoldValue = 25;
    public LayerMask enemyLayer = ~0;
    public Transform firePoint;
    public GameObject projectilePrefab;
    public bool autoCreateClickCollider = true;
    public float clickColliderRadius = 0.45f;

    [HideInInspector] public TowerBuildSpot buildSpot;

    protected Enemy currentTarget;
    protected float attackCooldown;

    protected virtual void Awake()
    {
        EnsureClickCollider();
    }

    protected virtual void Reset()
    {
        towerName = "Tower";
        towerDescription = "Basic combat tower.";
        range = 3f;
        damage = 5f;
        attackRate = 1f;
        sellGoldValue = 25;

        if (upgradeCost == null)
        {
            upgradeCost = new ResourceCost();
        }

        upgradeCost.gold = 50;
    }

    protected virtual void OnValidate()
    {
        maxLevel = Mathf.Max(1, maxLevel);
        level = Mathf.Clamp(level, 1, maxLevel);
        range = Mathf.Max(0f, range);
        damage = Mathf.Max(0f, damage);
        attackRate = Mathf.Max(0f, attackRate);
        sellGoldValue = Mathf.Max(0, sellGoldValue);
        clickColliderRadius = Mathf.Max(0.05f, clickColliderRadius);

        if (upgradeCost == null)
        {
            upgradeCost = new ResourceCost();
        }
    }

    protected virtual void Update()
    {
        if (!CanAttack())
        {
            return;
        }

        attackCooldown -= Time.deltaTime;

        if (attackCooldown > 0f)
        {
            return;
        }

        currentTarget = FindTarget();

        if (currentTarget == null)
        {
            return;
        }

        Attack(currentTarget);
        attackCooldown = 1f / attackRate;
    }

    public virtual Enemy FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
        Enemy bestEnemy = null;
        int bestProgress = int.MinValue;
        float bestDistance = float.MaxValue;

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

            EnemyPathFollower follower = enemy.GetComponent<EnemyPathFollower>();
            int progress = follower != null ? follower.CurrentWaypointIndex : -1;
            float distance = (enemy.transform.position - transform.position).sqrMagnitude;

            if (progress > bestProgress || (progress == bestProgress && distance < bestDistance))
            {
                bestEnemy = enemy;
                bestProgress = progress;
                bestDistance = distance;
            }
        }

        return bestEnemy;
    }

    public virtual void Attack(Enemy target)
    {
        if (target == null || target.IsDead)
        {
            return;
        }

        PlayShootAnimation(target);
        SoundManager.Instance?.PlayTowerShoot();

        if (projectilePrefab == null)
        {
            target.TakeDamage(GetAttackDamage());
            return;
        }

        GameObject projectileObject = Instantiate(projectilePrefab, GetFirePosition(), Quaternion.identity);
        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile == null)
        {
            target.TakeDamage(GetAttackDamage());
            Destroy(projectileObject);
            return;
        }

        projectile.enemyLayer = enemyLayer;
        projectile.Initialize(target, GetAttackDamage());
    }

    public virtual bool CanUpgrade()
    {
        return level < maxLevel;
    }

    public virtual bool Upgrade()
    {
        if (!CanUpgrade())
        {
            return false;
        }

        level++;
        damage *= 1.25f;
        range += 0.25f;
        attackRate *= 1.1f;
        sellGoldValue = Mathf.RoundToInt(sellGoldValue * 1.25f);
        return true;
    }

    public virtual string GetStatsText()
    {
        string upgradeText = CanUpgrade() && upgradeCost != null ? upgradeCost.ToReadableString() : "Max";

        return "Level: " + level + "/" + maxLevel
            + "\nDamage: " + damage.ToString("0.##")
            + "\nFinal Damage: " + GetAttackDamage().ToString("0.##")
            + "\nRange: " + range.ToString("0.##")
            + "\nAttack Rate: " + attackRate.ToString("0.##") + "/s"
            + "\nUpgrade: " + upgradeText
            + "\nSell: " + sellGoldValue + " Gold";
    }

    public virtual void Sell()
    {
        if (buildSpot != null)
        {
            buildSpot.ClearSpot();
            buildSpot = null;
        }

        Destroy(gameObject);
    }

    public void SetBuildSpot(TowerBuildSpot spot)
    {
        buildSpot = spot;
    }

    protected virtual bool CanAttack()
    {
        return attackRate > 0f && range > 0f && damage > 0f;
    }

    protected virtual float GetAttackDamage()
    {
        return damage * GetDamageMultiplier();
    }

    protected virtual float GetDamageMultiplier()
    {
        return 1f;
    }

    protected void PlayShootAnimation(Enemy target)
    {
        if (target == null)
        {
            return;
        }

        TowerShootAnimator shootAnimator = GetComponent<TowerShootAnimator>();

        if (shootAnimator != null)
        {
            shootAnimator.PlayShootAnimation(target.transform.position);
        }
    }

    public void ShowRange()
    {
        TowerRangeVisualizer visualizer = GetComponent<TowerRangeVisualizer>();

        if (visualizer != null)
        {
            visualizer.ShowRange(range);
        }
    }

    public void HideRange()
    {
        TowerRangeVisualizer visualizer = GetComponent<TowerRangeVisualizer>();

        if (visualizer != null)
        {
            visualizer.Hide();
        }
    }

    protected Vector3 GetFirePosition()
    {
        return firePoint != null ? firePoint.position : transform.position;
    }

    protected virtual void OnMouseDown()
    {
        if (IsPointerOverUI())
        {
            return;
        }

        BuildManager manager = buildSpot != null ? buildSpot.buildManager : FindObjectOfType<BuildManager>();

        if (manager != null)
        {
            manager.OpenTowerMenu(this);
            EntityInfoProvider.ShowFor(gameObject);
            return;
        }

        if (EntityInfoProvider.ShowFor(gameObject))
        {
            return;
        }

        EntityInfoPanelUI panel = EntityInfoPanelUI.Instance;

        if (panel == null)
        {
            return;
        }

        panel.Show(towerName, towerDescription, GetStatsText(), icon);
    }

    private void EnsureClickCollider()
    {
        if (!autoCreateClickCollider || GetComponent<Collider2D>() != null)
        {
            return;
        }

        CircleCollider2D clickCollider = gameObject.AddComponent<CircleCollider2D>();
        clickCollider.radius = clickColliderRadius;
        clickCollider.isTrigger = true;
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
