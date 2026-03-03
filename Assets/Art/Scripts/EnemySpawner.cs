using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int enemyStartingHealth = 40;

    [Header("Match Length")]
    [SerializeField] private float matchDuration = 90f; // 1:30

    [Header("Difficulty Ramp")]
    [SerializeField] private int startMaxEnemies = 8;
    [SerializeField] private int endMaxEnemies = 25;

    [Tooltip("Spawn time range at START (seconds)")]
    [SerializeField] private float startMinSpawnTime = 1.2f;
    [SerializeField] private float startMaxSpawnTime = 2.0f;

    [Tooltip("Spawn time range at END (seconds)")]
    [SerializeField] private float endMinSpawnTime = 0.35f;
    [SerializeField] private float endMaxSpawnTime = 0.75f;

    private float timeUntilSpawn;

    // Track what THIS spawner created
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Awake()
    {
        SetTimeUntilSpawn(startMinSpawnTime, startMaxSpawnTime);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return; // paused at win/death

        // Clean list (removes destroyed enemies)
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if (spawnedEnemies[i] == null)
                spawnedEnemies.RemoveAt(i);
        }

        timeUntilSpawn -= Time.deltaTime;

        int currentCap = GetCurrentMaxEnemies();

        if (timeUntilSpawn <= 0f && spawnedEnemies.Count < currentCap)
        {
            SpawnEnemy();
            SetTimeUntilSpawn(GetCurrentMinSpawn(), GetCurrentMaxSpawn());
        }
        else if (timeUntilSpawn <= 0f)
        {
            // If capped, check again soon so it spawns right after one dies
            timeUntilSpawn = 0.1f;
        }
    }

    // 0 at start, 1 at end (based on time since level load)
    private float GetProgress()
    {
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / Mathf.Max(1f, matchDuration));
        return t;
    }

    private int GetCurrentMaxEnemies()
    {
        float p = GetProgress();
        return Mathf.RoundToInt(Mathf.Lerp(startMaxEnemies, endMaxEnemies, p));
    }

    private float GetCurrentMinSpawn()
    {
        float p = GetProgress();
        return Mathf.Lerp(startMinSpawnTime, endMinSpawnTime, p);
    }

    private float GetCurrentMaxSpawn()
    {
        float p = GetProgress();
        return Mathf.Lerp(startMaxSpawnTime, endMaxSpawnTime, p);
    }

    private void SetTimeUntilSpawn(float minTime, float maxTime)
    {
        if (maxTime < minTime) maxTime = minTime;
        timeUntilSpawn = Random.Range(minTime, maxTime);
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("[EnemySpawner] enemyPrefab is not assigned!");
            return;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        spawnedEnemies.Add(newEnemy);

        HealthSystem health = newEnemy.GetComponent<HealthSystem>();
        if (health == null)
        {
            health = newEnemy.AddComponent<HealthSystem>();
        }

        health.SetMaxHealth(enemyStartingHealth);
        health.SetHealth(enemyStartingHealth);

        Debug.Log($"[EnemySpawner] Spawned: {newEnemy.name} | Alive={spawnedEnemies.Count} | Cap={GetCurrentMaxEnemies()}");
    }
}