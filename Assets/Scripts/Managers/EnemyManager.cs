using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyManager : MonoBehaviour
{

    [Header("Prefabs & Spawn")]
    [SerializeField] private GameObject scoutPrefab;
    [SerializeField] private GameObject behemothPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Waves")]
    [SerializeField] private List<WaveConfig> waves = new List<WaveConfig>();
    [SerializeField] private float timeBetweenWaves = 3f;

    public event Action<int, int> OnWaveChanged;      // (waveIndex1Based, totalWaves)
    public event Action<int> OnEnemiesCountChanged;   // aliveCount
    public event Action OnAllWavesCleared;

    private readonly List<GameObject> activeEnemies = new List<GameObject>();
    private int currentWaveIndex = -1;
    private bool spawningWave;
    private bool levelCompleted;

    public int AliveCount => activeEnemies.Count;

    public void StartWaves()
    {
        StopAllCoroutines();
        ClearEnemies();
        currentWaveIndex = -1;
        levelCompleted = false;
        StartCoroutine(WaveLoop());
    }

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy != null && !activeEnemies.Contains(enemy))
        {
            activeEnemies.Add(enemy);
            OnEnemiesCountChanged?.Invoke(activeEnemies.Count);
        }
    }

    public void UnregisterEnemy(GameObject enemy)
    {
        if (activeEnemies.Remove(enemy))
        {
            OnEnemiesCountChanged?.Invoke(activeEnemies.Count);
            CheckWaveCompletion();
        }
    }

    private IEnumerator WaveLoop()
    {
        while (currentWaveIndex + 1 < waves.Count)
        {
            currentWaveIndex++;
            WaveConfig wave = waves[currentWaveIndex];
            OnWaveChanged?.Invoke(currentWaveIndex + 1, waves.Count);

            spawningWave = true;
            yield return StartCoroutine(SpawnWave(wave));
            spawningWave = false;

            // Espera hasta que no quede ningún enemigo vivo en la oleada actual
            yield return new WaitUntil(() => activeEnemies.Count == 0);

            if (currentWaveIndex + 1 < waves.Count)
                yield return new WaitForSeconds(timeBetweenWaves);
        }

        levelCompleted = true;
        OnAllWavesCleared?.Invoke();
    }

    private IEnumerator SpawnWave(WaveConfig wave)
    {
        for (int i = 0; i < wave.scoutCount; i++)
        {
            SpawnOne(scoutPrefab);
            yield return new WaitForSeconds(wave.spawnInterval);
        }

        for (int i = 0; i < wave.behemothCount; i++)
        {
            SpawnOne(behemothPrefab);
            yield return new WaitForSeconds(wave.spawnInterval);
        }
    }

    private void SpawnOne(GameObject prefab)
    {
        if (prefab == null || spawnPoints == null || spawnPoints.Length == 0) return;

        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        Vector3 pos = point.position;

        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
            pos = hit.position;

        GameObject enemy = Instantiate(prefab, pos, point.rotation);
        
        enemy.GetComponent<EnemyStats>().Initialize(this);

        RegisterEnemy(enemy);
    }

    private void CheckWaveCompletion()
    {
        if (!spawningWave && !levelCompleted && activeEnemies.Count == 0 && currentWaveIndex >= waves.Count - 1)
        {
            levelCompleted = true;
            OnAllWavesCleared?.Invoke();
        }
    }

    private void ClearEnemies()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] != null) Destroy(activeEnemies[i]);
        }
        activeEnemies.Clear();
    }
}