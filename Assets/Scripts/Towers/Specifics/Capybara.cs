using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class Capybara : MonoBehaviour

{
    [Header("References")]
    //for hits
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private SpriteRenderer sr;
    //ui stuff
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] TextMeshProUGUI upgradePriceUI;
    [SerializeField] private Button sellButton;
    [SerializeField] TextMeshProUGUI sellPriceUI;
    [SerializeField] TextMeshProUGUI upgradeHeal;
    [SerializeField] TextMeshProUGUI upgradeShield;

    [SerializeField] TextMeshProUGUI nextHeal;
    [SerializeField] TextMeshProUGUI nextShield;
    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip upgradeSound;

    [Header("Attribute")]
    [SerializeField] public float targetRange;
    [SerializeField] private int heal;
    [SerializeField] private int shield;
    //base cost of upgrade
    public static int placePrice = 200;
    private static int baseUpgradeCost = 100;
    private static int multiUpgradeCost = 125;
    //level of upgrade
    [SerializeField] private int level = 1;

    public static UnityEvent newWave = new UnityEvent();

    //for display
    private int upgradePrice;
    private int sellPrice;

    //for announcement
    private string Announcement;

    private void Start()
    {
        newWave.AddListener(PerWaveAbility);

        upgradeButton.onClick.AddListener(Upgrade);
        sellButton.onClick.AddListener(Sell);

        //playing spawning sound
        AudioClip clip = sounds[UnityEngine.Random.Range(0, sounds.Length)];
        SoundManager.Instance.PlaySound(clip);
    }

    private Transform target;

    private void PerWaveAbility()
    {
        LevelManager.main.IncreaseHealth(heal, shield);
        //anim.SetTrigger("Heal");
    }

    //if no target? find target
    private void Update()
    {

        if (target == null)
        {
            FindTarget();
            return;
        }

        //if got target, rotate
        RotateTowardsTarget();
    }

    private void UpdateUpgradeUI()
    {
        //update upgrade price
        upgradePrice = CalculateUpgradeCost();
        if (level < 3)
        {
            //this upadtess currency
            upgradePriceUI.text = "$" + upgradePrice.ToString();
        }

        if (level == 3)
        {
            upgradePriceUI.text = "MAX";
        }

        //update upgrade description
        upgradeHeal.text = heal.ToString();
        upgradeShield.text = shield.ToString();

        if (level == 1)
        {
            nextShield.text = "";
            nextHeal.text = "+5";
        }

        if (level == 2)
        {
            nextShield.text = "+5";
            nextHeal.text = "+5";
        }

        if (level == 3)
        {
            nextShield.text = "";
            nextHeal.text = "";
        }
    }

    //update sell UI
    private void UpdateSellUI()
    {
        sellPrice = CalculateSellCost();

        sellPriceUI.text = "$" + sellPrice.ToString();
    }

    //target finding
    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            target = hits[0].transform;
        }
    }

    //rotation
    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y, target.position.x - transform.position.x)
            * Mathf.Rad2Deg + 90f;

        if (angle > 180 || angle < 0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
    }

    //upgrades
    public void OpenUpgradeUI()
    {
        UpdateUpgradeUI();
        UpdateSellUI();

        upgradeUI.SetActive(true);
    }
    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
        UIManager.main.SetHoveringState(false);
    }

    public void Upgrade()
    {
        if (upgradePrice > LevelManager.main.currency && level < 3)
        {
            Announcement = "Not Enough Nuts!";
            Announcer.main.Announce(Announcement);
            return;
        }

        if (level < 3)
        {
            SoundManager.Instance.PlaySound(upgradeSound);
        }

        //upgrade
        if (level == 1)
        {
            heal += 5;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            heal += 5;
            shield += 5;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }

        UpdateUpgradeUI();
        UpdateSellUI();
    }

    public void Sell()
    {
        SoundManager.Instance.PlaySound(upgradeSound);

        //plus currency
        LevelManager.main.IncreaseCurrency(CalculateSellCost());
        //minus tower amount
        LevelManager.main.towerAmount--;
        //bye bye
        Destroy(gameObject);

        UIManager.main.SetHoveringState(false);
    }

    private int CalculateUpgradeCost()
    {
        return Mathf.RoundToInt(baseUpgradeCost + (multiUpgradeCost * Mathf.Pow(level - 1, 2)));
    }

    private int CalculateSellCost()
    {
        return Mathf.RoundToInt((placePrice + CalculateUpgradeCost()) / 2);
    }
}