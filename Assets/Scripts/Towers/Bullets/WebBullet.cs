using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform bulletRotationPoint;
    [SerializeField] private bool bulletHit = false;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] public CircleCollider2D webCollider;

    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Sprite web;
    [SerializeField] private Sprite webDamaged;
    [SerializeField] private Sprite webVeryDamaged;

    [SerializeField] private AudioClip clip;

    [Header("Attributes")]
    [SerializeField] public int bulletDamage = 1;
    [SerializeField] private float bulletSpeed;
    [SerializeField] public float slowTime;
    [SerializeField] public float radius;
    [SerializeField] public float slowPercentage;
    [SerializeField] public int slowNumber;

    private Transform target;

    
    public int initialSlowNumber;

    private void Awake()
    {
        Destroy(gameObject, 30f);
    }

    private void Start()
    {
        initialSlowNumber = slowNumber;
    }

    //set target
    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    //bullet direction
    private void FixedUpdate()
    {
        if (!target) return;

        RotateTowardsTarget();

        //exclusive for web, disable target tracking when hit
        if (!bulletHit)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * bulletSpeed;
        }
    }

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y,
            target.position.x - transform.position.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        bulletRotationPoint.rotation = Quaternion.RotateTowards(bulletRotationPoint.rotation, targetRotation, 10000f * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (bulletHit) return;

        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        {
            bulletHit = true;
            other.gameObject.GetComponent<EnemyHealth>().TakeDamage(bulletDamage);
            other.gameObject.GetComponent<EnemyMovement>().UpdateSpeed(slowPercentage, slowTime);
            TurnIntoWeb();
        }
    }

    private void TurnIntoWeb()
    {
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        sr.sprite = web;
        webCollider.isTrigger = true;

        ScaleWithRadius();
        Destroy(gameObject, 20f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (slowNumber <= 0) return;

        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        {
            other.gameObject.GetComponent<EnemyHealth>().TakeDamage(bulletDamage);
            other.gameObject.GetComponent<EnemyMovement>().UpdateSpeed(slowPercentage, slowTime);

            slowNumber--;
            if (radius > 1f)
            {
                if (initialSlowNumber == 3) radius -= 0.5f;
                if (initialSlowNumber >= 6) radius -= 0.25f;
            }
            UpdateWebState();
            ScaleWithRadius();

            if (slowNumber <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    private void ScaleWithRadius()
    {
        float diameter = 0.25f + radius * 1.5f;
        sr.transform.localScale = new Vector3(diameter, diameter, sr.transform.localScale.z);

        webCollider.radius = radius * 10f;
    }

    private void UpdateWebState()
    {
        if (slowNumber == Mathf.RoundToInt(initialSlowNumber * 2/3 ))
        {
            sr.sprite = webDamaged;
            SoundManager.Instance.PlaySound(clip);
        }
        else if (slowNumber == Mathf.RoundToInt(initialSlowNumber * 1 / 3))
        {
            sr.sprite = webVeryDamaged;
            SoundManager.Instance.PlaySound(clip);
        }
                
    }
}
