using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject ExplosionPrefab;
    [SerializeField] private Transform bulletRotationPoint;
    [SerializeField] private AudioClip clip;

    [Header("Attributes")]
    [SerializeField] private float bulletSpeed;
    [SerializeField] public int explosionDamage;
    [SerializeField] public float explosionRadius;

    private Transform target;
    bool collided = false;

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
        bulletSpeed += 0.25f;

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
        //size of rocket
        ExplosionPrefab.transform.localScale = new Vector3(explosionRadius * 10f, explosionRadius * 10f, 0);

        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        { 
            if (collided == false)
            {
                collided = true;
               rb.linearVelocity = new Vector2 (0, 0);
               StartCoroutine(Explosion());
            }
        }
            
    }

    private IEnumerator Explosion()
    {
        //explosion animation
        anim.SetTrigger("Explode");

        //Sound
        SoundManager.Instance.PlaySoundPitched(clip);

        //Damage Part
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, explosionRadius, (Vector2)
            transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit2D hit = hits[i];

                //get's the enemy's movement components, save as em
                EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
                health.TakeDamage(explosionDamage);
            }
        }

        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
