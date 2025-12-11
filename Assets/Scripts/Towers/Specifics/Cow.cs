using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.EventSystems;
using System.Linq;

public class Cow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler

{
    [Header("References")]
    //for hits
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private TargetFinder targetFinder;
    //ui stuff
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] TextMeshProUGUI upgradePriceUI;
    [SerializeField] private Button sellButton;
    [SerializeField] TextMeshProUGUI sellPriceUI;
    [SerializeField] TextMeshProUGUI upgradeDamage;
    [SerializeField] TextMeshProUGUI upgradeRange;
    [SerializeField] TextMeshProUGUI upgradeFireRate;
    [SerializeField] TextMeshProUGUI upgradeMoneyToEarn;
    [SerializeField] TextMeshProUGUI nextDamage;
    [SerializeField] TextMeshProUGUI nextRange;
    [SerializeField] TextMeshProUGUI nextFireRate;
    [SerializeField] TextMeshProUGUI nextMoneyToEarn;
    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip critShotSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip upgradeSound;
    [SerializeField] public GameObject[] shotsCounter;
    [SerializeField] private GameObject nut;
    [SerializeField] private Animator animator;

    [Header("Attribute")]
    [SerializeField] private int damage;
    [SerializeField] public float targetRange;
    [SerializeField] private float bulletsPerSecond;
    [SerializeField] private int shots;
    [SerializeField] private bool isMoney;
    [SerializeField] private int moneyToEarn;
    //base cost of upgrade
    public static int placePrice = 450;
    private static int baseUpgradeCost = 75;
    private static int multiUpgradeCost = 100;
    //level of upgrade
    [SerializeField] private int level = 1;

    //STUN ATTRIBUTE
    [Header("Conditions")]
    [SerializeField] public TowerStunned TowerStunned;

    //for display
    private int upgradePrice;
    private int sellPrice;

    //for announcement
    private string Announcement;

    private void Start()
    {
        upgradeButton.onClick.AddListener(Upgrade);
        sellButton.onClick.AddListener(Sell);

        //playing spawning sound
        AudioClip clip = sounds[UnityEngine.Random.Range(0, sounds.Length)];
        SoundManager.Instance.PlaySound(clip);
    }

    private Transform target;
    private float timeUntilFire;

    //if no target? find target
    private void Update()
    {
        //cooldown
        timeUntilFire += Time.deltaTime;

        //targetting
        Transform[] targets = targetFinder.GetTargetsInRadius(targetRange, enemyMask);
        target = targetFinder.FindTarget(targets, targetRange);

        if (target != null)
        {
            if (timeUntilFire >= 1f / bulletsPerSecond)
            {
                if (!TowerStunned.stunned)
                {
                    RotateTowardsTarget();
                    Shoot();
                    timeUntilFire = 0f;
                }
            }
        }

        if (target != null) CheckTargetIsInRange();
    }

    private void UpdateUpgradeUI()
    {
        //update upgrade price
        upgradePrice = CalculateUpgradeCost();
        if (level < 5)
        {
            //this upadtess currency
            upgradePriceUI.text = "$" + upgradePrice.ToString();
        }

        if (level == 5)
        {
            upgradePriceUI.text = "MAX";
        }

        //update upgrade description
        upgradeRange.text = targetRange.ToString();
        upgradeDamage.text = damage.ToString();
        upgradeFireRate.text = bulletsPerSecond.ToString();
        upgradeMoneyToEarn.text = moneyToEarn.ToString();

        if (level == 1)
        {
            nextDamage.text = "";
            nextRange.text = "+2";
            nextFireRate.text = "";
            nextMoneyToEarn.text = "";
        }

        if (level == 2)
        {
            nextDamage.text = "";
            nextRange.text = "";
            nextFireRate.text = "";
            nextMoneyToEarn.text = "+2";
        }

        if (level == 3)
        {
            nextDamage.text = "+2";
            nextFireRate.text = "";
            nextRange.text = "";
            nextMoneyToEarn.text = "";
        }

        if (level == 4)
        {
            nextDamage.text = "+2";
            nextFireRate.text = "+0.25";
            nextRange.text = "";
            nextMoneyToEarn.text = "+4";
        }

        if (level == 5)
        {
            nextDamage.text = "";
            nextFireRate.text = "";
            nextRange.text = "";
            nextMoneyToEarn.text = "";
        }
    }

    //update sell UI
    private void UpdateSellUI()
    {
        sellPrice = CalculateSellCost();

        sellPriceUI.text = "$" + sellPrice.ToString();
    }

    //shooting
    private void Shoot()
    {   
        //bulletObj starts from firing position, towards target
        GameObject bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        Bullet bulletScript = bulletObj.GetComponent<Bullet>();
        //crit?
        if (shots == 4)
        {
            //crit
            bulletScript.bulletDamage = damage*2;
            //shoot sound
            if (gameObject.GetComponent<MuteTower>().mute == false)
            {
                SoundManager.Instance.PlaySoundPitched(critShotSound);
                SoundManager.Instance.PlaySoundPitched(reloadSound);
            }
            for (int i = 0; i < shots; i++)
            {
                shotsCounter[i].SetActive(false);
            }
            shots -= 4;
            //money shot?
            if (isMoney)
            {
                LevelManager.main.IncreaseCurrency(moneyToEarn);
                animator.SetTrigger("Announce");
            }
        }
        else
        {
            bulletScript.bulletDamage = damage;
            shots++;
            //shoot sound
            if (gameObject.GetComponent<MuteTower>().mute == false) SoundManager.Instance.PlaySoundPitched(shootSound);
        }

        bulletScript.SetTarget(target);

        for (int i = 0; i < shots; i++)
        {
            shotsCounter[i].SetActive(true);
        }
    }


    //if not in range, stop targeting
    private void CheckTargetIsInRange()
    {
        if (Vector2.Distance(target.position, transform.position) > targetRange)
        {
            target = null;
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
        if (upgradePrice > LevelManager.main.currency && level < 5)
        {
            Announcement = "Not Enough Nuts!";
            Announcer.main.Announce(Announcement);
            return;
        }

        if (level < 5)
        {
            SoundManager.Instance.PlaySound(upgradeSound);
            //update range
            DrawCircle(100, targetRange);
        }

        //upgrade
        if (level == 1)
        {
            targetRange += 2;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            isMoney = true;
            moneyToEarn += 2;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 3)
        {
            damage += 2;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 4)
        {
            damage += 2;
            moneyToEarn += 4;
            bulletsPerSecond += 0.25f;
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

    [SerializeField] public LineRenderer circleRenderer;
    public void DrawCircle(int steps, float radius)
    {
        circleRenderer.loop = true;
        circleRenderer.positionCount = steps;

        float angle = 0f;

        for (int i = 0; i < steps; i++)
        {
            float x = radius * Mathf.Cos(angle);
            float y = radius * Mathf.Sin(angle);

            circleRenderer.SetPosition(i, new Vector3(x, y, 0f) + this.transform.position);

            angle += 2f * Mathf.PI / steps;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        DrawCircle(100, targetRange);
        circleRenderer.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        circleRenderer.enabled = false;
    }
}