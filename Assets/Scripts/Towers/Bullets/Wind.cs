using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wind : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private SpriteRenderer spiral;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] public float radius;
    [SerializeField] public float windTime;

    private Transform target;
    private float targetRange = 4f;
    private bool fading = false;
    private float opacity = 0.8f;


    private void Awake()
    {
        StartCoroutine(delayedAwake());
    }

    private IEnumerator delayedAwake()
    {
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(Fade());
        StartCoroutine(DamagePerSecond());
    }

    private IEnumerator Fade()
    {
        yield return new WaitForSeconds(windTime);
        fading = true;
    }

    //set target
    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    //bullet direction
    private void FixedUpdate()
    {
        transform.localScale = new Vector3(radius * 2, radius * 2, 0);

        //constant rotating
        transform.Rotate(0, 0 , -360 * Time.deltaTime);
        windTime -= Time.deltaTime;

        if (!target) TargetNext();

        if (target && !fading)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * bulletSpeed;
        }
       
        if (fading)
        {
            opacity -= 0.5f * Time.deltaTime;

            spiral.color = new Color(spiral.color.r, spiral.color.g, spiral.color.b, opacity);
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, opacity);

            if (opacity <= 0) Destroy(gameObject);
        }
    }

    private void TargetNext()
    {
        //targetMode: 0 = first, 1 = last, 2 = highest HP, 3, lowest HP, 4 = closest, 5 = furthest, 6 = fastest, 7 = slowest, 8 = random
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            //target closest
            System.Array.Sort(hits, (hit1, hit2) => Vector2.Distance(transform.position, hit1.transform.position)
                                              .CompareTo(Vector2.Distance(transform.position, hit2.transform.position)));
            target = hits[0].transform;
        }
        else
        {
            target = null;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<EnemyMovement>() != null)
        {
            bulletSpeed = 1f;
        }
    }

    //wind does damage every second
    private IEnumerator DamagePerSecond()
    {
        if (!fading)
        {
            //Damage Part
            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, radius, (Vector2)
                transform.position, 0f, enemyMask);

            if (hits.Length > 0)
            {
                for (int i = 0; i < hits.Length; i++)
                {
                    RaycastHit2D hit = hits[i];

                    //get's the enemy's movement components, save as em
                    EnemyMovement movement = hit.transform.GetComponent<EnemyMovement>();
                    movement.push(0.25f,0.5f);
                }
            }

            //loop every seconds
            yield return new WaitForSeconds(1);
            StartCoroutine(DamagePerSecond());
        }
    }
}
