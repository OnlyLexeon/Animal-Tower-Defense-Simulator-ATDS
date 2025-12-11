using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private GameObject gameover;

    //main
    public static PlayerDamage main;
    private void Awake()
    {
        main = this;
    }

    public void TookDamage()
    {
        anim.SetTrigger("TookDamage");

        //if speed is NOT locked, do timescale = 1
        if (!Speed.isLocked)
        { Time.timeScale = 1f; }

        AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
        SoundManager.Instance.PlaySound(clip);

        if (LevelManager.main.health <= 0)
        {
            gameover.SetActive(true);
            GameOver.main.CallGameOver();
        }
        else
        {
            StartCoroutine(CameraMovement.main.Shake(0.25f, 0.1f));
        }
    }
}
