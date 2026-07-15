using System.Collections;
using UnityEngine;

public class SummonSimpleEffect : MonoBehaviour
{
    public float duration = 0.55f;
    public float startScale = 0.35f;
    public float endScale = 1.8f;
    public Color color = new Color(0.35f, 0.85f, 1f, 0.55f);

    private static Sprite circleSprite;

    private void Start()
    {
        StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = GetCircleSprite();
        renderer.color = color;
        renderer.sortingOrder = 28;

        float elapsed = 0f;
        float durationValue = Mathf.Max(0.01f, duration);
        Vector3 start = Vector3.one * Mathf.Max(0.01f, startScale);
        Vector3 end = Vector3.one * Mathf.Max(startScale, endScale);

        while (elapsed < durationValue)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durationValue);
            transform.localScale = Vector3.LerpUnclamped(start, end, t);

            Color currentColor = color;
            currentColor.a *= 1f - t;
            renderer.color = currentColor;
            yield return null;
        }

        Destroy(gameObject);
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
        float innerRadius = size * 0.18f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                bool inPulse = distance <= outerRadius && distance >= innerRadius;
                texture.SetPixel(x, y, inPulse ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        circleSprite.name = "GeneratedSummonPulseCircle";
        return circleSprite;
    }
}
