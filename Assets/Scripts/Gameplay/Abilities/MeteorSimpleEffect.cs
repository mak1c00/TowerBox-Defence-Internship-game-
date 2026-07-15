using System.Collections;
using UnityEngine;

public class MeteorSimpleEffect : MonoBehaviour
{
    public int meteorPieces = 6;
    public float fallHeight = 4f;
    public float fallDuration = 0.35f;
    public float impactRadius = 1.5f;
    public float groundEffectDuration = 1.2f;
    public Color meteorColor = new Color(1f, 0.28f, 0.05f, 1f);
    public Color groundColor = new Color(1f, 0.22f, 0.02f, 0.45f);

    private static Sprite squareSprite;
    private static Sprite circleSprite;

    private void Start()
    {
        StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        int count = Mathf.Max(1, meteorPieces);

        for (int i = 0; i < count; i++)
        {
            StartCoroutine(FallPiece(i));
        }

        yield return new WaitForSeconds(Mathf.Max(0.01f, fallDuration));
        StartCoroutine(GroundEffect());
        Destroy(gameObject, Mathf.Max(0.01f, groundEffectDuration) + 0.1f);
    }

    private IEnumerator FallPiece(int index)
    {
        Vector2 impactOffset = Random.insideUnitCircle * impactRadius * 0.45f;
        Vector3 endPosition = transform.position + new Vector3(impactOffset.x, impactOffset.y, 0f);
        Vector3 startPosition = endPosition + new Vector3(Random.Range(-0.7f, 0.7f), fallHeight + Random.Range(0f, 0.7f), 0f);
        GameObject piece = new GameObject("MeteorPiece");
        piece.transform.position = startPosition;
        piece.transform.localScale = Vector3.one * Random.Range(0.12f, 0.22f);

        SpriteRenderer renderer = piece.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSquareSprite();
        renderer.color = Color.Lerp(meteorColor, Color.yellow, Random.Range(0f, 0.25f));
        renderer.sortingOrder = 30 + index;

        float elapsed = 0f;
        float durationValue = Mathf.Max(0.01f, fallDuration);

        while (elapsed < durationValue && piece != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durationValue);
            piece.transform.position = Vector3.LerpUnclamped(startPosition, endPosition, t);
            piece.transform.Rotate(0f, 0f, 720f * Time.deltaTime);
            yield return null;
        }

        if (piece != null)
        {
            Destroy(piece);
        }
    }

    private IEnumerator GroundEffect()
    {
        GameObject ground = new GameObject("MeteorGroundEffect");
        ground.transform.position = transform.position;

        SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
        renderer.sprite = GetCircleSprite();
        renderer.color = groundColor;
        renderer.sortingOrder = 25;

        float elapsed = 0f;
        float durationValue = Mathf.Max(0.01f, groundEffectDuration);
        Vector3 startScale = Vector3.one * 0.2f;
        Vector3 endScale = Vector3.one * Mathf.Max(0.2f, impactRadius * 2f);

        while (elapsed < durationValue && ground != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durationValue);
            ground.transform.localScale = Vector3.LerpUnclamped(startScale, endScale, t);

            Color color = groundColor;
            color.a *= 1f - t;
            renderer.color = color;
            yield return null;
        }

        if (ground != null)
        {
            Destroy(ground);
        }
    }

    private static Sprite GetSquareSprite()
    {
        if (squareSprite != null)
        {
            return squareSprite;
        }

        Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                texture.SetPixel(x, y, Color.white);
            }
        }

        texture.Apply();
        squareSprite = Sprite.Create(texture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
        squareSprite.name = "GeneratedMeteorSquare";
        return squareSprite;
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
        float radius = size * 0.45f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(1f - distance / radius);
                texture.SetPixel(x, y, distance <= radius ? new Color(1f, 1f, 1f, alpha) : Color.clear);
            }
        }

        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        circleSprite.name = "GeneratedMeteorGroundCircle";
        return circleSprite;
    }
}
