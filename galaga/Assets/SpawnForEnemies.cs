using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnForEnemies : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] List<Transform> enemySpawnPos;
    [SerializeField] float SpawnDelay;

    [SerializeField] int enemyWaveSize;

    private void Start()
    {

        StartCoroutine(SpawnEnemy());
    }

    IEnumerator SpawnEnemy()
    {

        if (enemyWaveSize !< 1)
        {
            SpawnEnemy(enemyPrefab, enemySpawnPos[Random.Range(0, enemySpawnPos.Count)].position);
            enemyWaveSize -= 1;
            yield return new WaitForSeconds(SpawnDelay);
            StartCoroutine(SpawnEnemy());
        }
    }


    public void SpawnEnemy(GameObject EnemyType, Vector2 EnemySpawnPos)
    {
        Instantiate(EnemyType, EnemySpawnPos, Quaternion.identity);
    }
}
