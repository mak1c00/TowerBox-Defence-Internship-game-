using UnityEngine;

public class FloatingResourceIcon : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float lifetime = 0.8f;
    public float riseDistance = 0.45f;
    public float startScale = 0.35f;

    private static Sprite fallbackSprite;
    private Vector3 startPosition;
    private float age;

    private void Awake()
    {
        EnsureRenderer();
        startPosition = transform.position;
        transform.localScale = Vector3.one * startScale;
    }

    public void Initialize(Sprite sprite)
    {
        EnsureRenderer();
        spriteRenderer.sprite = sprite != null ? sprite : GetFallbackSprite();
        startPosition = transform.position;
        age = 0f;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float t = lifetime <= 0f ? 1f : Mathf.Clamp01(age / lifetime);

        transform.position = startPosition + Vector3.up * (riseDistance * t);

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f - t;
            spriteRenderer.color = color;
        }

        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void EnsureRenderer()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sortingOrder = 90;
    }

    private static Sprite GetFallbackSprite()
    {
        if (fallbackSprite != null)
        {
            return fallbackSprite;
        }

        Texture2D texture = new Texture2D(12, 12);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                bool inside = Mathf.Abs(x - 5.5f) + Mathf.Abs(y - 5.5f) < 5.5f;
                texture.SetPixel(x, y, inside ? new Color(1f, 0.85f, 0.25f, 1f) : Color.clear);
            }
        }

        texture.Apply();
        fallbackSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 16f);
        return fallbackSprite;
    }
}
