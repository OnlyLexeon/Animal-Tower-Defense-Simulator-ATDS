using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MechaBoss : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioClip missileShoot;
    [SerializeField] private LayerMask towerMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;

    [SerializeField] private AudioClip repairSound;
    [SerializeField] private Animator repairAnim;

    [SerializeField] private AudioClip EMPSound;
    [SerializeField] private Stunner stunner;

    [SerializeField] private AudioClip[] BossSongs;

    [Header("Attributes")]
    [SerializeField] private EnemyHealth bossHealth;
    [SerializeField] private int baseHealth;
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
        

        //get base health
        baseHealth = bossHealth.hitPoints;

        StartCoroutine(AbilityCooldown());
    }

    private IEnumerator AbilityCooldown()
    {
        timeBetweenAbility = UnityEngine.Random.Range(7.5f, 12.5f);

        yield return new WaitForSeconds(timeBetweenAbility);

        int abilityToUse = Random.Range(1,4); //between 1-3
        if (abilityToUse == 1 )
        {
            StartCoroutine(Missiles());
        }
        if (abilityToUse == 2)
        {
            Repair();
        }
        if (abilityToUse == 3)
        {
            EMP();
        }

        StartCoroutine(AbilityCooldown());
    }

    private IEnumerator Missiles()
    {
        int missileAmount;
        missileAmount = Random.Range(3,5);

        for (int i = 0; i < missileAmount; i++) 
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, towerMask);

            //target is a random tower within range
            target = hits[Random.Range(0, hits.Length)].transform;

            ShootMissile();

            yield return new WaitForSeconds(2f);
        }
    }

    private void ShootMissile()
    {
        //bulletObj starts from firing position, towards target
        GameObject bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        MechaBossRocket bulletScript = bulletObj.GetComponent<MechaBossRocket>();
        bulletScript.SetTarget(target);

        SoundManager.Instance.PlaySound(missileShoot);
    }

    private void Repair()
    {
        SoundManager.Instance.PlaySound(repairSound);
        repairAnim.SetTrigger("Repair");
        bossHealth.hitPoints += Mathf.RoundToInt(baseHealth * (10f/100));

        if (bossHealth.hitPoints >= baseHealth) bossHealth.hitPoints = baseHealth;
    }
    private void EMP()
    {
        SoundManager.Instance.PlaySound(EMPSound);

        stunner.Stun();
    }

}
