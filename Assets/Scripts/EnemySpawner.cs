using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject _enemyPrefab;
    //[SerializeField] Transform _enemySpawnPoint;

    public Transform[] spawnPoints;
    [SerializeField] int _maxEnemies;

    int _enemiesNumber = 0;

    private void Update()
    {
        if (_enemiesNumber < _maxEnemies)
        {
            SpawnEnemy();
            _enemiesNumber++;
        }            
    }

    private void SpawnEnemy()
    {
        //Quaternion rotation = Quaternion.Euler(0, 0, 0);
        //Instantiate(_enemyPrefab, _enemySpawnPoint.position, Quaternion.identity);

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform randomSpawnPoint = spawnPoints[randomIndex];
        Vector3 spawnPosition = randomSpawnPoint.position;
        Quaternion spawnRotation = randomSpawnPoint.rotation;

        Instantiate(_enemyPrefab, spawnPosition, spawnRotation);
    }
}
