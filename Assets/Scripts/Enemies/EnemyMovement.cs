using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    //moves our enemy around
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] public bool flight;
    [SerializeField] private Sprite cocoonSprite;
    private Sprite originalSprite;

    [Header("Debuffs")]
    [SerializeField] public GameObject slowedMark;
    [SerializeField] public GameObject frozenMark;

    [Header("Attributes")]
    [SerializeField] public float moveSpeed = 2.0f;

    [Header("Conditions")]
    [SerializeField] private float slowedFor = 0f;
    [SerializeField] private float highestSlowedFor = 0f;
    [SerializeField] public float existTime = 0f;
    [SerializeField] public bool isPushed = false;
    [SerializeField] public bool isFrozen = false;
    [SerializeField] public bool isCocooned = false;
    [SerializeField] public bool hasCocooned = false;

    //points to move to
    public Transform target;
    public int pathIndex = 0;

    private float baseSpeed;

    private void Start()
    {
        originalSprite = sr.sprite;

        baseSpeed = moveSpeed;
        if (target == null) target = LevelManager.main.path[pathIndex];

        if (flight) target = LevelManager.main.jetpackLastPoint;
    }
    
    //check distance, once enemy reaches to path point, changes target point
    private void Update()
    {
        RotateTowardsTarget();
        ExistanceCalculator();

        //if being CC'ed, dont calculate slow ;3
        bool beingCCed = false;
        if (isPushed) beingCCed = true;
        else if (isFrozen) beingCCed = true;
        else if (isCocooned) beingCCed = true;
        else beingCCed = false;
        if (!beingCCed)
        {
            SlowCalculator();
            //prevent moveSpeed from dropping below 50%
            if (moveSpeed < baseSpeed / 2) moveSpeed = baseSpeed / 2;
        }

        if (Vector2.Distance(target.position, transform.position) <= 0.1f)
        {
            //once near a path point, change path index until End
            pathIndex++;

            if (!flight)
            {
                existTime += 100f;
                UpdateForLand();
            }
            if (flight) 
            {
                existTime += 500f;
                UpdateForFlight();
            }
            
        }
    }

    public void UpdateForFlight()
    {
        //if the index is the path's end, lose player health
        if (pathIndex == 2)
        {
            if ((gameObject.GetComponent<EnemyHealth>() != null && gameObject.GetComponent<EnemyHealth>().minusEnemiesAlive))
            {
                EnemySpawner.onEnemyDestroy.Invoke();
                LevelSpawner.onEnemyDestroy.Invoke();
            }

            //player HP minus
            LevelManager.main.TakeDamage(gameObject.GetComponent<EnemyHealth>().hitPoints);

            Destroy(gameObject);

            //play animation when player takes damage
            PlayerDamage.main.TookDamage();

            return;
        }
        else
        {
            target = LevelManager.main.path[LevelManager.main.path.Length - 1];
        } //changes target of enemy
    }

    public void UpdateForLand()
    {
        //if the index is the path's end, lose player health
        if (pathIndex == LevelManager.main.path.Length)
        {
            if ((gameObject.GetComponent<EnemyHealth>() != null && gameObject.GetComponent<EnemyHealth>().minusEnemiesAlive))
            {
                EnemySpawner.onEnemyDestroy.Invoke();
                LevelSpawner.onEnemyDestroy.Invoke();
            }

            //player HP minus
            LevelManager.main.TakeDamage(gameObject.GetComponent<EnemyHealth>().hitPoints);

            Destroy(gameObject);

            //play animation when player takes damage
            PlayerDamage.main.TookDamage();

            return;
        }
        else
        {
            target = LevelManager.main.path[pathIndex];
        } //changes target of enemy
    }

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

    //move rigidbody, direction will always go 0~1
    private void FixedUpdate()
    {
        if (isCocooned || isFrozen)
        {
            // Stop movement if cocooned
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        //enemy moves to next element
        rb.linearVelocity = direction * moveSpeed;
    }

    //updates the speed for slowdown or stun towers
    public void UpdateSpeed(float slowPercentage, float slowTime)
    {
        //flying enemies unaffected by bullshit
        if (!flight)
        {
            moveSpeed *= (slowPercentage/100);
            slowedFor += slowTime;

            //add a cap for the slowed enemies
            if (highestSlowedFor < slowTime) highestSlowedFor = slowTime;
            if (slowedFor >= highestSlowedFor) slowedFor = highestSlowedFor;
        }
    }

    //slow
    public void SlowCalculator()
    {
        if (slowedFor > 0)
        {
            slowedMark.SetActive(true);
            slowedFor -= Time.deltaTime;
        }
        if (slowedFor <= 0) ResetSpeed();
    }
    public void ResetSpeed()
    {
        slowedMark.SetActive(false);
        moveSpeed = baseSpeed;
    }

    //existance
    public void ExistanceCalculator()
    {
        existTime += Time.unscaledDeltaTime;
    }

    //pushing
    public void push(float strength, float time)
    {
        StartCoroutine(doPush(strength, time));
    }
    public IEnumerator doPush(float strength, float time)
    {
        if (!flight)
        {
            isPushed = true;
            moveSpeed = -strength;

            yield return new WaitForSeconds(time);
            unpush();
        }
    }
    public void unpush()
    {
        isPushed = false;
    }

    //freezing
    public void freeze(float time)
    {
        StartCoroutine(doFreeze(time));
    }

    private IEnumerator doFreeze(float time)
    {
        if (!flight)
        {
            isFrozen = true;

            yield return new WaitForSeconds(time);
            unfreeze();
        }
    }

    private void unfreeze()
    {
        isFrozen = false;
    }

    //Cocoon
    public bool getCocooned(float time)
    {
        if (hasCocooned || flight) return false;
        else
        {
            isCocooned = true;
            hasCocooned = true;
            StartCoroutine(cocooned(time));
            return true;
        }
    }

    private IEnumerator cocooned(float time)
    {
        sr.sprite = cocoonSprite;
        yield return new WaitForSeconds(time);
        uncocooned();
    }

    private void uncocooned()
    {
        isCocooned = false;
        sr.sprite = originalSprite;
    }

}
