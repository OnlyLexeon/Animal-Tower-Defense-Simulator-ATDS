using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleAudio : MonoBehaviour
{
    [SerializeField] private bool _toggleMusic, _toggleEffects;

    public Image image;
    public Sprite sr1;
    public Sprite sr2;

    //true = audio playing (not muted)
    private bool state = true;

    public void ChangeSprite()
    {
        state = !state;

        if (state == false)
        {
            image.GetComponent<Image>().sprite = sr2;
        }
        if (state == true)
        {
            image.GetComponent<Image>().sprite = sr1;
        }
    }

    void Start()
    {
        image.GetComponent<Image>().sprite = sr1;
    }

    public void Toggle()
    {
        if(_toggleEffects) 
        {
            SoundManager.Instance.ToggleEffects();
            ChangeSprite();
        }
        if (_toggleMusic)
        {
            SoundManager.Instance.ToggleMusic();
            ChangeSprite();
        }
    }

    public void SkipSong()
    {
        SoundManager.Instance.SkipSong();
    }
}
