using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplayPanel : MonoBehaviour
{
    public static InventoryDisplayPanel main;

    [Header("Display")]
    public GameObject display;
    public GameObject[] icon;
    
    [Header("Description")]
    public GameObject description;
    public GameObject[] text;

    [Header("Buttons")]
    public GameObject buttons;
    public GameObject[] button;

    private int[] towersToEquip;

    //select towers
    private void Start()
    {
        main = this;

        displayToArray();
        descriptionToArray();
        buttonsToArray();

        SetEquip();
    }

    public void SetEquip()
    {
        towersToEquip = EquipSystem.Instance.towersEquipped;

        for (int i = 0; i < towersToEquip.Length; i++)
        {
            if (towersToEquip[i] == -1) return;
            
            EquipButtons isEquipped = button[towersToEquip[i]].GetComponentInChildren<EquipButtons>();
            isEquipped.isEquipped = true;

            //equip
            if (isEquipped)
            {
                isEquipped.image.GetComponent<Image>().sprite = isEquipped.sr2;
                isEquipped.text.text = "Unequip";
                isEquipped.equippedText.SetActive(true);
            }
        }

        for (int i = 0; i < icon.Length; i++)
        {
            icon[i].SetActive(false);
        }
        for (int i = 0; i < text.Length; i++)
        {
            text[i].SetActive(false);
        }
        for (int i = 0; i < button.Length; i++)
        {
            button[i].SetActive(false);
        }
    }

    public void SetUnequip()
    {
        for (int i = 0; i < button.Length; i++)
        {
            EquipButtons isEquipped = button[i].GetComponentInChildren<EquipButtons>();
            isEquipped.isEquipped = false;

            //equip
            if (isEquipped)
            {
                isEquipped.image.GetComponent<Image>().sprite = isEquipped.sr1;
                isEquipped.text.text = "Equip";
                isEquipped.equippedText.SetActive(false);
            }
        }
    }

    public void TowerSelect(int towerNumber)
    {
        int selectedTower = towerNumber;

        for (int i = 0; i < icon.Length; i++)
        {
            icon[i].SetActive(false);
        }
        for (int i = 0; i < text.Length; i++)
        {
            text[i].SetActive(false);
        }
        for (int i = 0; i < button.Length; i++)
        {
            button[i].SetActive(false);
        }

        DisplaySelectedStuff(selectedTower);
    }

    public void DisplaySelectedStuff(int selectedTower)
    {
        text[selectedTower].SetActive(true);
        icon[selectedTower].SetActive(true);
        button[selectedTower].SetActive(true);
    }


    public void displayToArray()
    {
        int childCount = display.transform.childCount;
        icon = new GameObject[childCount];
        for (int i = 0; i < childCount; i++)
        {
            icon[i] = display.transform.GetChild(i).gameObject;
        }
    }

    public void descriptionToArray()
    {
        int childCount = description.transform.childCount;
        text = new GameObject[childCount];
        for (int i = 0; i < childCount; i++)
        {
            text[i] = description.transform.GetChild(i).gameObject;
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
}
