using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LevelSpawner : MonoBehaviour
{
    public static LevelSpawner main;

    [SerializeField] Waves[] waving;

    //multiple enemies
    [Header("References ")]
    [SerializeField] private GameObject pathArrows;
    [SerializeField] private GameObject NextWaveButton;
    [SerializeField] private GameObject StartWaveButton;
    [SerializeField] private GameObject victory;

    [Header("Wave Manager (Manual)")]
    [SerializeField] public int finalWave;
    [SerializeField] public float enemiesPerSecond;
    [SerializeField] public int moneyPerWave;
    [SerializeField] public int moneyToEarnLimit;

    [Header("Per Wave (Auto)")]
    [SerializeField] public int currencyToEarn;
    [SerializeField] public int numberOfEnemies;

    //enemy death
    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    public static int currentWave;
    private float timeSinceLastSpawn;
    public static int enemiesAlive;
    public static int enemiesLeftToSpawn;
    private bool isSpawning = false;
    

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
        currencyToEarn = 0;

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
            enemiesLeftToSpawn--;
            enemiesAlive++;
            timeSinceLastSpawn = 0f;
        }

        if (enemiesLeftToSpawn == 0 && currentWave < finalWave)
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

        //trigger UI animation in Stats
        Stats.enemy.Invoke();

        isSpawning = true;
        enemiesLeftToSpawn = EnemiesPerWave();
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

        //if currentwave = final wave, win
        if (currentWave == finalWave + 1 && LevelManager.main.health >= 0)
        {
            victory.SetActive(true);
            VictoryScreen.main.CallVictory();
        }

        //capybara
        Capybara.newWave.Invoke();
        //dialogue
        DialogueManager.newWave.Invoke();

        //give player money every wave
        currencyToEarn = moneyPerWave * (currentWave - 1);
        if (currencyToEarn > moneyToEarnLimit) currencyToEarn = moneyToEarnLimit;
        LevelManager.main.PerWaveCurrency(currencyToEarn);

        StartCoroutine(StartWave());
    }

    //enemy spawn
    //WAVE DESIGN HERE
    private void SpawnEnemy()
    {
        for (int i = 0; i < waving[currentWave - 1].enemyList.Length; i++)
        {
            if (waving[currentWave - 1].enemyList[i].amount > 0)
            {
                waving[currentWave - 1].enemyList[i].amount -= 1;
                GameObject prefabToSpawn = waving[currentWave - 1].enemyList[i].enemyPrefab;
                Instantiate(prefabToSpawn, LevelManager.main.startPoint[Random.Range(0, LevelManager.main.startPoint.Length)].position, Quaternion.identity);
                break;
            }
        }
    }

    //enemy to spawn math
    private int EnemiesPerWave()
    {
        int allEnemies = 0;
        for (int i = 0; i < waving[currentWave - 1].enemyList.Length; i++)
        {
            allEnemies += waving[currentWave - 1].enemyList[i].amount;
        }
        return allEnemies;
    }
}

[System.Serializable]
public struct Waves
{
    [SerializeField] public Enemies[] enemyList;
}

[System.Serializable]
public struct Enemies
{
    [SerializeField] public GameObject enemyPrefab;
    [SerializeField] public int amount;
}
