using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.XR;

public class Spider : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler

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
    [SerializeField] TextMeshProUGUI upgradeRadius;
    [SerializeField] TextMeshProUGUI upgradeSlow;
    [SerializeField] TextMeshProUGUI upgradeNumber;
    [SerializeField] TextMeshProUGUI upgradeTime;

    [SerializeField] TextMeshProUGUI nextDamage;
    [SerializeField] TextMeshProUGUI nextRange;
    [SerializeField] TextMeshProUGUI nextFireRate;
    [SerializeField] TextMeshProUGUI nextRadius;
    [SerializeField] TextMeshProUGUI nextSlow;
    [SerializeField] TextMeshProUGUI nextNumber;
    [SerializeField] TextMeshProUGUI nextTime;

    [SerializeField] TextMeshProUGUI cocoonText;
    [SerializeField] TextMeshProUGUI nextcocoonText;
    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip cocoonSound;
    [SerializeField] private AudioClip upgradeSound;

    [Header("Attribute")]
    [SerializeField] private bool canCocoon;
    private float cocoonTime = 0f;
    [SerializeField] private float cocoonCooldown = 16f;
    [SerializeField] private int damage;
    [SerializeField] public float targetRange;
    [SerializeField] private float bulletsPerSecond;
    [SerializeField] private float slowPercentage;
    [SerializeField] private int enemiesSlowNum;
    [SerializeField] private float slowTime;
    [SerializeField] private float explodeRadius;
    //base cost of upgrade
    public static int placePrice = 300;
    private static int baseUpgradeCost = 50;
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

        cocoonTime += Time.deltaTime;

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
        upgradeRadius.text = explodeRadius.ToString();
        upgradeSlow.text = (100 - slowPercentage).ToString() + "%";
        upgradeNumber.text = enemiesSlowNum.ToString();
        upgradeTime.text = slowTime.ToString();
        if (canCocoon) cocoonText.text = "Yes";
        else cocoonText.text = "No";

        if (level == 1)
        {
            nextDamage.text = "";
            nextRange.text = "+1";
            nextFireRate.text = "";
            nextRadius.text = "";
            nextSlow.text = "";
            nextNumber.text = "";
            nextTime.text = "";
            nextcocoonText.text = "";
        }

        if (level == 2)
        {
            nextDamage.text = "";
            nextRange.text = "";
            nextFireRate.text = "";
            nextRadius.text = "+0.5";
            nextSlow.text = "";
            nextNumber.text = "+3";
            nextTime.text = "";
            nextcocoonText.text = "";
        }

        if (level == 3)
        {
            nextDamage.text = "";
            nextFireRate.text = "";
            nextRange.text = "";
            nextRadius.text = "+0.5";
            nextSlow.text = "+10%";
            nextNumber.text = "+3";
            nextTime.text = "+4";
            nextcocoonText.text = "";
        }

        if (level == 4)
        {
            nextDamage.text = "+1";
            nextFireRate.text = "";
            nextRange.text = "+2";
            nextRadius.text = "";
            nextSlow.text = "";
            nextNumber.text = "";
            nextTime.text = "";
            nextcocoonText.text = "Yes";
        }

        if (level == 5)
        {
            nextDamage.text = "";
            nextFireRate.text = "";
            nextRange.text = "";
            nextRadius.text = "";
            nextSlow.text = "";
            nextNumber.text = "";
            nextcocoonText.text = "";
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
        WebBullet bulletScript = bulletObj.GetComponent<WebBullet>();

        bulletScript.bulletDamage = damage;
        bulletScript.slowNumber = enemiesSlowNum;
        bulletScript.slowPercentage = slowPercentage;
        bulletScript.slowTime = slowTime;
        bulletScript.radius = explodeRadius;
        bulletScript.SetTarget(target);

        //shoot sound
        if (gameObject.GetComponent<MuteTower>().mute == false) SoundManager.Instance.PlaySoundPitched(shootSound);

        //COCOON
        if (canCocoon && cocoonTime >= cocoonCooldown)
        {
            CheckCocoon();
        }
    }

    private void CheckCocoon()
    {
        bool canEnemyCocoon = false;
        EnemyMovement enemy = target.GetComponent<EnemyMovement>();
        if (enemy != null)
        {
            canEnemyCocoon = enemy.getCocooned(slowTime);
            if (canEnemyCocoon)
            {
                cocoonTime = 0;
                StartCoroutine(PullTowards(target));
            }
        }
        else
        {
            Debug.LogWarning("No Enemy Movement found!");
        }
    }

    private IEnumerator PullTowards(Transform enemyTransform)
    {
        SoundManager.Instance.PlaySoundPitched(cocoonSound);

        Vector3 initialPosition = enemyTransform.position;
        Vector3 randomOffset = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0);
        Vector3 targetPosition = transform.position + randomOffset;

        float elapsedTime = 0f;

        while (elapsedTime < 1f)
        {
            if (enemyTransform != null)
            {
                enemyTransform.position = Vector3.Lerp(initialPosition, targetPosition, elapsedTime / 1f);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            else yield break;
        }

        enemyTransform.position = new Vector3(targetPosition.x, targetPosition.y, 0); //ensure z = 0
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
            targetRange += 1f;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            explodeRadius += 0.5f;
            enemiesSlowNum += 3;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 3)
        {
            slowTime += 4f;
            slowPercentage -= 10f;
            explodeRadius += 0.5f;
            enemiesSlowNum += 3;
            //once paid,
            //minus currency
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 4)
        {
            damage++;
            targetRange += 2f;
            canCocoon = true;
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