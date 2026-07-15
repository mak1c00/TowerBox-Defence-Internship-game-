using UnityEngine;
using UnityEngine.EventSystems;

public class PowerUpManager : MonoBehaviour
{
    public Camera mainCamera;
    public MeteorPowerUp meteorPowerUp;
    public SummonHelpersPowerUp summonHelpersPowerUp;

    private PowerUpType pendingPowerUp;
    private bool waitingForTargetClick;

    public bool IsWaitingForTargetClick
    {
        get { return waitingForTargetClick; }
    }

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (!waitingForTargetClick)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelTargeting();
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

        if (!TryGetWorldPosition(screenPosition, out worldPosition))
        {
            return;
        }

        CastPendingPowerUp(worldPosition);
    }

    public void ActivateMeteor()
    {
        if (meteorPowerUp == null || !meteorPowerUp.IsReady)
        {
            return;
        }

        pendingPowerUp = PowerUpType.Meteor;
        waitingForTargetClick = true;
    }

    public void ActivateSummonHelpers()
    {
        if (summonHelpersPowerUp == null || !summonHelpersPowerUp.IsReady)
        {
            return;
        }

        pendingPowerUp = PowerUpType.SummonHelpers;
        waitingForTargetClick = true;
    }

    public void CancelTargeting()
    {
        waitingForTargetClick = false;
    }

    private void CastPendingPowerUp(Vector3 worldPosition)
    {
        bool castSucceeded = false;

        if (pendingPowerUp == PowerUpType.Meteor && meteorPowerUp != null)
        {
            castSucceeded = meteorPowerUp.TryCast(worldPosition);
        }
        else if (pendingPowerUp == PowerUpType.SummonHelpers && summonHelpersPowerUp != null)
        {
            castSucceeded = summonHelpersPowerUp.TryCast(worldPosition);
        }

        if (castSucceeded)
        {
            waitingForTargetClick = false;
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

        screenPosition.z = -mainCamera.transform.position.z;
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
}
