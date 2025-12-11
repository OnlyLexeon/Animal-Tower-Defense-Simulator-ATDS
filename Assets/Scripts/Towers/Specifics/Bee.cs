using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Linq;

public class Bee : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private Animator anim;
    //for hits
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private TargetFinder targetFinder;

    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] TextMeshProUGUI upgradePriceUI;
    [SerializeField] private Button sellButton;
    [SerializeField] TextMeshProUGUI sellPriceUI;
    [SerializeField] TextMeshProUGUI upgradeSlow;
    [SerializeField] TextMeshProUGUI upgradeTime;
    [SerializeField] TextMeshProUGUI upgradeRange;
    [SerializeField] TextMeshProUGUI upgradeFireRate;
    [SerializeField] TextMeshProUGUI nextSlow;
    [SerializeField] TextMeshProUGUI nextTime;
    [SerializeField] TextMeshProUGUI nextRange;
    [SerializeField] TextMeshProUGUI nextFireRate;
    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip upgradeSound;
    [SerializeField] private AudioClip shootSound;

    //circle range thingy
    [Header("Attribute")]
    [SerializeField] private float targetRange;
    [SerializeField] private float attacksPerSecond;
    [SerializeField] private float slowTime;
    [SerializeField] private float slowPercentage; //turns 100% to 70% speed
    //base cost of upgrade
    public static int placePrice = 150;
    private static int baseUpgradeCost = 75;
    private static int multiUpgradeCost = 125;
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
            if (timeUntilFire >= 1f / attacksPerSecond)
            {
                if (!TowerStunned.stunned)
                {
                    RotateTowardsTarget();
                    AreaAttack();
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
        if (level < 4)
        {
            //this upadtess currency
            upgradePriceUI.text = "$" + upgradePrice.ToString();
        }

        if (level == 4)
        {
            upgradePriceUI.text = "MAX";
        }

        //update upgrade description
        upgradeRange.text = targetRange.ToString();
        upgradeSlow.text = (100 - slowPercentage).ToString() + "%";
        upgradeTime.text = slowTime.ToString();
        upgradeFireRate.text = attacksPerSecond.ToString();

        if (level == 1)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextSlow.text = "";
            nextTime.text = "+1";
        }

        if (level == 2)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextSlow.text = "+5%";
            nextTime.text = "+1";
        }

        if (level == 3)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextSlow.text = "+5%";
            nextTime.text = "+2";
        }

        if (level == 4)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextSlow.text = "";
            nextTime.text = "";
        }
    }

    //update sell UI
    private void UpdateSellUI()
    {
        sellPrice = CalculateSellCost();

        sellPriceUI.text = "$" + sellPrice.ToString();
    }

    //area attack
    private void AreaAttack()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, enemyMask);

        //shoot sound
        if (gameObject.GetComponent<MuteTower>().mute == false) SoundManager.Instance.PlaySoundPitched(shootSound);

        //trigger bee attack animation, sets it to true
        anim.SetTrigger("Attacking");

        if (hits.Length > 0)
        {
            for (int i=0; i<hits.Length; i++)
            {
                RaycastHit2D hit = hits[i];
                target = hits[0].transform;

                //get's the enemy's movement components, save as em
                EnemyMovement em = hit.transform.GetComponent<EnemyMovement>();
                if (em != null)
                {
                    em.UpdateSpeed(slowPercentage, slowTime);
                }
            }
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
        if (upgradePrice > LevelManager.main.currency && level < 4)
        {
            Announcement = "Not Enough Nuts!";
            Announcer.main.Announce(Announcement);
            return;
        }

        if (level < 4)
        {
            SoundManager.Instance.PlaySound(upgradeSound);
            //update range
            DrawCircle(100, targetRange);
        }
        
        //upgrade
        if (level == 1)
        {
            slowTime += 1f;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            slowTime += 1f;
            slowPercentage -= 5f;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 3)
        {
            slowTime += 2f;
            slowPercentage -= 5f;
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
