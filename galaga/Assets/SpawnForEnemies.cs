using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnForEnemies : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] List<Transform> enemySpawnPos;
    [SerializeField] float SpawnDelay;

    private void Start()
    {

        StartCoroutine(SpawnEnemy());
    }

    IEnumerator SpawnEnemy()
    {

        yield return new WaitForSeconds(SpawnDelay);

        Instantiate(enemyPrefab, enemySpawnPos[Random.Range(0, enemySpawnPos.Count)].position, Quaternion.identity);
        StartCoroutine(SpawnEnemy());
    }
}
