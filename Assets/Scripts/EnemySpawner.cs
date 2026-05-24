using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] spawnPoints;

    public int enemiesPerWave = 4;
    public float spawnDelay = 0.5f;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private int spawnIndex = 0;
    private int totalSpawned = 0;
    private bool waveCompleted = false;

    public event System.Action OnWaveCompleted;

    void Start()
    {
        // Знаходимо гравця в сцені
        if (player == null)
        {
            PlayerMovement playerObj = FindFirstObjectByType<PlayerMovement>();
            if (playerObj != null)
                player = playerObj.transform;
        }

        StartCoroutine(SpawnWave());
    }
    IEnumerator SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void Update()
    {
        if (waveCompleted) return;

        // Прибираємо мертвих
        activeEnemies.RemoveAll(e => e == null);

        // Якщо всі заспавнились і всі мертві
        if (totalSpawned >= enemiesPerWave && activeEnemies.Count == 0)
        {
            waveCompleted = true;
            Debug.Log("Кімнату зачищено!");
            OnWaveCompleted?.Invoke();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;

        Transform spawnPoint = spawnPoints[spawnIndex % spawnPoints.Length];
        spawnIndex++;

        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null && player != null)
            ai.SetPlayer(player);

        activeEnemies.Add(enemy);
        totalSpawned++;
    }
}