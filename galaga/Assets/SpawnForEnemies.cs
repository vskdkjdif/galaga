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


        if(enemyWaveSize !< 1)
        {
            Instantiate(enemyPrefab, enemySpawnPos[Random.Range(0, enemySpawnPos.Count)].position, Quaternion.identity);
            enemyWaveSize -= 1;
            yield return new WaitForSeconds(SpawnDelay);
            StartCoroutine(SpawnEnemy());
        }
    }
}
