using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.EventSystems;
using System.Buffers.Text;

public class Skeleton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    //for hits
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] Slider healthSlider;

    //sounds
    [SerializeField] private AudioClip[] spawns;
    [SerializeField] private AudioClip[] damage;
    [SerializeField] private AudioClip death;
    [SerializeField] private AudioClip shootSound;

    [Header("Attribute")]
    [SerializeField] public float targetRange;
    [SerializeField] private float bulletsPerSecond;
    [SerializeField] public int skeletonHP;
    [SerializeField] public int baseHP;
    [SerializeField] public int skeletonTime;

    //STUN ATTRIBUTE
    [Header("Conditions")]
    [SerializeField] public TowerStunned TowerStunned;


    private void Start()
    {
        //health
        healthSlider.maxValue = skeletonHP;

        //set base hp to compare for decay
        baseHP = skeletonHP;

        //playing spawning sound
        AudioClip clip = spawns[UnityEngine.Random.Range(0, spawns.Length)];
        SoundManager.Instance.PlaySound(clip);

        //kills itself after time runs out
        Destroy(gameObject, skeletonTime);

        //slowly take damage every 3 seconds
        StartCoroutine(TimeDamage());
    }
    private void OnGUI()
    {
        healthSlider.value = skeletonHP;

        float t = Time.deltaTime / 1f;
        healthSlider.value = Mathf.Lerp(healthSlider.value, skeletonHP, t);
    }

    private Transform target;
    private float timeUntilFire;
    private bool isDestroyed = false;

    //if no target? find target
    private void Update()
    {
        //cooldown
        timeUntilFire += Time.deltaTime;

        if (target == null)
        {
            FindTarget();
            return;
        }
        //if got target, rotate
        if (!TowerStunned.stunned) RotateTowardsTarget();

        //check target, if not in range, stop targeting
        if (!CheckTargetIsInRange())
        {
            target = null;
        }
        else //if enemy, shoot depending on time
        {
            if (timeUntilFire >= 1f / bulletsPerSecond)
            {
                if (!TowerStunned.stunned) Shoot();
                timeUntilFire = 0f;
            }
        }

        //skelee dies
        if (skeletonHP <= 0 && !isDestroyed)
        {
            //playing death sound
            SoundManager.Instance.PlaySound(death);

            isDestroyed = true;
            Destroy(gameObject);
        }
    }

    //shooting
    private void Shoot()
    {
        //bulletObj starts from firing position, towards target
        GameObject bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        Bullet bulletScript = bulletObj.GetComponent<Bullet>();
        bulletScript.SetTarget(target);

        //shoot sound
        SoundManager.Instance.PlaySoundPitched(shootSound);
    }

    //target finding
    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, enemyMask);

        if (hits.Length > 0)
        {
            target = hits[0].transform;
        }
    }

    //if not in range, stop targeting
    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(target.position, transform.position) <= targetRange;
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

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<EnemyHealth>() != null)
        {
            //play audio
            AudioClip clip = damage[UnityEngine.Random.Range(0, damage.Length)];

            //temp var, damage enemy first then skeleton
            int hitPoints = other.gameObject.GetComponent<EnemyHealth>().hitPoints;
            if (skeletonHP > 0) other.gameObject.GetComponent<EnemyHealth>().TakeDamage(skeletonHP);
            skeletonHP -= hitPoints;

        }
    }

    private IEnumerator TimeDamage()
    {
        yield return new WaitForSeconds(2);
        skeletonHP--;
        StartCoroutine(TimeDamage());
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