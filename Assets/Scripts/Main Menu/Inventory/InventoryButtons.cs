using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryButtons : MonoBehaviour
{
    public static InventoryButtons instance;

    [Header("Buttons")]
    public GameObject buttons;
    public GameObject[] button;

    private void Start()
    {
        buttonsToArray();

        RevealShopToInventory();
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
    public void RevealShopToInventory()
    {
        if (ShopSystem.instance.hasBee == true) button[1].gameObject.SetActive(true);
        if (ShopSystem.instance.hasSquirrel == true) button[2].gameObject.SetActive(true);
        if (ShopSystem.instance.hasPorcupine == true) button[4].gameObject.SetActive(true);
        if (ShopSystem.instance.hasSalamander == true) button[5].gameObject.SetActive(true);
        if (ShopSystem.instance.hasBearzooka == true) button[6].gameObject.SetActive(true);
        if (ShopSystem.instance.hasGoatmancer == true) button[7].gameObject.SetActive(true);
        if (ShopSystem.instance.hasCapybara == true) button[8].gameObject.SetActive(true);
        if (ShopSystem.instance.hasCow == true) button[9].gameObject.SetActive(true);
        if (ShopSystem.instance.hasOwl == true) button[10].gameObject.SetActive(true);
        if (ShopSystem.instance.hasMantis == true) button[11].gameObject.SetActive(true);
        if (ShopSystem.instance.hasWebber == true) button[12].gameObject.SetActive(true);
    }
}
