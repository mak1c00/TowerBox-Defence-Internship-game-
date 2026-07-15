using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyPathFollower : MonoBehaviour
{
    [SerializeField] private float waypointReachDistance = 0.05f;
    [SerializeField] private int currentWaypointIndex;

    private PathRoute route;
    private Enemy enemy;
    private bool isInitialized;
    public bool IsPaused { get; private set; }

    public int CurrentWaypointIndex
    {
        get { return currentWaypointIndex; }
    }

    public void Initialize(PathRoute route, Enemy enemy)
    {
        this.route = route;
        this.enemy = enemy;
        currentWaypointIndex = 0;
        IsPaused = false;
        isInitialized = route != null && enemy != null && route.Count > 0;
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
    }

    private void Update()
    {
        if (!isInitialized || enemy == null || enemy.IsDead || IsPaused)
        {
            return;
        }

        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        SkipMissingWaypoints();

        if (currentWaypointIndex >= route.Count)
        {
            enemy.ReachBase();
            return;
        }

        Transform targetPoint = route.GetPoint(currentWaypointIndex);

        if (targetPoint == null)
        {
            currentWaypointIndex++;
            return;
        }

        float moveStep = enemy.CurrentMoveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, moveStep);

        if (Vector3.Distance(transform.position, targetPoint.position) <= waypointReachDistance)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= route.Count)
            {
                enemy.ReachBase();
            }
        }
    }

    private void SkipMissingWaypoints()
    {
        while (currentWaypointIndex < route.Count && route.GetPoint(currentWaypointIndex) == null)
        {
            currentWaypointIndex++;
        }
    }
}
