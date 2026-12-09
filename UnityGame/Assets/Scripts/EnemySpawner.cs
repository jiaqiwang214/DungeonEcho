using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy References")]

    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private GameObject bossPrefab;

    [SerializeField]
    private Transform player;

    [Header("Spawn Settings")]

    [SerializeField]
    private float spawnInterval = 2f;

    [SerializeField]
    private int maxEnemies = 10;

    [SerializeField]
    private float minSpawnDistance = 3f;

    [SerializeField]
    private float waveBreakTime = 5f;

    private int currentWave = 1;

    private int enemiesToSpawn;

    private int enemiesSpawned;

    private float timer;

    private float breakTimer;

    private bool isBetweenWaves;

    private EnemyHealth activeBoss;

    private List<GameObject> enemies =
        new List<GameObject>();

    public int CurrentWave => currentWave;

    public bool IsBossWave =>
        currentWave % 5 == 0;

    public EnemyHealth ActiveBoss =>
        activeBoss;

    public int RemainingEnemies =>
        enemiesToSpawn -
        enemiesSpawned +
        enemies.Count;

    public bool IsBetweenWaves =>
        isBetweenWaves;

    public float BreakTimer =>
        breakTimer;

    private void Start()
    {
        StartWave();
    }

    private void Update()
    {
        if (player == null ||
            enemyPrefab == null)
            return;

        if (Time.timeScale == 0f)
            return;

        enemies.RemoveAll(
            enemy => enemy == null
        );

        if (isBetweenWaves)
        {
            breakTimer -= Time.deltaTime;

            if (breakTimer <= 0f)
            {
                currentWave++;

                RunStatsManager.Instance?
                    .RecordWave(currentWave);

                SaveManager.Instance?
                    .RecordWave(currentWave);

                // Android SDK Analytics.

                SDKManager.Instance?
                    .TrackWaveStarted(currentWave);

                StartWave();
            }

            return;
        }

        if (enemiesSpawned >= enemiesToSpawn)
        {
            if (enemies.Count == 0)
            {
                isBetweenWaves = true;

                breakTimer = waveBreakTime;

                Debug.Log(
                    "Wave " +
                    currentWave +
                    " cleared!"
                );
            }

            return;
        }

        timer += Time.deltaTime;

        float interval = Mathf.Max(
            0.5f,
            spawnInterval -
            (currentWave - 1) * 0.15f
        );

        if (timer >= interval &&
            enemies.Count < maxEnemies)
        {
            timer = 0f;

            SpawnEnemy();
        }
    }

    private void StartWave()
    {
        enemiesToSpawn =
            IsBossWave
            ? 1
            : 5 + (currentWave - 1) * 3;

        enemiesSpawned = 0;

        timer = 0f;

        isBetweenWaves = false;

        activeBoss = null;

        Debug.Log(
            IsBossWave
            ? "BOSS WAVE " + currentWave
            : "Starting Wave " + currentWave
        );
    }

    private void SpawnEnemy()
    {
        GameObject prefab =
            IsBossWave
            ? bossPrefab
            : enemyPrefab;

        if (prefab == null)
        {
            Debug.LogError(
                "Missing enemy prefab!"
            );

            return;
        }

        for (int i = 0; i < 20; i++)
        {
            Vector2 spawnPosition =
                new Vector2(
                    Random.Range(-6.5f, 6.5f),
                    Random.Range(-3f, 3f)
                );

            if (
                Vector2.Distance(
                    spawnPosition,
                    player.position
                ) < minSpawnDistance
            )
            {
                continue;
            }

            float checkRadius =
                IsBossWave ? 1.3f : 0.4f;

            if (
                Physics2D.OverlapCircle(
                    spawnPosition,
                    checkRadius
                ) != null
            )
            {
                continue;
            }

            GameObject enemy =
                Instantiate(
                    prefab,
                    spawnPosition,
                    Quaternion.identity
                );

            EnemyHealth health =
                enemy.GetComponent<EnemyHealth>();

            EnemyAI ai =
                enemy.GetComponent<EnemyAI>();

            EnemyAttack attack =
                enemy.GetComponent<EnemyAttack>();

            if (IsBossWave)
            {
                int bossLevel = currentWave / 5;

                AudioManager.Instance?
                    .PlayBossSpawn();

                if (health != null)
                {
                    health.SetMaxHealth(
                        1000 +
                        (bossLevel - 1) * 400
                    );

                    activeBoss = health;
                }

                if (ai != null)
                {
                    ai.SetMoveSpeed(
                        1.5f +
                        (bossLevel - 1) * 0.1f
                    );
                }

                if (attack != null)
                {
                    attack.SetDamage(
                        25 +
                        (bossLevel - 1) * 5
                    );
                }
            }
            else
            {
                if (health != null)
                {
                    health.SetMaxHealth(
                        100 +
                        (currentWave - 1) * 20
                    );
                }

                if (ai != null)
                {
                    ai.SetMoveSpeed(
                        2f +
                        (currentWave - 1) * 0.15f
                    );
                }

                if (attack != null)
                {
                    attack.SetDamage(
                        10 +
                        (currentWave - 1) * 2
                    );
                }
            }

            enemies.Add(enemy);

            enemiesSpawned++;

            break;
        }
    }
}
