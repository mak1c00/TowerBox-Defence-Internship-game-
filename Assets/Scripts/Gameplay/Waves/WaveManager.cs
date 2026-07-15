using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WaveData
{
    public List<WaveGroup> groups = new List<WaveGroup>();
    public float delayAfterWave = 5f;
}

[Serializable]
public class WaveGroup
{
    public GameObject enemyPrefab;
    public int count = 1;
    public float spawnDelay = 0.5f;
    public PathRoute pathRoute;
    public float delayBeforeGroup;
}

public class WaveManager : MonoBehaviour
{
    public List<WaveData> waves = new List<WaveData>();
    public EnemySpawner spawner;
    public LevelManager levelManager;
    public ResourceManager resourceManager;
    public float firstWaveDelay = 1f;
    public bool autoStartFirstWave = true;

    [SerializeField] private int currentWaveIndex = -1;
    [SerializeField] private bool waveInProgress;

    public event Action OnWaveChanged;

    private readonly List<Enemy> aliveEnemies = new List<Enemy>();
    private Coroutine waveRoutine;
    private bool waitingForNextWave;
    private bool skipDelayRequested;
    private bool completedAllWaves;

    public int CurrentWaveIndex
    {
        get { return currentWaveIndex; }
    }

    public int CurrentWaveNumber
    {
        get
        {
            if (TotalWaves <= 0)
            {
                return 0;
            }

            if (currentWaveIndex < 0)
            {
                return 0;
            }

            if (currentWaveIndex >= TotalWaves)
            {
                return TotalWaves;
            }

            return currentWaveIndex + 1;
        }
    }

    public int TotalWaves
    {
        get { return waves == null ? 0 : waves.Count; }
    }

    public bool WaveInProgress
    {
        get { return waveInProgress; }
    }

    public bool IsWaitingForNextWave
    {
        get { return waitingForNextWave; }
    }

    private void Awake()
    {
        currentWaveIndex = -1;
        waveInProgress = false;
        waitingForNextWave = false;
        skipDelayRequested = false;
        completedAllWaves = false;
    }

    private void Start()
    {
        NotifyWaveChanged();

        if (autoStartFirstWave)
        {
            StartWaveFlow(firstWaveDelay);
        }
    }

    public void StartNextWave()
    {
        if (waveInProgress)
        {
            return;
        }

        if (waitingForNextWave)
        {
            skipDelayRequested = true;
            return;
        }

        if (waveRoutine != null)
        {
            return;
        }

        if (currentWaveIndex + 1 >= TotalWaves)
        {
            CompleteAllWaves();
            return;
        }

        StartWaveFlow(0f);
    }

    public void SkipToNextWave()
    {
        if (waveInProgress)
        {
            return;
        }

        if (waitingForNextWave)
        {
            skipDelayRequested = true;
            return;
        }

        StartNextWave();
    }

    public bool AreAllWavesCompleted()
    {
        return completedAllWaves || TotalWaves == 0 || currentWaveIndex >= TotalWaves;
    }

    private void StartWaveFlow(float initialDelay)
    {
        if (waveRoutine == null)
        {
            waveRoutine = StartCoroutine(RunWaveFlow(initialDelay));
        }
    }

    private IEnumerator RunWaveFlow(float initialDelay)
    {
        if (initialDelay > 0f)
        {
            yield return WaitForSkippableDelay(initialDelay);
        }

        while (!LevelHasEnded() && currentWaveIndex + 1 < TotalWaves)
        {
            yield return RunSingleWave(currentWaveIndex + 1);

            if (LevelHasEnded())
            {
                break;
            }

            if (currentWaveIndex + 1 < TotalWaves)
            {
                WaveData finishedWave = waves[currentWaveIndex];
                float delayAfterWave = finishedWave != null ? finishedWave.delayAfterWave : 0f;
                yield return WaitForSkippableDelay(delayAfterWave);
            }
        }

        if (!LevelHasEnded() && currentWaveIndex + 1 >= TotalWaves)
        {
            CompleteAllWaves();
        }

        waveRoutine = null;
    }

    private IEnumerator RunSingleWave(int waveIndex)
    {
        if (waveIndex < 0 || waveIndex >= TotalWaves)
        {
            yield break;
        }

        WaveData wave = waves[waveIndex];
        currentWaveIndex = waveIndex;
        waveInProgress = true;
        aliveEnemies.Clear();
        NotifyWaveChanged();

        if (wave != null && wave.groups != null)
        {
            for (int groupIndex = 0; groupIndex < wave.groups.Count; groupIndex++)
            {
                if (LevelHasEnded())
                {
                    break;
                }

                WaveGroup group = wave.groups[groupIndex];

                if (group == null)
                {
                    continue;
                }

                if (group.delayBeforeGroup > 0f)
                {
                    yield return WaitDuringWave(group.delayBeforeGroup);
                }

                if (LevelHasEnded())
                {
                    break;
                }

                yield return SpawnGroup(group);
            }
        }

        while (!LevelHasEnded())
        {
            RemoveInactiveEnemies();

            if (aliveEnemies.Count == 0)
            {
                break;
            }

            yield return null;
        }

        RemoveInactiveEnemies();
        waveInProgress = false;
        NotifyWaveChanged();
    }

    private IEnumerator SpawnGroup(WaveGroup group)
    {
        if (spawner == null)
        {
            Debug.LogWarning("WaveManager has no EnemySpawner assigned.", this);
            yield break;
        }

        if (group.enemyPrefab == null)
        {
            Debug.LogWarning("WaveGroup has no enemy prefab assigned.", this);
            yield break;
        }

        int spawnCount = Mathf.Max(0, group.count);

        for (int i = 0; i < spawnCount; i++)
        {
            if (LevelHasEnded())
            {
                break;
            }

            Enemy enemy = spawner.SpawnEnemy(group.enemyPrefab, group.pathRoute, levelManager, resourceManager);

            if (enemy != null)
            {
                aliveEnemies.Add(enemy);
            }

            if (i < spawnCount - 1 && group.spawnDelay > 0f)
            {
                yield return WaitDuringWave(group.spawnDelay);
            }
        }
    }

    private IEnumerator WaitForSkippableDelay(float delay)
    {
        if (delay <= 0f)
        {
            yield break;
        }

        waitingForNextWave = true;
        skipDelayRequested = false;
        NotifyWaveChanged();

        float elapsed = 0f;

        while (elapsed < delay && !skipDelayRequested && !LevelHasEnded())
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        waitingForNextWave = false;
        skipDelayRequested = false;
        NotifyWaveChanged();
    }

    private IEnumerator WaitDuringWave(float delay)
    {
        float elapsed = 0f;

        while (elapsed < delay && !LevelHasEnded())
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private void RemoveInactiveEnemies()
    {
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (aliveEnemies[i] == null || aliveEnemies[i].IsDead)
            {
                aliveEnemies.RemoveAt(i);
            }
        }
    }

    private void CompleteAllWaves()
    {
        if (completedAllWaves)
        {
            return;
        }

        completedAllWaves = true;
        currentWaveIndex = TotalWaves;
        waveInProgress = false;
        waitingForNextWave = false;
        skipDelayRequested = false;
        NotifyWaveChanged();

        if (levelManager != null && !levelManager.IsLevelOver)
        {
            levelManager.WinLevel();
        }
    }

    private bool LevelHasEnded()
    {
        return levelManager != null && levelManager.IsLevelOver;
    }

    private void NotifyWaveChanged()
    {
        if (OnWaveChanged != null)
        {
            OnWaveChanged.Invoke();
        }
    }
}
