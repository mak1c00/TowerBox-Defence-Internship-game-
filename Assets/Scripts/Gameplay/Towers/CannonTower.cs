using UnityEngine;

public class CannonTower : TowerBase
{
    public float explosionRadius = 1.2f;

    protected override void Reset()
    {
        base.Reset();
        towerName = "Cannon Tower";
        towerDescription = "Slow tower that deals area damage.";
        range = 3.25f;
        damage = 18f;
        attackRate = 0.45f;
        sellGoldValue = 70;
        upgradeCost.gold = 110;
        upgradeCost.stone = 25;
    }

    protected override void OnValidate()
    {
        base.OnValidate();
        explosionRadius = Mathf.Max(0f, explosionRadius);
    }

    public override void Attack(Enemy target)
    {
        if (target == null || target.IsDead)
        {
            return;
        }

        PlayShootAnimation(target);
        SoundManager.Instance?.PlayTowerShoot();

        if (projectilePrefab == null)
        {
            DamageArea(target.transform.position, GetAttackDamage());
            return;
        }

        GameObject projectileObject = Instantiate(projectilePrefab, GetFirePosition(), Quaternion.identity);
        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile == null)
        {
            DamageArea(target.transform.position, GetAttackDamage());
            Destroy(projectileObject);
            return;
        }

        projectile.enemyLayer = enemyLayer;
        projectile.Initialize(target, GetAttackDamage(), true, explosionRadius);
    }

    public override string GetStatsText()
    {
        return base.GetStatsText()
            + "\nExplosion Radius: " + explosionRadius.ToString("0.##");
    }

    protected override float GetDamageMultiplier()
    {
        return UpgradeSaveManager.GetDamageMultiplier(UpgradeType.CannonDamage)
            * LootBoxManager.GetActiveRarityDamageMultiplier(LootItemType.CannonTower);
    }

    private void DamageArea(Vector3 center, float damageAmount)
    {
        if (explosionRadius <= 0f)
        {
            if (currentTarget != null)
            {
                currentTarget.TakeDamage(damageAmount);
            }

            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, explosionRadius, enemyLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            Enemy enemy = hits[i].GetComponentInParent<Enemy>();

            if (enemy != null && !enemy.IsDead)
            {
                enemy.TakeDamage(damageAmount);
            }
        }
    }
}
