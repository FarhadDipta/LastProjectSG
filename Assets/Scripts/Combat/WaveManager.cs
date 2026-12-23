using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Config")]
    [SerializeField] private WaveDataSO[] waves;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float delayBetweenWaves = 2.5f;
    [SerializeField] private float minDistanceFromPlayer = 4f;

    [Header("References")]
    [SerializeField] private BulletPool enemyBulletPool;

    public static event Action<int, int> OnWaveChanged;
    public static event Action<int> OnEnemyCountChanged;
    public static event Action OnAllWavesCleared;

    private Transform playerTransform;
    private int aliveEnemies;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        if (waves == null || waves.Length == 0 || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("WaveManager: waves atau spawnPoints belum diisi di Inspector.");
            return;
        }

        StartCoroutine(RunWavesRoutine());
    }

    private IEnumerator RunWavesRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            WaveDataSO currentWave = waves[i];
            OnWaveChanged?.Invoke(i + 1, waves.Length);
            Debug.Log($"Mulai {currentWave.waveName}");

            foreach (WaveSpawnEntry entry in currentWave.spawns)
            {
                if (entry.enemyPrefab == null) continue;

                for (int c = 0; c < entry.count; c++)
                {
                    SpawnEnemy(entry.enemyPrefab);
                    yield return new WaitForSeconds(entry.spawnInterval);
                }
            }

            // Tunggu sampai semua musuh di wave ini dikalahkan
            yield return new WaitUntil(() => aliveEnemies <= 0);

            if (i < waves.Length - 1)
            {
                yield return new WaitForSeconds(delayBetweenWaves);
            }
        }

        Debug.Log("SEMUA WAVE SELESAI - MENANG!");
        OnAllWavesCleared?.Invoke();
    }

    private void SpawnEnemy(EnemyBase prefab)
    {
        Transform point = GetSafeSpawnPoint();
        EnemyBase enemy = Instantiate(prefab, point.position, Quaternion.identity);

        if (enemy is ShooterEnemy shooter)
        {
            shooter.SetBulletPool(enemyBulletPool);
        }

        aliveEnemies++;
        OnEnemyCountChanged?.Invoke(aliveEnemies);
        enemy.OnEnemyDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyBase enemy)
    {
        enemy.OnEnemyDied -= HandleEnemyDied;
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        OnEnemyCountChanged?.Invoke(aliveEnemies);
    }

    private Transform GetSafeSpawnPoint()
    {
        if (playerTransform == null)
            return spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        Transform fallback = spawnPoints[0];
        float maxDist = -1f;

        for (int attempt = 0; attempt < 6; attempt++)
        {
            Transform candidate = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
            float dist = Vector2.Distance(candidate.position, playerTransform.position);
            if (dist >= minDistanceFromPlayer) return candidate;

            if (dist > maxDist)
            {
                maxDist = dist;
                fallback = candidate;
            }
        }

        return fallback;
    }
}