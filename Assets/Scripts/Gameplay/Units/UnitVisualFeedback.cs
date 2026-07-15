using System.Collections;
using UnityEngine;

public class UnitVisualFeedback : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Transform visualRoot;
    public float wobbleAmount = 0.03f;
    public float wobbleSpeed = 4f;
    public Color hitColor = Color.red;
    public float hitFlashDuration = 0.08f;
    public float deathDuration = 0.45f;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;
    private Coroutine hitRoutine;
    private Coroutine deathRoutine;
    private bool wobbleEnabled = true;
    private bool isDying;

    public float DeathDuration
    {
        get { return Mathf.Max(0.01f, deathDuration); }
    }

    private void Awake()
    {
        CacheVisuals();
    }

    private void Update()
    {
        if (isDying || !wobbleEnabled || visualRoot == null)
        {
            return;
        }

        float offset = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;

        if (visualRoot == transform)
        {
            visualRoot.localRotation = originalLocalRotation * Quaternion.Euler(0f, 0f, offset * 80f);
        }
        else
        {
            visualRoot.localPosition = originalLocalPosition + new Vector3(offset, 0f, 0f);
        }
    }

    public void SetMoving(bool moving)
    {
        wobbleEnabled = moving;

        if (!moving && visualRoot != null)
        {
            if (visualRoot != transform)
            {
                visualRoot.localPosition = originalLocalPosition;
            }

            visualRoot.localRotation = originalLocalRotation;
        }
    }

    public void PlayHitFlash()
    {
        if (isDying || !isActiveAndEnabled)
        {
            return;
        }

        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
        }

        hitRoutine = StartCoroutine(HitFlashRoutine());
    }

    public void PlayDeathAnimation()
    {
        if (deathRoutine != null || !isActiveAndEnabled)
        {
            return;
        }

        isDying = true;

        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
            hitRoutine = null;
        }

        RestoreColors();
        deathRoutine = StartCoroutine(DeathRoutine());
    }

    public void ResetVisualState()
    {
        EnsureColorCache();
        isDying = false;
        wobbleEnabled = true;

        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
            hitRoutine = null;
        }

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
            deathRoutine = null;
        }

        RestoreColors();

        if (visualRoot != null)
        {
            if (visualRoot != transform)
            {
                visualRoot.localPosition = originalLocalPosition;
            }

            visualRoot.localRotation = originalLocalRotation;
            visualRoot.localScale = originalLocalScale;
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        ApplyHitColor();
        yield return new WaitForSeconds(Mathf.Max(0.01f, hitFlashDuration));
        RestoreColors();
        hitRoutine = null;
    }

    private IEnumerator DeathRoutine()
    {
        EnsureColorCache();

        Vector3 startPosition = visualRoot != null ? visualRoot.localPosition : Vector3.zero;
        Quaternion startRotation = visualRoot != null ? visualRoot.localRotation : Quaternion.identity;
        float durationValue = DeathDuration;
        float elapsed = 0f;

        while (elapsed < durationValue)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durationValue);
            float eased = t * t * (3f - 2f * t);

            if (visualRoot != null)
            {
                if (visualRoot != transform)
                {
                    visualRoot.localPosition = startPosition + new Vector3(0.1f * eased, -0.1f * eased, 0f);
                }

                visualRoot.localRotation = startRotation * Quaternion.Euler(0f, 0f, -75f * eased);
            }

            ApplyAlpha(1f - eased);
            yield return null;
        }

        ApplyAlpha(0f);
        deathRoutine = null;
    }

    private void CacheVisuals()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (visualRoot == null)
        {
            visualRoot = spriteRenderer != null ? spriteRenderer.transform : transform;
        }

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }

        if (visualRoot != null)
        {
            originalLocalPosition = visualRoot.localPosition;
            originalLocalRotation = visualRoot.localRotation;
            originalLocalScale = visualRoot.localScale;
        }
    }

    private void ApplyHitColor()
    {
        EnsureColorCache();

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null)
            {
                continue;
            }

            Color color = hitColor;
            color.a = originalColors[i].a;
            spriteRenderers[i].color = color;
        }
    }

    private void RestoreColors()
    {
        EnsureColorCache();

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = originalColors[i];
            }
        }
    }

    private void ApplyAlpha(float alpha)
    {
        EnsureColorCache();

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null)
            {
                continue;
            }

            Color color = originalColors[i];
            color.a *= Mathf.Clamp01(alpha);
            spriteRenderers[i].color = color;
        }
    }

    private void EnsureColorCache()
    {
        if (spriteRenderers == null || originalColors == null || spriteRenderers.Length != originalColors.Length)
        {
            CacheVisuals();
        }
    }
}
