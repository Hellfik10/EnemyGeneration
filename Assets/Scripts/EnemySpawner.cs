using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _prefab;

    [SerializeField] private List<Transform> _spawnPoints = new List<Transform>();

    [SerializeField] private int _poolCapacity;
    [SerializeField] private int _poolMaxSize;

    [SerializeField] private float _repeatRate = 3;

    private ObjectPool<Enemy> _pool;
    private Vector3 _defaultDirection = Vector3.right;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: () => Create(),
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => obj.gameObject.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    private void Start()
    {
        StartCoroutine(GetEnemy());
    }

    private IEnumerator GetEnemy()
    {
        WaitForSeconds waitForSeconds = new WaitForSeconds(_repeatRate);

        while(enabled)
        {
            Enemy enemy = _pool.Get();
            enemy.Init(_defaultDirection);
            enemy.transform.position = GetRandomSpawnPoint();

            yield return waitForSeconds;
        }
    }

    private Enemy Create()
    {
        Enemy enemy = Instantiate(_prefab);

        return enemy;
    }

    private void ActionOnGet(Enemy enemy)
    {
        enemy.gameObject.SetActive(true);
    }

    private void Destroy(Enemy enemy)
    {
        Destroy(enemy.gameObject);
    }

    private Vector3 GetRandomSpawnPoint()
    {
        return _spawnPoints[Random.Range(0, _spawnPoints.Count)].position;
    }
}
