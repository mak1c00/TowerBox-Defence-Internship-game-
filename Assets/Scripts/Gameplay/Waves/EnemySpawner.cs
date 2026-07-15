using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Transform fallbackSpawnPoint;

    public Enemy SpawnEnemy(GameObject enemyPrefab, PathRoute route, LevelManager levelManager, ResourceManager resourceManager)
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy prefab is missing.", this);
            return null;
        }

        Vector3 spawnPosition = GetSpawnPosition(route);
        GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        Enemy enemy = enemyObject.GetComponent<Enemy>();

        if (enemy == null)
        {
            Debug.LogWarning("Spawned enemy prefab is missing an Enemy component.", enemyObject);
            return null;
        }

        enemy.Initialize(route, levelManager, resourceManager);
        return enemy;
    }

    private Vector3 GetSpawnPosition(PathRoute route)
    {
        if (route != null && route.Count > 0)
        {
            return route.GetStartPosition();
        }

        if (fallbackSpawnPoint != null)
        {
            return fallbackSpawnPoint.position;
        }

        return transform.position;
    }
}
