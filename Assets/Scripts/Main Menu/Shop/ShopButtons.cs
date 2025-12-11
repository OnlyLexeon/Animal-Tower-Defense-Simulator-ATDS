using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopButtons : MonoBehaviour
{
    public static ShopButtons instance;

    [Header("Buttons")]
    public GameObject buttons;
    public GameObject[] button;

    private void Start()
    {
        buttonsToArray();
        
        HideShop();
    }

    public void buttonsToArray()
    {
        int childCount = buttons.transform.childCount;
        button = new GameObject[childCount];
        for (int i = 0; i < childCount; i++)
        {
            button[i] = buttons.transform.GetChild(i).gameObject;
        }
    }

    //inventory code
    //Fox = 0 Cat = 3
    //Bee = 1, Squirrel = 2, Rest > 3
    //shop code
    //Bee = 0, Rest > 1
    public void HideShop()
    {
        if (ShopSystem.instance.hasBee == true) button[0].gameObject.SetActive(false);
        if (ShopSystem.instance.hasSquirrel == true) button[1].gameObject.SetActive(false);
        if (ShopSystem.instance.hasPorcupine == true) button[2].gameObject.SetActive(false);
        if (ShopSystem.instance.hasSalamander == true) button[3].gameObject.SetActive(false);
        if (ShopSystem.instance.hasBearzooka == true) button[4].gameObject.SetActive(false);
        if (ShopSystem.instance.hasGoatmancer == true) button[5].gameObject.SetActive(false);
        if (ShopSystem.instance.hasCapybara == true) button[6].gameObject.SetActive(false);
        if (ShopSystem.instance.hasCow == true) button[7].gameObject.SetActive(false);
        if (ShopSystem.instance.hasOwl == true) button[8].gameObject.SetActive(false);
        if (ShopSystem.instance.hasMantis == true) button[9].gameObject.SetActive(false);
        if (ShopSystem.instance.hasWebber == true) button[10].gameObject.SetActive(false);
    }
}
