using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class IceSniperBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool bulletHit = false;
    [SerializeField] LayerMask enemyMask;
    [SerializeField] GameObject explode;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed = 45f;
    [SerializeField] public int bulletDamage;
    [SerializeField] public float freezeTime;
    [SerializeField] public float radius;

    private Transform target;


    private void Awake()
    {
        Destroy(gameObject, 3f);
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

        Vector2 direction = (target.position - transform.position).normalized;

        rb.linearVelocity = direction * bulletSpeed;
    }

    //bullet layer only collides with enemy layer
    //deals damage to hit enemy
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (bulletHit) return;

        bulletHit = true;
        if (other.gameObject.GetComponent<EnemyHealth>() != null && other.gameObject.GetComponent<EnemyMovement>() != null)
        {
            other.gameObject.GetComponent<EnemyHealth>().TakeDamage(bulletDamage);
            other.gameObject.GetComponent<EnemyMovement>().freeze(freezeTime);

            Destroy(gameObject);

            if (radius > 0)
            {
                rb.linearVelocity = new Vector2(0, 0);
                StartCoroutine(Explosion());
            }
        }
    }

    private IEnumerator Explosion()
    {
        explode.SetActive(true);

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
                movement.freeze(freezeTime);
            }
        }

        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
