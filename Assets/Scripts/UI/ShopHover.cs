using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShopHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private AudioClip click;
    [SerializeField] private GameObject desc;

    public void OnPointerEnter(PointerEventData eventData)
    {
        desc.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        desc.SetActive(false);
    }

    public void OnClick()
    {
        SoundManager.Instance.PlaySound(click);
    }
}
