using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour

{
    [SerializeField] GameObject Shop;

    bool isShopOpen = false;

    public void ToggleShop()
    {
        isShopOpen = !isShopOpen;

        if (isShopOpen == true)
        {
            Shop.SetActive(true);
        }
        if (isShopOpen == false)
        {
            Shop.SetActive(false);
        }

        ShopSystem.instance.SavePurchase();
    }
}
