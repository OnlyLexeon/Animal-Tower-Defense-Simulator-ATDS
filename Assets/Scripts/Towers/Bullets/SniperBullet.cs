using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SniperBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool bulletHit = false;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed = 45f;
    [SerializeField] public int bulletDamage;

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

        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        {
            bulletHit = true;
            other.gameObject.GetComponent<EnemyHealth>().TakeDamage(bulletDamage);
            Destroy(gameObject);
        }
    }
}
