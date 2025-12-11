using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TMPro.Examples;

public class BuyButtons : MonoBehaviour
{
    [SerializeField] private AudioClip equipSound;
    [SerializeField] private GameObject inventoryButtonToEnable;
    [SerializeField] private GameObject shopButtonTodisable;
    [SerializeField] public int towerNumber;

    public static BuyButtons Instance;

    private void Start()
    {
        Instance = this;
    }

    public void Buy(int price)
    {
        //if enough money, buy
        if (MoneyManager.Instance.EnoughMoney(price))
        {
            MoneyManager.Instance.DecreaseMoney(price);
            SoundManager.Instance.PlaySound(equipSound);

            inventoryButtonToEnable.SetActive(true);
            shopButtonTodisable.SetActive(false);

            ShopSystem.instance.SetTrue(towerNumber);

            //+1 Purchase in shop
            if (QuestsData.instance != null) QuestsData.instance.UpdateQuestProgress(Quest.QuestType.Purchase, 1);

            Hide(towerNumber);
        }
        else
        {
            Announcer.main.Announce("Not Enough Money!");
        }

        ShopSystem.instance.SavePurchase();
        MoneyManager.Instance.UpdateCurrency();
    }

    public void Hide(int towerToHide)
    {
        ShopDisplayPanel.instance.HideSelectedStuff(towerToHide);
    }
}
