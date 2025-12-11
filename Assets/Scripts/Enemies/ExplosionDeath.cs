using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionDeath : MonoBehaviour
{
    public GameObject explosion;
    [SerializeField] public int numOfExplosions;
    [SerializeField] public float timebetween;

    private void Awake()
    {
        StartCoroutine(Explosions());
    }

    public IEnumerator Explosions()
    {
        for (int i =0; i < numOfExplosions; i++) 
        {
            Instantiate(explosion, transform.position, Quaternion.identity);

            yield return new WaitForSeconds(timebetween);
        }
    }
}
