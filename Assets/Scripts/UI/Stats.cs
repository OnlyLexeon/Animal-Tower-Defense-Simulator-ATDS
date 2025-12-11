using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class Stats : MonoBehaviour
{
    [Header("References")]
    //gui
    [SerializeField] TextMeshProUGUI currencyUI;
    [SerializeField] TextMeshProUGUI currentWave;
    [SerializeField] TextMeshProUGUI enemiesLeft;
    [SerializeField] TextMeshProUGUI playerHealth;

    //player health
    [SerializeField] Slider healthSlider;
    [SerializeField] Slider shieldSlider;

    //for display enemies left
    private int enemies;

    //anim for nuts and enemyamount
    public Animator Nuts;
    public Animator Enemies;

    //decide whether it is endlessspawner or levelspawner
    [Header("Auto Find LevelManager")]
    public GameObject levelmanager;
    public EnemySpawner spawnerEndless;
    public LevelSpawner spawnerLevel;

    public static UnityEvent nuts = new UnityEvent();
    public static UnityEvent enemy = new UnityEvent();

    //at start, display health
    private void Start()
    {
        //listeners for change in Nuts and Enemies
        nuts.AddListener(WoahNuts);
        enemy.AddListener(WoahEnemy);

        //hp
        healthSlider.maxValue = LevelManager.main.maxHealth;
        shieldSlider.maxValue = LevelManager.main.maxShield;

        spawnerEndless = levelmanager.GetComponent<EnemySpawner>();
        spawnerLevel = levelmanager.GetComponent<LevelSpawner>();
    }
    //update health
    private void OnGUI()
    {
        healthSlider.value = LevelManager.main.health;
        shieldSlider.value = LevelManager.main.shield;

        float t = Time.deltaTime / 1f;
        healthSlider.value = Mathf.Lerp(healthSlider.value, LevelManager.main.health, t);
        shieldSlider.value = Mathf.Lerp(shieldSlider.value, LevelManager.main.shield, t);
    }

    private void Update()
    {
        //this upadtess currency
        currencyUI.text = LevelManager.main.currency.ToString();

        //display correct stats from correct script
        if (spawnerLevel != null)
        {
            //this updates current wave
            currentWave.text = "Wave: " + LevelSpawner.currentWave.ToString() + "/" + LevelSpawner.main.finalWave.ToString();

            //this updates enemies left to spawn
            enemies = LevelSpawner.enemiesLeftToSpawn + LevelSpawner.enemiesAlive;
            enemiesLeft.text = enemies.ToString();
        }
        if (spawnerEndless != null)
        {
            //this updates current wave
            currentWave.text = "Wave: " + EnemySpawner.currentWave.ToString();

            //this updates enemies left to spawn
            enemies = EnemySpawner.enemiesLeftToSpawn + EnemySpawner.enemiesAlive;
            enemiesLeft.text = enemies.ToString();
        }

        //this updates player health
        //if has shield, display higher
        playerHealth.text = (LevelManager.main.health + LevelManager.main.shield).ToString();
    }

    private void WoahNuts()
    {
        Nuts.SetTrigger("Woah");
    }

    private void WoahEnemy()
    {
        Enemies.SetTrigger("Woah");
    }
}
