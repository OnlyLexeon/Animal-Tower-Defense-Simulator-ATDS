using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Linq;

public class Porcupine : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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
    [SerializeField] TextMeshProUGUI upgradeDamage;
    [SerializeField] TextMeshProUGUI upgradeRange;
    [SerializeField] TextMeshProUGUI upgradeFireRate;
    [SerializeField] TextMeshProUGUI nextDamage;
    [SerializeField] TextMeshProUGUI nextRange;
    [SerializeField] TextMeshProUGUI nextFireRate;
    //sounds
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private AudioClip upgradeSound;
    [SerializeField] private AudioClip shootSound;
    //attack range
    [SerializeField] private GameObject attackCircle;

    //circle range thingy
    [Header("Attribute")]
    [SerializeField] public float targetRange;
    [SerializeField] private float attacksPerSecond;
    [SerializeField] private int bulletDamage;
    //base cost of upgrade
    public static int placePrice = 200;
    private static int baseUpgradeCost = 100;
    private static int multiUpgradeCost = 150;
    //level of upgrade
    [SerializeField] private int level = 1;

    //STUN ATTRIBUTE
    [Header("Conditions")]
    [SerializeField] public TowerStunned TowerStunned;
    [SerializeField] public int targetMode = 0;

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
        upgradeDamage.text = bulletDamage.ToString();
        upgradeFireRate.text = attacksPerSecond.ToString();

        if (level == 1)
        {
            nextRange.text = "+1";
            nextFireRate.text = "";
            nextDamage.text = "";
        }

        if (level == 2)
        {
            nextRange.text = "";
            nextFireRate.text = "x2";
            nextDamage.text = "";
        }

        if (level == 3)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextDamage.text = "+1";
        }

        if (level == 4)
        {
            nextRange.text = "";
            nextFireRate.text = "";
            nextDamage.text = "";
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
                EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
                health.TakeDamage(bulletDamage);
            }
        }
    }

    //target finding
    private void FindTarget()
    {
        //targetMode: 0 = first, 1 = last, 2 = highest HP, 3, lowest HP, 4 = closest, 5 = furthest, 6 = fastest, 7 = slowest, 8 = random
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            switch (targetMode)
            {
                case 0: //first
                    System.Array.Sort(hits, (hit1, hit2) =>
                    {
                        float existTime1 = hit1.transform.GetComponent<EnemyMovement>().existTime;
                        float existTime2 = hit2.transform.GetComponent<EnemyMovement>().existTime;
                        return existTime2.CompareTo(existTime1);
                    });
                    target = hits[0].transform;
                    break;
                case 1: //last
                    System.Array.Sort(hits, (hit1, hit2) =>
                    {
                        float existTime1 = hit1.transform.GetComponent<EnemyMovement>().existTime;
                        float existTime2 = hit2.transform.GetComponent<EnemyMovement>().existTime;
                        return existTime1.CompareTo(existTime2);
                    });
                    target = hits[0].transform;
                    break;
                case 2: //highest HP
                    System.Array.Sort(hits, (hit1, hit2) =>
                    {
                        float health1 = hit1.transform.GetComponent<EnemyHealth>().hitPoints;
                        float health2 = hit2.transform.GetComponent<EnemyHealth>().hitPoints;
                        return health2.CompareTo(health1);
                    });
                    target = hits[0].transform;
                    break;
                case 3: //lowest HP
                    System.Array.Sort(hits, (hit1, hit2) =>
                    {
                        float health1 = hit1.transform.GetComponent<EnemyHealth>().hitPoints;
                        float health2 = hit2.transform.GetComponent<EnemyHealth>().hitPoints;
                        return health1.CompareTo(health2);
                    });
                    target = hits[0].transform;
                    break;
                case 4: //closest
                    System.Array.Sort(hits, (hit1, hit2) => Vector2.Distance(transform.position, hit1.transform.position)
                                              .CompareTo(Vector2.Distance(transform.position, hit2.transform.position)));
                    target = hits[0].transform;
                    break;
                case 5: //furthest
                    System.Array.Sort(hits, (hit1, hit2) => Vector2.Distance(transform.position, hit2.transform.position)
                                              .CompareTo(Vector2.Distance(transform.position, hit1.transform.position)));
                    target = hits[0].transform;
                    break;
                case 6: //shield
                    // Filter enemies with more than 0 defense
                    var shieldedEnemies = hits
                    .Where(hit => hit.transform.GetComponent<EnemyHealth>().defense > 0)
                    .ToArray();

                    if (shieldedEnemies.Length > 0)
                    {
                        System.Array.Sort(shieldedEnemies, (hit1, hit2) =>
                        {
                            float existTime1 = hit1.transform.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = hit2.transform.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = shieldedEnemies[0].transform;
                    }
                    else //no shield? just target first
                    {
                        System.Array.Sort(hits, (hit1, hit2) =>
                        {
                            float existTime1 = hit1.transform.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = hit2.transform.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = hits[0].transform;
                    }
                    break;
                case 7: //random
                    target = hits[UnityEngine.Random.Range(0, hits.Length)].transform;
                    break;
            }
        }
        //no target?
        else
        {
            target = null;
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
            targetRange += 1f;

            attackCircle.transform.localScale += new Vector3(8f, 8f, 0);
            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 2)
        {
            attacksPerSecond += 0.2f;

            LevelManager.main.SpendCurrency(CalculateUpgradeCost());
            level++;
        }
        else if (level == 3)
        {
            bulletDamage++;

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
