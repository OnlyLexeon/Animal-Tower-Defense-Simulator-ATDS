using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;

    public Transform[] startPoint;
    public Transform jetpackLastPoint;
    public Transform[] path;

    public AudioClip upgradeSound;

    public int currency;
    public int maxHealth = 100;
    public int health;
    public int maxShield = 200;
    public int shield;

    //give bonus for skipped
    public bool skipped;

    [Header ("Manual")]
    [SerializeField] public int towerLimit;
    [SerializeField] public bool level; //for tower limit
    [SerializeField] public bool demo;

    [Header ("Auto Stats")]
    public int towerAmount;
    private int baseTowerLimitUpgradePrice;
    private int multTowerLimitUpgradePrice;
    public int towerLimitLevel;

    public int kills;
    public float currentTime;

    //accumulation (capybara fix)
    private int healthToIncrease = 0;
    private int shieldToIncrease = 0;
    private bool isAccumulating = false;

    private void Awake()
    {
        main = this;
    }

    //start with money
    private void Start()
    {
        currency = 400;
        health = maxHealth;
        shield = 0;

        towerAmount = 0;
        towerLimitLevel = 1;
        baseTowerLimitUpgradePrice = 75;
        multTowerLimitUpgradePrice = 75;
        kills = 0;
        currentTime = 0;
}

    private void Update()
    {
        if (Time.timeScale != 0) currentTime += Time.unscaledDeltaTime;
    }

    public int UpgradeTowerLimitCost()
    {
        return Mathf.RoundToInt(baseTowerLimitUpgradePrice + multTowerLimitUpgradePrice * (towerLimitLevel - 1));
    }

    //upgrading tower limit
    public void UpgradeTowerLimit()
    {
        int towerLimitUpgradePrice = UpgradeTowerLimitCost();

        //no money? return lmao
        if (currency < towerLimitUpgradePrice)
        {
            Announcer.main.Announce("Not Enough Nuts!");
            return;
        }
        

        //minus currency
        SpendCurrency(towerLimitUpgradePrice);

        //play sound
        SoundManager.Instance.PlaySound(upgradeSound);

        //upgrade
        towerLimitLevel++;
        towerLimit += 2;
    }

    //pass in "amount", currency will + amount
    public void IncreaseCurrency(int amount)
    {
        Stats.nuts.Invoke();
        currency += amount;
    }

    public void PerWaveCurrency(int amount)
    {
        int enemiesAlive = 0;
        Stats.nuts.Invoke();

        if (skipped == true) 
        {
            if (TryGetComponent<LevelSpawner>(out LevelSpawner spawnerScript))
            {
                enemiesAlive = LevelSpawner.enemiesAlive;
            }
            else 
            {
                enemiesAlive = EnemySpawner.enemiesAlive;
            }

            currency += amount + enemiesAlive;
            Announcer.main.Wave("+" + amount.ToString() + "\n+" + enemiesAlive.ToString() + " Skip Bonus");
            skipped = false;
        }
        else
        {
            currency += amount;
            Announcer.main.Wave("+" + amount.ToString() + " Nuts");
        }

    }

    public void TakeDamage(int amount)
    {
        if (shield > 0)
        {
            shield -= amount;
        }
        else
        {
            health -= amount;
        }

        if (shield <= 0)
        {
            shield = 0;
        }
    }

    //pass in "amount", dont let buy tower if not enough money
    public bool SpendCurrency(int amount)
    {
        if (amount <= currency)
        {
            //buy item
            currency -= amount;
            return true;
        }
        else
        {
            //no buy item
            return false;
        }
    }

    public void IncreaseHealth(int _health, int _shield)
    {
        healthToIncrease += _health;
        shieldToIncrease += _shield;

        if (!isAccumulating) StartCoroutine(AccumulateHealth());
    }

    private IEnumerator AccumulateHealth()
    {
        isAccumulating = true;
        yield return new WaitForSeconds(1);

        IncreasingHealth();
    }

    private void IncreasingHealth()
    {
        //normal
        health += healthToIncrease;
        Announcer.main.Regen("+" + healthToIncrease + " HP");

        //shield overflow
        if (health >= 100)
        {
            health = 100;
            shield += shieldToIncrease;

            if (shieldToIncrease != 0) Announcer.main.Regen("+" + shieldToIncrease + " Shield");
        }

        if (shield >= maxShield)
        {
            shield = 200;
        }

        //reset for accumulation
        healthToIncrease = 0;
        shieldToIncrease = 0;
        isAccumulating = false;
    }

    public void DecreaseHealth(int damage)
    {
        int total = health + shield;
        total -= damage;

        if (total >= 100)
        {
            shield = total - 100;
            health = total - shield;
        }
    }
}
