using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopLoader : MonoBehaviour
{
    [Header("Buttons")]
    public GameObject buttons;
    public GameObject[] button;

    private int[] towersToLoad;

    void Start()
    {
        buttonsToArray();
        LoadShop();

        if (LevelManager.main.demo)
        {
            arrayActive();
        }
    }

    public void LoadShop()
    {
        towersToLoad = EquipSystem.Instance.towersEquipped;

        for (int i = 0; i < towersToLoad.Length; i++)
        {
            if (towersToLoad[i] != -1) button[towersToLoad[i]].SetActive(true);
        }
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

    public void arrayActive()
    {
        for (int i = 0; i <  button.Length; i++)
        {
            button[i].SetActive(true);
        }
    }
}
