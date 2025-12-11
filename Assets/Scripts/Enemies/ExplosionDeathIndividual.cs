using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionDeathIndividual : MonoBehaviour
{
    [SerializeField] public AudioClip clip;
    [SerializeField] public GameObject circle;
    private void Awake()
    { 
        SoundManager.Instance.PlaySound(clip);

        //change position for every explosion
        Vector3 movePosition = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
        transform.position += movePosition;

        //change scale for every explosion
        float randomSize = Random.Range(-1f, 3f);
        circle.transform.localScale += new Vector3(randomSize, randomSize, 0);
    }
}
