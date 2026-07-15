using UnityEngine;
using UnityEngine.EventSystems;

public class HeroController : MonoBehaviour
{
    public HeroUnit hero;
    public Camera mainCamera;
    public float blockedClickProbeRadius = 0.04f;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (hero == null)
        {
            return;
        }

        Vector3 screenPosition;

        if (!TryGetPointerDown(out screenPosition))
        {
            return;
        }

        if (IsPointerOverUI())
        {
            return;
        }

        Vector3 worldPosition;

        if (TryGetWorldPosition(screenPosition, out worldPosition) && !ClickHitsBlockedObject(worldPosition))
        {
            hero.MoveTo(worldPosition);
        }
    }

    private bool TryGetPointerDown(out Vector3 screenPosition)
    {
        screenPosition = Vector3.zero;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                screenPosition = touch.position;
                return true;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            screenPosition = Input.mousePosition;
            return true;
        }

        return false;
    }

    private bool TryGetWorldPosition(Vector3 screenPosition, out Vector3 worldPosition)
    {
        worldPosition = Vector3.zero;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return false;
        }

        screenPosition.z = Mathf.Abs(mainCamera.transform.position.z);
        worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;
        return true;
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

    private bool ClickHitsBlockedObject(Vector3 worldPosition)
    {
        Collider2D[] hits = blockedClickProbeRadius > 0f
            ? Physics2D.OverlapCircleAll(worldPosition, blockedClickProbeRadius)
            : Physics2D.OverlapPointAll(worldPosition);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            Transform hitTransform = hits[i].transform;

            if (hitTransform.GetComponentInParent<EntityInfoProvider>() != null
                || hitTransform.GetComponentInParent<TowerBase>() != null
                || hitTransform.GetComponentInParent<TowerBuildSpot>() != null
                || hitTransform.GetComponentInParent<ResourceBuildSpot>() != null
                || hitTransform.GetComponentInParent<ResourceBuilding>() != null)
            {
                return true;
            }
        }

        return false;
    }
}
