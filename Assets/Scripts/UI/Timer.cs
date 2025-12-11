using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static UnityEngine.Rendering.DebugUI;

public class Timer : MonoBehaviour
{
    public static Timer instance;

    public GameObject image;
    public GameObject text;
    public TextMeshProUGUI time;
    public Animator anim;
    public AudioClip clip;

    private void Start()
    {
        instance = this;
    }

    public void StartTimer()
    {
        image.SetActive(true);
        text.SetActive(true);
        StartCoroutine(TimerCount());
    }

    //this will be triggered every second
    public IEnumerator TimerCount()
    {
        for (int i = 0; i < 5; i++) 
        {
            SoundManager.Instance.PlaySound(clip);

            int value = 5 - i;
            time.text = "0:0" + value.ToString();
            anim.SetTrigger("Timer");

            yield return new WaitForSeconds(1f);

            if (value == 1)
            {
                image.SetActive(false);
                text.SetActive(false);
            }
        }
    }
}
