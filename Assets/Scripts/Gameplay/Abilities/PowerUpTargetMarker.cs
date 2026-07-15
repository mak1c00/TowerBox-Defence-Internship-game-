using System.Collections;
using UnityEngine;

public class PowerUpTargetMarker : MonoBehaviour
{
    public float duration = 0.4f;
    public float startScale = 0.3f;
    public float endScale = 1.6f;
    public Color color = new Color(1f, 0.6f, 0.1f, 0.55f);
    public SpriteRenderer spriteRenderer;

    private static Sprite circleSprite;

    public static void Spawn(Vector3 worldPosition, GameObject markerPrefab, Color markerColor)
    {
        GameObject markerObject;

        if (markerPrefab != null)
        {
            markerObject = Instantiate(markerPrefab, worldPosition, Quaternion.identity);
        }
        else
        {
            markerObject = new GameObject("PowerUpTargetMarker");
            markerObject.transform.position = worldPosition;
        }

        PowerUpTargetMarker marker = markerObject.GetComponent<PowerUpTargetMarker>();

        if (marker == null)
        {
            marker = markerObject.AddComponent<PowerUpTargetMarker>();
        }

        marker.color = markerColor;
        marker.EnsureSpriteRenderer();
        marker.spriteRenderer.color = markerColor;
    }

    private void Awake()
    {
        EnsureSpriteRenderer();
    }

    private void Start()
    {
        StartCoroutine(AnimateMarker());
    }

    private IEnumerator AnimateMarker()
    {
        EnsureSpriteRenderer();

        float elapsed = 0f;
        float durationValue = Mathf.Max(0.01f, duration);
        Vector3 start = Vector3.one * Mathf.Max(0.01f, startScale);
        Vector3 end = Vector3.one * Mathf.Max(startScale, endScale);

        while (elapsed < durationValue)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durationValue);
            transform.localScale = Vector3.LerpUnclamped(start, end, t);

            if (spriteRenderer != null)
            {
                Color currentColor = color;
                currentColor.a *= 1f - t;
                spriteRenderer.color = currentColor;
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    private void EnsureSpriteRenderer()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        if (spriteRenderer.sprite == null)
        {
            spriteRenderer.sprite = GetCircleSprite();
        }

        spriteRenderer.sortingOrder = Mathf.Max(spriteRenderer.sortingOrder, 20);
    }

    private static Sprite GetCircleSprite()
    {
        if (circleSprite != null)
        {
            return circleSprite;
        }

        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float outerRadius = size * 0.46f;
        float innerRadius = size * 0.34f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                bool isRing = distance <= outerRadius && distance >= innerRadius;
                texture.SetPixel(x, y, isRing ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        circleSprite.name = "GeneratedPowerUpMarkerCircle";
        return circleSprite;
    }
}
