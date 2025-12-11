using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MafiaBoss : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioClip bulletShoot;
    [SerializeField] private LayerMask towerMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;
    [SerializeField] private GameObject mafiaGuards;
    [SerializeField] private GameObject mafiaCrooks;

    [SerializeField] private AudioClip[] BossSongs;

    [Header("Attributes")]
    [SerializeField] private float targetRange;

    private float timeBetweenAbility;
    private Transform target;

    private void Awake()
    {
        //Sound
        AudioClip clip = BossSongs[Random.Range(0, BossSongs.Length)];
        SoundManager.Instance.BossSong(clip);

        //cutscene: timescale = 1 normal
        Time.timeScale = 1;

        CameraMovement.main.BossEntrance(transform);

        StartCoroutine(AbilityCooldown());
        StartCoroutine(SpawnCrooks());
    }

    private IEnumerator AbilityCooldown()
    {
        timeBetweenAbility = UnityEngine.Random.Range(5f, 10f);

        yield return new WaitForSeconds(timeBetweenAbility);

        int abilityToUse = Random.Range(1,3); //between 1-3
        if (abilityToUse == 1)
        {
            StartCoroutine(SpawnGuards());
        }
        else if (abilityToUse == 2) 
        {
            StartCoroutine(OpenFire());
        }

        StartCoroutine(AbilityCooldown());
    }

    private IEnumerator SpawnGuards()
    {
        for (int i = 0; i < 4; i++)
        {
            //makes sure guards go the right way
            GameObject guard = Instantiate(mafiaGuards, transform.position, Quaternion.identity);
            EnemyMovement guardMovement = guard.GetComponent<EnemyMovement>();
            guardMovement.target = gameObject.GetComponent<EnemyMovement>().target;
            guardMovement.pathIndex = gameObject.GetComponent<EnemyMovement>().pathIndex;

            yield return new WaitForSeconds(1f);
        }
        
    }

    private IEnumerator SpawnCrooks()
    {
        Instantiate(mafiaCrooks, LevelManager.main.startPoint[Random.Range(0, LevelManager.main.startPoint.Length)].position, Quaternion.identity);

        yield return new WaitForSeconds(2f);

        StartCoroutine(SpawnCrooks());
    }

    private IEnumerator OpenFire()
    {
        int bulletNum;
        bulletNum = Random.Range(16,33);

        SoundManager.Instance.PlaySound(bulletShoot);

        for (int i = 0; i < bulletNum; i++)
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, towerMask);

            //target is a random tower within range
            target = hits[Random.Range(0, hits.Length)].transform;

            ShootBullet(target);

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void ShootBullet(Transform _target)
    {
        //bulletObj starts from firing position, towards target
        GameObject bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        MafiaBossBullet bulletScript = bulletObj.GetComponent<MafiaBossBullet>();
        bulletScript.SetTarget(_target);
    }

}
