using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System;
using UnityEngine.EventSystems;
using System.Linq;

public class Goat : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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
    [SerializeField] TextMeshProUGUI upgradeChance;
    [SerializeField] TextMeshProUGUI upgradeRange;
    [SerializeField] TextMeshProUGUI upgradeFireRate;
    [SerializeField] TextMeshProUGUI upgradeSkeleHP;
    [SerializeField] TextMeshProUGUI upgradeSkeleTime;
    [SerializeField] TextMeshProUGUI upgradeRadius;

    [SerializeField] TextMeshProUGUI nextChance;
    [SerializeField] TextMeshProUGUI nextRange;
    [SerializeField] TextMeshProUGUI nextFireRate;
    [SerializeField] TextMeshProUGUI nextSkeleHP;
    [SerializeField] TextMeshProUGUI nextSkeleTime;
    [SerializeField] TextMeshProUGUI nextRadius;

    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip upgradeSound;

    [Header("Attribute")]
    [SerializeField] public float targetRange;
    [SerializeField] private float bulletsPerSecond;
    [SerializeField] private int bulletDamage;
    [SerializeField] private int undeadChance;
    [SerializeField] private int skeletonHealth;
    [SerializeField] private int skeletonTime;
    [SerializeField] private int radius;
    //base cost of upgrade
    public static int placePrice = 800;
    private static int baseUpgradeCost = 100;
    private static int multiUpgradeCost = 250;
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
        upgradeDamage.text = bulletDamage.ToString();
        upgradeFireRate.text = bulletsPerSecond.ToString();
        upgradeChance.text = undeadChance.ToString() + "%";
        upgradeSkeleHP.text = skeletonHealth.ToString();
        upgradeSkeleTime.text = skeletonTime.ToString();
        upgradeRadius.text = radius.ToString();

        if (level == 1)
        {
            nextRange.text = "+2";
            nextChance.text = "";
            nextFireRate.text = "";
            nextSkeleHP.text = "";
            nextSkeleTime.text = "";
            nextRadius.text = "";
        }

        if (level == 2)
        {
            nextRange.text = "";
            nextChance.text = "+5%";
            nextFireRate.text = "";
            nextSkeleHP.text = "+4";
            nextSkeleTime.text = "+8";
            nextRadius.text = "";
        }

        if (level == 3)
        {
            nextRange.text = "";
            nextChance.text = "+5%";
            nextFireRate.text = "+2";
            nextSkeleHP.text = "";
            nextSkeleTime.text = "";
            nextRadius.text = "";
        }

        if (level == 4)
        {
            nextRange.text = "";
            nextChance.text = "";
            nextFireRate.text = "";
            nextSkeleHP.text = "+8";
            nextSkeleTime.text = "+16";
            nextRadius.text = "+1";
        }

        if (level == 5)
        {
            nextRange.text = "";
            nextChance.text = "";
            nextSkeleHP.text = "";
            nextSkeleTime.text = "";
            nextRadius.text = "";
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
        UndeadBullet undeadScript = bulletObj.GetComponent<UndeadBullet>();
        undeadScript.bulletDamage = bulletDamage;
        undeadScript.UndeadChance = undeadChance;
        undeadScript.skeletonHealth = skeletonHealth;
        undeadScript.skeletonTime = skeletonTime;
        undeadScript.radius = radius;

        undeadScript.SetTarget(target);

        //shoot sound
        if (gameObject.GetComponent<MuteTower>().mute == false) SoundManager.Instance.PlaySoundPitched(shootSound);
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
            targetRange += 2f;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            undeadChance += 5;
            skeletonHealth += 4;
            skeletonTime += 8;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 3)
        {
            undeadChance += 5;
            bulletsPerSecond += 2;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 4)
        {
            skeletonHealth += 8;
            skeletonTime += 16;
            radius += 1;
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