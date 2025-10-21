using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SpawnManager : MonoBehaviour
{
    // Singleton instance for the SpawnManager
    public static SpawnManager instance { get; private set; }

    [Header("Spawn Settings")]
    [SerializeField] private GameObject target;


    [Header("Spawn Point Settings")]
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private float distanceFromPlayer = 5f;


    [Header("Enemy Settings")]
    [SerializeField] private List<Enemy> enemyPrefabsToSpawn = new List<Enemy>();
    [SerializeField] private SpawnMethod enemySpawnMethod = SpawnMethod.RoundRobin;
    [SerializeField] private int numberOfEnemyToSpawn = 5;
    [SerializeField] private float spawnDelay = 1f;


    [Header("Wave Management")]
    [SerializeField] private int currentWave = 1; // messo come SF per comodità attuale
    [SerializeField] private int baseEnemiesPerWave = 5;
    [SerializeField] private float timeBetweenWaves = 3f;
    private bool waitingForNextWave = false;
    private float waveTimer = 0f;


    // Timer and counters for spawning
    private float spawnTimer = 0f;
    private int spawnedEnemies = 0;
    private bool spawningDone = false;

    // x creazione pool di oggetti  all'avvio del gioco, in modo da riutlizzarli invece di instanz-distruggere continuamente 
    private Dictionary<int, ObjectPool<Enemy>> enemyObjectPools = new Dictionary<int, ObjectPool<Enemy>>();

    public List<Enemy> aliveEnemies { get; private set; } = new List<Enemy>();

    private void Awake()
    {
        instance = this;
        
        for (int i = 0; i < enemyPrefabsToSpawn.Count; i++)
        {
            int index = i;
            if (enemyPrefabsToSpawn[index] == null)
            {
                Debug.LogWarning($"Enemy prefab at index {index} is not assigned.");
                continue;
            }
            enemyObjectPools.Add(index, new ObjectPool<Enemy>(
                createFunc: () => Instantiate(enemyPrefabsToSpawn[index]),
                defaultCapacity: numberOfEnemyToSpawn + 1,
                maxSize: numberOfEnemyToSpawn * 2
            ));
        }

        spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
    }

    private void Update()
    {
        if (spawningDone)
        {
            if (!waitingForNextWave && aliveEnemies.Count == 0)
            {
                waitingForNextWave = true;
                waveTimer = 0f;
            }

            if (waitingForNextWave)
            {
                waveTimer += Time.deltaTime;
                if (waveTimer >= timeBetweenWaves)
                {
                    StartWave();
                }
            }

            return;
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnDelay)
        {
            spawnTimer = 0f;

            if (spawnedEnemies < numberOfEnemyToSpawn)
            {
                int indexToSpawn = GetNextSpawnIndex();
                DoSpawnEnemy(indexToSpawn);
                spawnedEnemies++;
            }


            /*
            //adesso si trova in GetNextSpawnIndex()
            // non serve lo lascio in questo modo per sicurezza

            if (spawnedEnemies < numberOfEnemyToSpawn)
            {
                switch (enemySpawnMethod)
                {
                    case SpawnMethod.RoundRobin:
                        SpawnRoundRobinEnemy(spawnedEnemies);
                        break;
                    case SpawnMethod.Random:
                        SpawnRandomEnemy();
                        break;
                }
                spawnedEnemies++;
            }
            */

            
            else
            {
                spawningDone = true;
            }
        }
    }
    private void DoSpawnEnemy(int spawnIndex)
    {
        if (!enemyObjectPools.ContainsKey(spawnIndex))
        {
            Debug.LogError($"No enemy object pool found for index {spawnIndex}. Check your enemyPrefabs list.");
            return;
        }
        Enemy enemy = enemyObjectPools[spawnIndex].Get();
        enemy.gameObject.transform.SetParent(transform); // Set the parent to the SpawnManager for better organization
        enemy.gameObject.SetActive(true);

        aliveEnemies.Add(enemy);

        // Spawn enemy at a random spawn point that is at least distanceFromPlayer away from the target


        GameEventsManager.instance.enemyEvents.EnemySpawn(enemy.gameObject, GetSpawnPosition(), target, currentWave);
        //enemy.CalculateStats(currentWave);
    }

    private Vector3 GetSpawnPosition()
    {
        int startingPoint = Random.Range(0, spawnPoints.Length);
        Vector3 spawnPosition = spawnPoints[startingPoint].transform.position;
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int spawnPointIndex = (startingPoint + i) % spawnPoints.Length;
            if (Vector3.Distance(target.transform.position, spawnPoints[spawnPointIndex].transform.position) > distanceFromPlayer)
            {
                spawnPosition = spawnPoints[spawnPointIndex].transform.position;
                break;
            }
        }
        return spawnPosition;
    }

    private void StartWave()
    {
        currentWave++;
        spawnedEnemies = 0;
        spawningDone = false;
        waitingForNextWave = false;
        numberOfEnemyToSpawn = Mathf.FloorToInt((float)(baseEnemiesPerWave + Mathf.Pow(currentWave, 2/3) * Mathf.Log10(currentWave) )); // esempio di crescita
    }

    private int GetNextSpawnIndex()
    {
        int maxIndex = enemyPrefabsToSpawn.Count;

        // Se siamo prima della wave 3, limitiamo l'indice massimo
        if (currentWave < 3)
            maxIndex = Mathf.Min(maxIndex, 2); // limitazione per l'healer

        if (enemySpawnMethod == SpawnMethod.RoundRobin)
            return spawnedEnemies % maxIndex;

        return Random.Range(0, maxIndex);
    }


    public enum SpawnMethod
    {
        RoundRobin,
        Random
    }
}
