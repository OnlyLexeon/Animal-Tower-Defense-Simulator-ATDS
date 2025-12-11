using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;

public class Shooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioClip bulletShoot;
    [SerializeField] private LayerMask towerMask;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firingPoint;

    [Header("Attributes")]
    [SerializeField] private float targetRange;
    [SerializeField] private float timeBetweenShoot;

    private float timeBetweenAbility = 0;
    private Transform target;

    private void Awake()
    {
        timeBetweenAbility = timeBetweenShoot;
    }

    public void Update()
    {
        if (timeBetweenAbility <= 0)
        {
            Shoot();
            timeBetweenAbility = timeBetweenShoot;
        }
        else
        {
            timeBetweenAbility -= Time.deltaTime;
        }
    }

    private void Shoot()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
        transform.position, 0f, towerMask);

        if (hits.Length > 0)
        {
            target = hits[Random.Range(0, hits.Length)].transform;
            ShootBullet(target);
        }
    }

    private void ShootBullet(Transform _target)
    {
        //bulletObj starts from firing position, towards target
        GameObject bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
        MafiaBossBullet bulletScript = bulletObj.GetComponent<MafiaBossBullet>();
        bulletScript.SetTarget(_target);

        SoundManager.Instance.PlaySound(bulletShoot);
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
