using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ClickSound : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioClip click;

    public void OnMouseDown()
    {
        SoundManager.Instance.PlaySound(click);
    }
}
