using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wave : MonoBehaviour
{
    public static Wave instance;

    [SerializeField] private GameObject[] enemyPrefabs;

    public void SpawnEnemy()
    {
        GameObject prefabToSpawn;

        prefabToSpawn = enemyPrefabs[0];

        Instantiate(prefabToSpawn, LevelManager.main.startPoint[Random.Range(0, LevelManager.main.startPoint.Length)].position, Quaternion.identity);
    }
}
