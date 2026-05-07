using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Transform _enemyContainer; // NEW: Parent container
    [SerializeField] private int _poolSize = 10;
    [SerializeField] private int _maxActiveEnemies = 10;
    [SerializeField] private int _minActiveEnemies = 6;
    [SerializeField] private float _spawnInterval;

    private Queue<GameObject> pooledEnemies = new Queue<GameObject>();
    private int activeEnemyCount = 0;
    private float _spawnTimer = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        InitializePool();
    }

    void Update()
    {
        if (activeEnemyCount < _maxActiveEnemies)
        {
            _spawnInterval = Random.Range(2f, 6f);
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= _spawnInterval && activeEnemyCount < _minActiveEnemies)
            {
                SpawnEnemy();
                _spawnTimer = 0f;
            }
        }
    }

    void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject enemy = Instantiate(_enemyPrefab, _enemyContainer); // CHANGED: Parent to container
            enemy.SetActive(false);
            pooledEnemies.Enqueue(enemy);
        }
    }

    public GameObject SpawnEnemy()
    {
        GameObject enemy;

        if (pooledEnemies.Count > 0)
        {
            enemy = pooledEnemies.Dequeue();
        }
        else
        {
            enemy = Instantiate(_enemyPrefab, _enemyContainer); // CHANGED: Parent to container
        }

        enemy.transform.position = _startPoint.position;
        enemy.SetActive(true);
        activeEnemyCount++;
        return enemy;
    }

    public void ReturnEnemyToPool(GameObject enemy)
    {
        enemy.SetActive(false);
        pooledEnemies.Enqueue(enemy);
        activeEnemyCount--;
    }

    public int GetActiveEnemyCount() => activeEnemyCount;
}