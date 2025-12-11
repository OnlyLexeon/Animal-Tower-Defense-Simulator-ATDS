using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Announcer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI announceText;
    [SerializeField] private TextMeshProUGUI regenText;
    [SerializeField] private TextMeshProUGUI waveText;

    [SerializeField] private Animator animAnnounce;
    [SerializeField] private Animator animRegen;
    [SerializeField] private Animator animWave;

    [SerializeField] private AudioClip nullClip;
    [SerializeField] private AudioClip regenClip;
    [SerializeField] private AudioClip waveClip;

    //main
    public static Announcer main;

    private void Awake()
    {
        main = this;
    }

    public void Announce(string Announcement)
    {
        announceText.text = Announcement;
        SoundManager.Instance.PlaySound(nullClip);
        animAnnounce.SetTrigger("Announce");
    }

    public void Regen(string Announcement)
    {
        regenText.text = Announcement;
        SoundManager.Instance.PlaySound(regenClip);
        animRegen.SetTrigger("Announce");
    }

    public void Wave(string Announcement)
    {
        waveText.text = Announcement;
        SoundManager.Instance.PlaySound(waveClip);
        animWave.SetTrigger("Announce");
    }
}
