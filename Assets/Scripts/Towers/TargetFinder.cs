using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetFinder : MonoBehaviour
{
    [SerializeField] private Button targetButton;
    [SerializeField] TextMeshProUGUI targetText;
    [SerializeField] public int targetMode = 0;

    private void Start()
    {
        if (targetButton != null) targetButton.onClick.AddListener(ChangeTarget);
    }

    public Transform[] GetTargetsInRadius(float targetRange, LayerMask enemyMask)
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)transform.position, 0f, enemyMask);
        return hits.Select(hit => hit.transform).ToArray();
    }

    public Transform FindTarget(Transform[] targets, float targetRange)
    {
        Transform target = null;

        if (targets.Length > 0)
        {
            switch (targetMode)
            {
                case 0: //first
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                        float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                        return existTime2.CompareTo(existTime1);
                    });
                    target = targets[0];
                    break;
                case 1: //last
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                        float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                        return existTime1.CompareTo(existTime2);
                    });
                    target = targets[0];
                    break;
                case 2: //highest HP
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float health1 = target1.GetComponent<EnemyHealth>().hitPoints;
                        float health2 = target2.GetComponent<EnemyHealth>().hitPoints;
                        return health2.CompareTo(health1);
                    });
                    target = targets[0];
                    break;
                case 3: //lowest HP
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float health1 = target1.GetComponent<EnemyHealth>().hitPoints;
                        float health2 = target2.GetComponent<EnemyHealth>().hitPoints;
                        return health1.CompareTo(health2);
                    });
                    target = targets[0];
                    break;
                case 4: //closest
                    System.Array.Sort(targets, (target1, target2) => Vector2.Distance(transform.position, target1.position)
                                              .CompareTo(Vector2.Distance(transform.position, target2.position)));
                    target = targets[0];
                    break;
                case 5: //furthest
                    System.Array.Sort(targets, (target1, target2) => Vector2.Distance(transform.position, target2.position)
                                              .CompareTo(Vector2.Distance(transform.position, target1.position)));
                    target = targets[0];
                    break;
                case 6: //fastest
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float existTime1 = target1.GetComponent<EnemyMovement>().moveSpeed;
                        float existTime2 = target2.GetComponent<EnemyMovement>().moveSpeed;
                        return existTime2.CompareTo(existTime1);
                    });
                    target = targets[0];
                    break;
                case 7: //slowest
                    System.Array.Sort(targets, (target1, target2) =>
                    {
                        float existTime1 = target1.GetComponent<EnemyMovement>().moveSpeed;
                        float existTime2 = target2.GetComponent<EnemyMovement>().moveSpeed;
                        return existTime1.CompareTo(existTime2);
                    });
                    target = targets[0];
                    break;
                case 8: //shield
                    var shieldedTargets = targets
                        .Where(t => t.GetComponent<EnemyHealth>().defense > 0)
                        .ToArray();

                    if (shieldedTargets.Length > 0)
                    {
                        System.Array.Sort(shieldedTargets, (target1, target2) =>
                        {
                            float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = shieldedTargets[0];
                    }
                    else //no shield? just target first
                    {
                        System.Array.Sort(targets, (target1, target2) =>
                        {
                            float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = targets[0];
                    }
                    break;
                case 9: //flying
                    var flyingtargets = targets
                        .Where(t => t.GetComponent<EnemyMovement>().flight)
                        .ToArray();

                    if (flyingtargets.Length > 0)
                    {
                        System.Array.Sort(flyingtargets, (target1, target2) =>
                        {
                            float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = flyingtargets[0];
                    }
                    else //no flight? just target first
                    {
                        System.Array.Sort(targets, (target1, target2) =>
                        {
                            float existTime1 = target1.GetComponent<EnemyMovement>().existTime;
                            float existTime2 = target2.GetComponent<EnemyMovement>().existTime;
                            return existTime2.CompareTo(existTime1);
                        });
                        target = targets[0];
                    }
                    break;
                case 10: //random
                    target = targets[UnityEngine.Random.Range(0, targets.Length)];
                    break;
            }
        }

        // Check if the target is in range
        if (target != null && Vector2.Distance(target.position, transform.position) > targetRange)
        {
            target = null;
        }

        return target;
    }

    public void ChangeTarget()
    {
        //targetMode: 0 = first, 1 = last, 2 = highest HP, 3, lowest HP, 4 = closest, 5 = furthest, 6 = fastest, 7 = slowest, 8 = random
        targetMode++;
        if (targetMode > 10) targetMode = 0;
        switch (targetMode)
        {
            case 0:
                targetText.text = "First";
                break;
            case 1:
                targetText.text = "Last";
                break;
            case 2:
                targetText.text = "High HP";
                break;
            case 3:
                targetText.text = "Low HP";
                break;
            case 4:
                targetText.text = "Closest";
                break;
            case 5:
                targetText.text = "Furthest";
                break;
            case 6:
                targetText.text = "Fastest";
                break;
            case 7:
                targetText.text = "Slowest";
                break;
            case 8:
                targetText.text = "Shielded";
                break;
            case 9:
                targetText.text = "Flying";
                break;
            case 10:
                targetText.text = "Random";
                break;
        }
    }
}
