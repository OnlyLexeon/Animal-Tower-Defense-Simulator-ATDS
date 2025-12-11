using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Stunner : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float targetRange;
    [SerializeField] private float stunTime;
    [SerializeField] private LayerMask towerMask;
    [SerializeField] AudioClip stunSound;
    [Header("EffectType")]
    [SerializeField] Animator anim;
    [SerializeField] GameObject stunPrefab;

    public void Stun()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetRange, (Vector2)
            transform.position, 0f, towerMask);

        //shock sound
        SoundManager.Instance.PlaySound(stunSound);

        //trigger attack animation, sets it to true
        if (anim != null ) anim.SetTrigger("Shock");
        if (stunPrefab != null)
        {
            GameObject effect = Instantiate(stunPrefab, transform.position, Quaternion.identity);
        }

        if (hits.Length > 0)
        {
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit2D hit = hits[i];

                //get's the enemy's movement components, save as em
                TowerStunned tower = hit.transform.GetComponent<TowerStunned>();
                if (tower != null)
                {
                    tower.SetStunned(stunTime);
                }
            }
        }
    }

}
