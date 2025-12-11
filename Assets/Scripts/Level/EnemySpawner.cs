using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner main;

    //multiple enemies
    [Header("References ")]
    [SerializeField] public GameObject[] enemyPrefabs;
    [SerializeField] private GameObject[] bosses;
    [SerializeField] private GameObject pathArrows;
    [SerializeField] private GameObject NextWaveButton;
    [SerializeField] private GameObject StartWaveButton;
    [SerializeField] private Animator anim;

    //manual
    [Header("Manual Settings")]
    [SerializeField] private int maxCurrencyToEarn;
    [SerializeField] private int moneyPerWave;

    //attributes
    [Header("Attributes")]
    [SerializeField] private int baseEnemies;
    [SerializeField] private float enemiesPerSecond;
    [SerializeField] private float difficultyScale;

    [Header("Per Wave")]
    [SerializeField] private int currencyToEarn;
    [SerializeField] private float difficultyIncrement;
    [SerializeField] private float enemiesPerSecondIncrement;

    [Header("Arcade Mode")]
    [SerializeField] private bool isArcade;
    [SerializeField] private GameObject[] prompt;

    //enemy death
    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    public static int currentWave;
    private float timeSinceLastSpawn;
    public static int enemiesAlive;
    public static int enemiesLeftToSpawn;
    private bool isSpawning = false;
    private int numberOfEnemies;

    //for spawnEnemy() calculations
    public int enemyIndex = 1;

    //everytime enemy is destroyed, call funcs:
    private void Awake()
    {
        onEnemyDestroy.AddListener(EnemyDestroyed);
    }

    //start wave
    private void Start()
    {
        main = this;

        //reset stats in case player resets
        baseEnemies = 2;
        enemiesPerSecond = 0.4f;
        difficultyScale = 0.2f;

        currencyToEarn = 0;
        difficultyIncrement = 0.012f;
        enemiesPerSecondIncrement = 1.03f;

        currentWave = 1;
        enemiesAlive = 0;
        enemiesLeftToSpawn = 0;
        isSpawning = false;
        numberOfEnemies = 0;

        

        StartWaveButton.SetActive(true);
        StartCoroutine(EnemyPathArrows());
    }



    //enemy spawn*er*
    private void Update()
    {
        //if not spawning, nothing's running in this func
        if (!isSpawning) return;

        timeSinceLastSpawn += Time.deltaTime;

        //once every once amount of time, spawn
        if (timeSinceLastSpawn >= (1f / enemiesPerSecond) && enemiesLeftToSpawn > 0)
        {
            SpawnEnemy();
        }

        if (enemiesLeftToSpawn == 0)
        {
            ShowSkipWaveButton();
        }
        else
        {
            HideSkipWaveButton();
        }

        //if no more enemies to spawn and all enemies dead, call endwave()
        if (enemiesAlive == 0 && enemiesLeftToSpawn == 0)
        {
            EndWave();
            HideSkipWaveButton();
        }
    }

    public void ShowSkipWaveButton()
    {
        //if auto skip is false, show next wave
        if (AutoSkip.instance != null && AutoSkip.instance.autoSkip)
        {
            HideSkipWaveButton();
            //tells levelmanager that it was skipped
            LevelManager.main.skipped = true;
            EndWave();
        }
        else
        {
            NextWaveButton.SetActive(true);
        }
    }
    public void HideSkipWaveButton()
    {
        NextWaveButton.SetActive(false);
    }

    //decreases value of enemies alive
    private void EnemyDestroyed()
    {
        enemiesAlive--;
    }

    public void CallStartWave()
    {
        StartCoroutine(StartWave());
    }

    //wave start
    public IEnumerator StartWave()
    {
        Timer.instance.StartTimer();
        yield return new WaitForSeconds(5);

        //calculations for SpawnEnemy()
        if (currentWave % 3 == 0) enemyIndex++;

        //trigger UI animation in Stats
        Stats.enemy.Invoke();

        isSpawning = true;
        enemiesLeftToSpawn = EnemiesPerWave();

        //BOSS
        if (currentWave%50 == 0)
        {
            SpawnBoss();
        }

        //Check Max Endless
        int maxEndlessWave = PlayerPrefs.GetInt("MaxEndlessWave");
        if (currentWave > maxEndlessWave)
        {
            PlayerPrefs.SetInt("MaxEndlessWave", currentWave);
            if (QuestsData.instance != null) QuestsData.instance.SetQuestProgress(Quest.QuestType.MaxEndless, currentWave);
        }
    }

    private IEnumerator EnemyPathArrows()
    {
        SpawnPathArrows();
        yield return new WaitForSeconds(2);

        if (isSpawning == false) StartCoroutine(EnemyPathArrows());
    }

    private void SpawnPathArrows()
    {
        Instantiate(pathArrows, LevelManager.main.startPoint[0].position, Quaternion.identity);
        Instantiate(pathArrows, LevelManager.main.startPoint[LevelManager.main.startPoint.Length - 1].position, Quaternion.identity);
    }

    //end wave
    public void EndWave()
    {
        isSpawning = false;
        timeSinceLastSpawn = 0f;
        currentWave++;

        //limits enemies per wave
        if (enemiesPerSecond <= 3f)
        {
            //make enemies spawn faster every wave
            enemiesPerSecond *= enemiesPerSecondIncrement;
        }
        else
        {
            enemiesPerSecond = 3f;
        }

        //capybara
        Capybara.newWave.Invoke();

        //give player money every wave
        currencyToEarn = moneyPerWave * (currentWave - 1);
        if (currencyToEarn > maxCurrencyToEarn) currencyToEarn = maxCurrencyToEarn;
        LevelManager.main.PerWaveCurrency(currencyToEarn);

        //up the difficulty scale per wave
        difficultyScale += difficultyIncrement;

        StartCoroutine(StartWave());
    }

    private void SpawnBoss()
    {
        enemiesAlive++;

        GameObject bossToSpawn;

        bossToSpawn = bosses[Random.Range(0,bosses.Length)];

        Instantiate(bossToSpawn, LevelManager.main.startPoint[Random.Range(0, LevelManager.main.startPoint.Length)].position, Quaternion.identity);
    }

    //enemy spawn
    //WAVE DESIGN HERE
    private void SpawnEnemy()
    {
        enemiesLeftToSpawn--;
        enemiesAlive++;
        timeSinceLastSpawn = 0f;

        GameObject prefabToSpawn;

        prefabToSpawn = enemyPrefabs[Random.Range(0, enemyIndex)];

        Instantiate(prefabToSpawn, LevelManager.main.startPoint[Random.Range(0, LevelManager.main.startPoint.Length)].position, Quaternion.identity);

        ////ENEMIES
        ////waves 1-4
        //if (currentWave <= 4)
        //{
        //    prefabToSpawn = enemyPrefabs[0];
        //}
        ////waves 5-8
        //else if (currentWave > 4 && currentWave <= 8)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 9-12
        //else if (currentWave > 8 && currentWave <= 12)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.34)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.68)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 13-16
        //else if (currentWave > 12 && currentWave <= 16)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.25)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.75)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 17-20
        //else if (currentWave > 16 && currentWave <= 20)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.2)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.4)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.6)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.8)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 21-24
        //else if (currentWave > 20 && currentWave <= 24)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.17)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.34)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.51)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.68)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.85)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 25-28
        //else if (currentWave > 24 && currentWave <= 28)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.14)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.28)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.42)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.56)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.7)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.84)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];            
        //    }
        //}
        ////waves 29-32
        //else if (currentWave > 28 && currentWave <= 32)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.125)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.25)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.375)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.625)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.75)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.875)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 33-36
        //else if (currentWave > 32 && currentWave <= 36)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.11)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.22)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.33)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.44)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.55)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.66)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.77)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.88)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];

        //    }
        //}
        ////waves 37-40
        //else if (currentWave > 36 && currentWave <= 40)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.1)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.2)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.3)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.4)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.6)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.7)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.8)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.9)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 41-44
        //else if (currentWave > 40 && currentWave <= 44)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.09)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.18)
        //    {
        //         prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.27)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.36)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.45)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.54)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.63)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.72)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.81)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.91)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 45-48
        //else if (currentWave > 44 && currentWave <= 48)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.08)
        //    {
        //        prefabToSpawn = enemyPrefabs[11];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.17)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.25)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.33)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.42)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.58)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.67)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.75)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.83)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.92)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 49-52
        //else if (currentWave > 48 && currentWave <= 52)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.07)
        //    {
        //        prefabToSpawn = enemyPrefabs[12];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.15)
        //    {
        //        prefabToSpawn = enemyPrefabs[11];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.23)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.3)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.38)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.46)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.54)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.62)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.69)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.77)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.85)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.92)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 53-56
        //else if (currentWave > 52 && currentWave <= 56)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.07)
        //    {
        //        prefabToSpawn = enemyPrefabs[13];  
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.14)
        //    {
        //        prefabToSpawn = enemyPrefabs[12];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.21)
        //    {
        //        prefabToSpawn = enemyPrefabs[11];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.29)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.36)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];  
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.43)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.57)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.64)
        //    {
        //        prefabToSpawn = enemyPrefabs[5]; 
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.71)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.78)
        //    {
        //       prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.85)
        //    {
        //       prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.92)
        //    {
        //       prefabToSpawn = enemyPrefabs[1];  
        //    }
        //    else
        //    {
        //       prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 57-60
        //else if (currentWave > 56 && currentWave <= 60)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.06)
        //    {
        //        prefabToSpawn = enemyPrefabs[14];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.13)
        //    {
        //        prefabToSpawn = enemyPrefabs[13];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.2)
        //    {
        //        prefabToSpawn = enemyPrefabs[12];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.26)
        //    {
        //        prefabToSpawn = enemyPrefabs[11];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.33)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.4)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.46)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.53)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.6)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.66)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.73)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.8)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.86)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.93)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
        ////waves 61-64
        //else //(currentWave > 60 && currentWave <= 64)
        //{
        //    if (enemiesLeftToSpawn <= numberOfEnemies * 0.06)
        //    {
        //        prefabToSpawn = enemyPrefabs[15];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.12)
        //    {
        //        prefabToSpawn = enemyPrefabs[14];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.18)
        //    {
        //        prefabToSpawn = enemyPrefabs[13];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.25)
        //    {
        //        prefabToSpawn = enemyPrefabs[12];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.31)
        //    {
        //        prefabToSpawn = enemyPrefabs[11];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.37)
        //    {
        //        prefabToSpawn = enemyPrefabs[10];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.43)
        //    {
        //        prefabToSpawn = enemyPrefabs[9];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.5)
        //    {
        //        prefabToSpawn = enemyPrefabs[8];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.56)
        //    {
        //        prefabToSpawn = enemyPrefabs[7];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.62)
        //    {
        //        prefabToSpawn = enemyPrefabs[6];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.68)
        //    {
        //        prefabToSpawn = enemyPrefabs[5];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.75)
        //    {
        //        prefabToSpawn = enemyPrefabs[4];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.81)
        //    {
        //        prefabToSpawn = enemyPrefabs[3];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.87)
        //    {
        //        prefabToSpawn = enemyPrefabs[2];
        //    }
        //    else if (enemiesLeftToSpawn <= numberOfEnemies * 0.94)
        //    {
        //        prefabToSpawn = enemyPrefabs[1];
        //    }
        //    else
        //    {
        //        prefabToSpawn = enemyPrefabs[0];
        //    }
        //}
    }

    //enemy to spawn math
    private int EnemiesPerWave()
    {
        // number = (base * wave) + (wave * scale)
        numberOfEnemies = Mathf.RoundToInt( (baseEnemies * currentWave) + (currentWave * (1 + difficultyScale)) );

        return numberOfEnemies;
    }
}