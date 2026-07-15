using System.Collections;
using UnityEngine;

public class TowerShootAnimator : MonoBehaviour
{
    public Transform visualRoot;
    public float punchDistance = 0.08f;
    public float punchScale = 1.08f;
    public float duration = 0.12f;

    private Coroutine animationRoutine;

    public void PlayShootAnimation(Vector3 targetPosition)
    {
        Transform root = visualRoot != null ? visualRoot : transform;

        if (root == null || !isActiveAndEnabled)
        {
            return;
        }

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        animationRoutine = StartCoroutine(AnimateShot(root, targetPosition));
    }

    private IEnumerator AnimateShot(Transform root, Vector3 targetPosition)
    {
        Vector3 startLocalPosition = root.localPosition;
        Vector3 startLocalScale = root.localScale;
        Vector3 worldDirection = targetPosition - root.position;
        worldDirection.z = 0f;

        Vector3 localDirection = Vector3.up;

        if (worldDirection.sqrMagnitude > 0.0001f)
        {
            Vector3 normalizedDirection = worldDirection.normalized;
            localDirection = root.parent != null
                ? root.parent.InverseTransformDirection(normalizedDirection)
                : normalizedDirection;
            localDirection.z = 0f;
            localDirection.Normalize();
        }

        Vector3 punchPosition = startLocalPosition + localDirection * punchDistance;
        Vector3 recoilPosition = startLocalPosition - localDirection * punchDistance * 0.45f;
        Vector3 punchScaleValue = startLocalScale * punchScale;
        float totalDuration = Mathf.Max(0.01f, duration);

        yield return LerpRoot(root, startLocalPosition, punchPosition, startLocalScale, punchScaleValue, totalDuration * 0.4f);
        yield return LerpRoot(root, punchPosition, recoilPosition, punchScaleValue, startLocalScale, totalDuration * 0.3f);
        yield return LerpRoot(root, recoilPosition, startLocalPosition, startLocalScale, startLocalScale, totalDuration * 0.3f);

        if (root != null)
        {
            root.localPosition = startLocalPosition;
            root.localScale = startLocalScale;
        }

        animationRoutine = null;
    }

    private IEnumerator LerpRoot(Transform root, Vector3 fromPosition, Vector3 toPosition, Vector3 fromScale, Vector3 toScale, float phaseDuration)
    {
        if (phaseDuration <= 0f)
        {
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < phaseDuration && root != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / phaseDuration);
            t = t * t * (3f - 2f * t);
            root.localPosition = Vector3.LerpUnclamped(fromPosition, toPosition, t);
            root.localScale = Vector3.LerpUnclamped(fromScale, toScale, t);
            yield return null;
        }
    }
}
