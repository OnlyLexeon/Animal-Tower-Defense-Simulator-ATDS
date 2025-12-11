using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summoner : MonoBehaviour
{
    public EnemySpawner enemySpawner;
    public GameObject mysteryBugFix; //mysteries dont usually spawn on levels, and have no fixed prefabs, leave empty for non-mysteries

    private void Start()
    {
        if (EnemySpawner.main != null)
        {
            enemySpawner = EnemySpawner.main;
        }
    }

    public void Spawn(GameObject[] enemy, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject summoned;

            if (enemySpawner != null && enemy.Length == 0) //if enemy is null, spawn based on enemyspawner
            {
                summoned = Instantiate(enemySpawner.enemyPrefabs[Random.Range(0, enemySpawner.enemyIndex)], transform.position, Quaternion.identity);
            }
            else if (enemySpawner == null && enemy.Length == 0) //not an endless
            {
                summoned = Instantiate(mysteryBugFix, transform.position, Quaternion.identity);
            }
            else //spawn selected
            {
                summoned = Instantiate(enemy[Random.Range(0, enemy.Length - 1)], transform.position, Quaternion.identity);
            }

            EnemyMovement em = summoned.GetComponent<EnemyMovement>();
            em.target = gameObject.GetComponent<EnemyMovement>().target;
            em.pathIndex = gameObject.GetComponent<EnemyMovement>().pathIndex;

            EnemyHealth eh = summoned.GetComponent<EnemyHealth>();
            eh.minusEnemiesAlive = false;
        }
    }
}


