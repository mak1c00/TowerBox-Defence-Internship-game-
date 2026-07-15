using UnityEngine;

public class PathRoute : MonoBehaviour
{
    public Transform[] waypoints;

    public int Count
    {
        get { return waypoints == null ? 0 : waypoints.Length; }
    }

    public Transform GetPoint(int index)
    {
        if (waypoints == null || index < 0 || index >= waypoints.Length)
        {
            return null;
        }

        return waypoints[index];
    }

    public Vector3 GetStartPosition()
    {
        Transform startPoint = GetFirstValidPoint();
        return startPoint != null ? startPoint.position : transform.position;
    }

    public Vector3 GetEndPosition()
    {
        Transform endPoint = GetLastValidPoint();
        return endPoint != null ? endPoint.position : transform.position;
    }

    private Transform GetFirstValidPoint()
    {
        if (waypoints == null)
        {
            return null;
        }

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] != null)
            {
                return waypoints[i];
            }
        }

        return null;
    }

    private Transform GetLastValidPoint()
    {
        if (waypoints == null)
        {
            return null;
        }

        for (int i = waypoints.Length - 1; i >= 0; i--)
        {
            if (waypoints[i] != null)
            {
                return waypoints[i];
            }
        }

        return null;
    }
}
