using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerStunned : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] public bool stunned;
    [SerializeField] public float stunnedFor;
    [SerializeField] public float stunLimit;

    [Header("References")]
    [SerializeField] public GameObject stunnedImage;

    private void Start()
    {
        stunned = false;
    }

    private void Update()
    {
        if(stunnedFor > 0)
        {
            CheckStunTime();
        }
        else
        {
            stunnedImage.SetActive(false);
            stunned = false;
            stunLimit = 0;
        }
    }

    //updates the speed for slowdown or stun towers
    public void SetStunned(float stunTime)
    {
        stunned = true;
        stunnedFor += stunTime;

        if (stunLimit < stunTime) stunLimit = stunTime;
        if (stunnedFor >= stunLimit) stunnedFor = stunLimit;
        
        stunnedImage.SetActive(true);
    }

    public void CheckStunTime()
    {
        stunnedFor -= Time.deltaTime;
    }
}
