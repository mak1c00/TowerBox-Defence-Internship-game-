using UnityEngine;

public class WorldHealthBar : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 0.55f, 0f);
    public Vector2 size = new Vector2(0.5f, 0.06f);
    public Color backgroundColor = new Color(0.1f, 0f, 0f, 0.85f);
    public Color fillColor = new Color(1f, 0.05f, 0.05f, 0.95f);
    public bool hideWhenDead = true;

    private Enemy enemy;
    private SoldierUnit soldier;
    private HeroUnit hero;
    private Transform barRoot;
    private Transform fillRoot;
    private SpriteRenderer backgroundRenderer;
    private SpriteRenderer fillRenderer;
    private static Sprite squareSprite;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        soldier = GetComponent<SoldierUnit>();
        hero = GetComponent<HeroUnit>();
        EnsureBar();
    }

    private void LateUpdate()
    {
        EnsureBar();
        UpdateBar();
    }

    private void EnsureBar()
    {
        if (barRoot != null)
        {
            return;
        }

        GameObject rootObject = new GameObject("WorldHealthBar");
        rootObject.transform.SetParent(transform, false);
        rootObject.transform.localPosition = offset;
        barRoot = rootObject.transform;

        GameObject backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(barRoot, false);
        backgroundObject.transform.localScale = new Vector3(size.x, size.y, 1f);
        backgroundRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        backgroundRenderer.sprite = GetSquareSprite();
        backgroundRenderer.color = backgroundColor;
        backgroundRenderer.sortingOrder = 60;

        GameObject fillObject = new GameObject("Fill");
        fillObject.transform.SetParent(barRoot, false);
        fillObject.transform.localPosition = new Vector3(-size.x * 0.5f, 0f, -0.01f);
        fillObject.transform.localScale = new Vector3(size.x, size.y, 1f);
        fillRoot = fillObject.transform;
        fillRenderer = fillObject.AddComponent<SpriteRenderer>();
        fillRenderer.sprite = GetSquareSprite();
        fillRenderer.color = fillColor;
        fillRenderer.sortingOrder = 61;
    }

    private void UpdateBar()
    {
        float maxHealth;
        float currentHealth;
        bool dead;

        if (!TryGetHealth(out currentHealth, out maxHealth, out dead))
        {
            barRoot.gameObject.SetActive(false);
            return;
        }

        if (hideWhenDead && dead)
        {
            barRoot.gameObject.SetActive(false);
            return;
        }

        barRoot.gameObject.SetActive(true);
        barRoot.localPosition = offset;
        barRoot.rotation = Quaternion.identity;

        float percent = maxHealth <= 0f ? 0f : Mathf.Clamp01(currentHealth / maxHealth);
        fillRoot.localScale = new Vector3(size.x * percent, size.y, 1f);
        fillRoot.localPosition = new Vector3(-size.x * 0.5f + size.x * percent * 0.5f, 0f, -0.01f);
    }

    private bool TryGetHealth(out float currentHealth, out float maxHealth, out bool dead)
    {
        if (enemy != null)
        {
            currentHealth = enemy.CurrentHealth;
            maxHealth = enemy.maxHealth;
            dead = enemy.IsDead;
            return true;
        }

        if (soldier != null)
        {
            currentHealth = soldier.currentHealth;
            maxHealth = soldier.maxHealth;
            dead = soldier.isDead;
            return true;
        }

        if (hero != null)
        {
            currentHealth = hero.currentHealth;
            maxHealth = hero.maxHealth;
            dead = hero.isDead;
            return true;
        }

        currentHealth = 0f;
        maxHealth = 0f;
        dead = true;
        return false;
    }

    private static Sprite GetSquareSprite()
    {
        if (squareSprite != null)
        {
            return squareSprite;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        squareSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        squareSprite.name = "GeneratedHealthBarSquare";
        return squareSprite;
    }
}
