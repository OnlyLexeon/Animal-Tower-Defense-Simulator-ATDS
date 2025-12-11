using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;

public class ArrowPath : MonoBehaviour
{
    //moves our enemy around
    [Header("References")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] private float moveSpeed;

    //points to move to
    private Transform target;
    private int pathIndex = 0;

    private void Start()
    {
        moveSpeed = 10f;
        target = LevelManager.main.path[pathIndex];
    }
    
    //check distance, once enemy reaches to path point, changes target point
    private void Update()
    {
        RotateTowardsTarget();

        if (Vector2.Distance(target.position, transform.position) <= 0.1f)
        {
            //once near a path point, change path index until End
            pathIndex++;
            
            //if the index is the path's end, lose player health
            if (pathIndex == LevelManager.main.path.Length)
            {
                Destroy(gameObject);

                return;
            }
            else
            {
                target = LevelManager.main.path[pathIndex];
            } //changes target of enemy
        }
    }

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y, target.position.x - transform.position.x)
            * Mathf.Rad2Deg + 180;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        transform.rotation = targetRotation;
    }

    //move rigidbody, direction will always go 0~1
    private void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;

        //enemy moves to next element
        rb.linearVelocity = direction * moveSpeed;
    }
}
