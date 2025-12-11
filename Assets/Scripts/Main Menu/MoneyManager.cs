using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;
    [SerializeField] private int MoneyAmount;
    [SerializeField] private int PlayerStartingCash = 100;
    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        Instance = this;

        if (!PlayerPrefs.HasKey("MoneyAmount")) MoneyAmount = PlayerStartingCash;
        else MoneyAmount = PlayerPrefs.GetInt("MoneyAmount");

        UpdateCurrency();
    }

    public void IncreaseMoney(int amount)
    {
        MoneyAmount += amount;
        UpdateCurrency();
    }

    public void DecreaseMoney(int amount)
    {
        MoneyAmount -= amount;
        UpdateCurrency();
    }

    public bool EnoughMoney(int amount)
    {
        if (MoneyAmount < amount)
        {
            return false;
        }
        else
        {
            return true;
        }
    }    

    public void UpdateCurrency()
    {
        //Display
        if (MoneyAmount < 1000) text.text = MoneyAmount.ToString();
        else
        {
            int upperHalf, lowerHalf;
            upperHalf = MoneyAmount/1000;
            lowerHalf = MoneyAmount%1000;

            text.text = upperHalf.ToString() + "," + lowerHalf.ToString("000");
        }

        //Save it to player pref
        PlayerPrefs.SetInt("MoneyAmount", MoneyAmount);
    }
}
