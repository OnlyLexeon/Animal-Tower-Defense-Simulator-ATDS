using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Slider healthSlider;
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip clip;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Attributes")]
    [SerializeField] public bool isBoss;
    [SerializeField] public bool dropNuts = true;
    [SerializeField] public int hitPoints; //if isBoss = true, hitpoints is used as base
    [SerializeField] public int defense;
    [SerializeField] public GameObject defenseIcon;
    [SerializeField] public Animator DefenseAnim;
    [SerializeField] public bool minusEnemiesAlive = true;
    //money obtained from killing an enemy
    private int currencyWorth;
    private int baseHealth;

    [Header("Stunners T/F")]
    [SerializeField] private Stunner stunner;
    [SerializeField] private bool StunOnDeath;
    [SerializeField] private bool PeriodStun;
    [SerializeField] private float stunsPerSecond;
    private float timeUntilFire;

    [Header("Summoner T/F")]
    [SerializeField] private Summoner summoner;
    [SerializeField] private bool SpawnOnDeath;
    [SerializeField] private GameObject[] EnemyToSpawn;
    [SerializeField] private int count;

    [Header("Debuffs")]
    public bool burn;
    public GameObject burnMark;
    public bool undead;
    public bool frozen;

    //skeleton
    public int skeletonTime;
    public int skeletonHealth;
    public GameObject skeletonPrefab;
    public GameObject undeadMark;

    private bool isDestroyed = false;

    //update health
    private void Awake()
    {
        //if scaleHPWithWave is true,
        if (isBoss)
        {
            if (LevelSpawner.main != null)
            {
                hitPoints = hitPoints/2 * LevelSpawner.currentWave; 
            }
            if (EnemySpawner.main != null)
            {
                hitPoints = hitPoints * EnemySpawner.currentWave;
            }
        }

        //period stunners have offset
        stunsPerSecond = UnityEngine.Random.Range(stunsPerSecond - 0.1f, stunsPerSecond + 0.1f);

        //enemy health slider
        healthSlider.maxValue = hitPoints;

        //currency
        currencyWorth = hitPoints / 4;
        if (currencyWorth >= 15) currencyWorth = 15;

        //base health
        baseHealth = hitPoints;
    }

    private void FixedUpdate()
    {
        //if enemy gets defensed, show icon
        if (defense >= 0 && defenseIcon != null)
        {
            defenseIcon.SetActive(true);
        }

        //stunner periodically
        if (PeriodStun) 
        {
            timeUntilFire += Time.deltaTime;
            if (timeUntilFire >= 1f / stunsPerSecond)
            {
                stunner.Stun();
                timeUntilFire = 0f;
            } 
        }
        
    }

    private void OnGUI()
    {
        healthSlider.value = hitPoints;

        float t = Time.deltaTime / 1f;
        healthSlider.value = Mathf.Lerp(healthSlider.value, hitPoints, t);
    }

    public void TakeDamage(int Damage)
    {
        int totalDMG = Damage - defense;
        //if damage is 0, dont bother
        if (totalDMG > 0) hitPoints -= totalDMG;

        //if defense is higher than damage, trigger animation
        if (defense >= Damage) DefenseAnim.SetTrigger("Shielded");

        //KILLED
        if (hitPoints <= 0 && !isDestroyed)
        {
            Killed();
        }
    }

    public void Killed()
    {
        if (isBoss)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        if (minusEnemiesAlive)
        { 
            //either enemyspawner or levelspawner (meh)
            EnemySpawner.onEnemyDestroy.Invoke();
            LevelSpawner.onEnemyDestroy.Invoke();
        }
        if (dropNuts)
        {
            //get currency if enemy dies
            LevelManager.main.IncreaseCurrency(currencyWorth);
        }
        
        //spawner/summoner
        if (SpawnOnDeath && summoner != null)
        {
            summoner.Spawn(EnemyToSpawn, count);
        }

        if (StunOnDeath)
        {
            stunner.Stun();
        }

        //playing death sound
        AudioClip clip = sounds[UnityEngine.Random.Range(0, sounds.Length)];
        SoundManager.Instance.PlaySound(clip);

        LevelManager.main.kills++;

        //if enemy dies while having "undead" mark, chance to spawn skeleton
        if (undead == true) SpawnSkeleton();

        //+kills for quests
        if (QuestsData.instance != null) QuestsData.instance.UpdateQuestProgress(Quest.QuestType.Kill, 1);

        isDestroyed = true;
        Destroy(gameObject);
    }

    public void Burning(int times, int bulletDamage)
    {
        StartCoroutine(BurnDamage(times, bulletDamage));
    }

    public IEnumerator BurnDamage(int times, int bulletDamage)
    {
        burn = true;
        burnMark.SetActive(true);
        Color normalColor = gameObject.GetComponent<SpriteRenderer>().color;
        
        //get Sprite
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = gameObject.GetComponentInChildren<SpriteRenderer>();

        spriteRenderer.color = Color.red;
        for (int i = 0; i < times; i++)
        {
            yield return new WaitForSeconds(1);
            TakeDamage(bulletDamage);

            SoundManager.Instance.PlaySoundPitched(clip);
        }
        gameObject.GetComponent<SpriteRenderer>().color = normalColor;
        burn = false;
        burnMark.SetActive(false);
    }

    public void UndeadMark(int _skeletonTime, int _skeletonHealth)
    {
        undead = true;
        undeadMark.SetActive(true);
        if (skeletonTime < _skeletonTime) skeletonTime = _skeletonTime;
        if (skeletonHealth < _skeletonHealth) skeletonHealth = _skeletonHealth;
    }

    public void SpawnSkeleton()
    {
        GameObject skeletonObj = Instantiate(skeletonPrefab, transform.position, Quaternion.identity);
        Skeleton skeletonScript = skeletonObj.GetComponent<Skeleton>();
        skeletonScript.skeletonHP = skeletonHealth;
        skeletonScript.skeletonTime = skeletonTime;
    }
}
