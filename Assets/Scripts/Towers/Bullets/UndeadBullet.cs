using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UndeadBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private Animator anim;
    [SerializeField] private Transform bulletRotationPoint;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] public int bulletDamage;
    [SerializeField] public int UndeadChance;
    [SerializeField] public int skeletonHealth;
    [SerializeField] public int skeletonTime;
    [SerializeField] public int radius;

    bool collided = false;
    private Transform target;

    private void Awake()
    {
        Destroy(gameObject, 5f);
    }

    //set target
    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    //bullet direction
    private void FixedUpdate()
    {
        //increase speed as it goes
        bulletSpeed += 1f;

        if (!target) return;

        RotateTowardsTarget();

        Vector2 direction = (target.position - transform.position).normalized;

        rb.linearVelocity = direction * bulletSpeed;
    }

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y,
            target.position.x - transform.position.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        bulletRotationPoint.rotation = Quaternion.RotateTowards(bulletRotationPoint.rotation, targetRotation, 4200f * Time.deltaTime);
    }

    //bullet layer only collides with enemy layer
    //deals damage to hit enemy
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        {
            if (radius == 1)
            {
                if (collided == false)
                {
                    collided = true;
                    rb.linearVelocity = new Vector2(0, 0);
                    StartCoroutine(Explosion());
                }
            }
            else //not explosion, casual hitting
            {
                if (collided == false)
                {
                    collided = true;
                    other.gameObject.GetComponent<EnemyHealth>().TakeDamage(bulletDamage);
                    if (UndeadChance >= Random.Range(1, 101))
                    {
                        other.gameObject.GetComponent<EnemyHealth>().UndeadMark(skeletonTime, skeletonHealth);
                    }

                    Destroy(gameObject);
                }
                
            }
        }
    }

    private IEnumerator Explosion()
    {
        //explosion animation
        anim.SetTrigger("Explode");

        //Damage Part
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, radius, (Vector2)
            transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit2D hit = hits[i];

                //get's the enemy's movement components, save as em
                EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
                health.TakeDamage(bulletDamage);

                if (UndeadChance >= Random.Range(1, 101))
                {
                    health.UndeadMark(skeletonTime, skeletonHealth);
                }
            }
        }

        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
