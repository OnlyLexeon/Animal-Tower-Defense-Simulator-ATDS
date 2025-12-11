using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Interact : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Tick for:")]
    [SerializeField] private bool Sound;
    [SerializeField] private bool Hover;

    private float timeUntilSound = 0f;
    private float soundLimiter = 0.25f;
    private bool soundAvailable = true;

    [SerializeField] AudioClip clip;
    [SerializeField] Animator anim;

    private void Update()
    {
        timeUntilSound += Time.deltaTime;
        if (timeUntilSound >= soundLimiter)
        {
            soundAvailable = true;
            timeUntilSound = 0f;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (soundAvailable)
        {
            if (Hover) anim.SetTrigger("Enter");
            if (Sound) SoundManager.Instance.PlaySound(clip);

            soundAvailable = false;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (Hover)
            anim.SetTrigger("Exit");
    }

}
