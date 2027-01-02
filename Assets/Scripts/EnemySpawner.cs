using UnityEngine;
using UnityEngine.Assertions;
using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;

using Random = UnityEngine.Random;

[Serializable]
public struct EnemyPoolItem
{
    public int weight;
    public GameObject prefab;
}

[Serializable]
public struct SpawnConfiner
{
    public float minDistFromPlayer;
    public Vector2 min;
    public Vector2 max;
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] EnemyPoolItem[] pool;

    int numSpawns = 0;

    [SerializeField] int maxEnemies;
    [SerializeField] AnimationCurve enemiesPerWave;
    [SerializeField] AnimationCurve spawnInterval;

    [SerializeField] SpawnConfiner spawnConfiner;

    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] int waveAnnounceTime;

    bool startingWave = false;
    float spawnTimer = 0;

    readonly List<GameObject> prefabPool = new();
    readonly Dictionary<GameObject, Queue<GameObject>> inactiveEnemies = new();
    readonly Dictionary<GameObject, GameObject> prefabLookupTable = new();
    readonly HashSet<GameObject> activeEnemies = new();

    void Awake()
    {
        foreach (var item in pool)
        {
            for (int i = 0; i < item.weight; i++)
            {
                prefabPool.Add(item.prefab);
            }
        }
    }

    void Update()
    {
        if (startingWave) return;            // wave is being announced
        if (activeEnemies.Count > 0) return; // enemies still alive, so wait

        spawnTimer -= Time.deltaTime; // break only counts down once all are dead

        StartCoroutine(StartWave());
    }

    IEnumerator StartWave()
    {
        startingWave = true;

        int enemiesInWave = (int)enemiesPerWave.Evaluate(numSpawns++);

        waveText.text = "Wave " + (numSpawns);
        waveText.gameObject.SetActive(true);

        yield return new WaitForSeconds(waveAnnounceTime);

        waveText.gameObject.SetActive(false);

        for (int i = 0; i < enemiesInWave && activeEnemies.Count < maxEnemies; i++) SpawnEnemy();

        spawnTimer = spawnInterval.Evaluate(numSpawns);
        startingWave = false;
    }

    void SpawnEnemy()
    {
        var enemy = GetFromPool();
        enemy.transform.position = ChooseSpawnPosition();
        enemy.SetActive(true);
        activeEnemies.Add(enemy);    
    }

    Vector2 ChooseSpawnPosition()
    {
        const int maxTries = 10;
        int i = 0;

        Vector2 spawnPos = default;

        do {
            if (++i == maxTries) break;

            spawnPos = new(
                Random.Range(spawnConfiner.min.x, spawnConfiner.max.x),
                Random.Range(spawnConfiner.min.y, spawnConfiner.max.y)
            );
        } while (Vector2.Distance(GameManager.Instance.Player.position, spawnPos) < spawnConfiner.minDistFromPlayer);

        return spawnPos;
    }

    GameObject GetFromPool()
    {
        GameObject prefab = prefabPool[Random.Range(0, prefabPool.Count)];

        if (inactiveEnemies.TryGetValue(prefab, out var queue) && queue.Count > 0)
            return queue.Dequeue();

        GameObject enemy = Instantiate(prefab);
        enemy.SetActive(false);

        prefabLookupTable[enemy] = prefab;
        if (!inactiveEnemies.ContainsKey(prefab))
            inactiveEnemies[prefab] = new();

        if (enemy.TryGetComponent<IDespawnNotifier>(out var notifier))
        {
            notifier.OnDestroyRequested += ReturnToPool;
        }
        else
        {
            Assert.IsTrue(false, "Add a despawn notifier!!!!!!!!");
        }

        return enemy;
    }

    void ReturnToPool(GameObject enemy)
    {
        if (!activeEnemies.Remove(enemy)) return; 
        enemy.SetActive(false);
        inactiveEnemies[prefabLookupTable[enemy]].Enqueue(enemy);
    }
}
