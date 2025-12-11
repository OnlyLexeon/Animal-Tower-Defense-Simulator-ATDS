using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MafiaBossBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask towerMask;
    [SerializeField] private Transform bulletRotationPoint;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float stunTime;

    private Transform target;
    bool collided = false;

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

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
        if (!target) return;

        RotateTowardsTarget();

        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * bulletSpeed;
    }

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y,
            target.position.x - transform.position.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        bulletRotationPoint.rotation = Quaternion.RotateTowards(bulletRotationPoint.rotation, targetRotation, 4200f * Time.deltaTime);   
    }


    //bullet layer only collides with enemy layer
    //deals damage to hit enemy
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (collided) return;
        
        if (other.gameObject.GetComponent<TowerStunned>() != null)
        { 
            collided = true;

            other.gameObject.GetComponent<TowerStunned>().SetStunned(stunTime);

            Destroy(gameObject);
        }
            
    }
}
