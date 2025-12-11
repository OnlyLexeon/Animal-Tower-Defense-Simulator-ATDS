using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TMPro.Examples;

public class EquipButtons : MonoBehaviour
{
    [SerializeField] private AudioClip equipSound;
    [SerializeField] public Image image;
    [SerializeField] public Sprite sr1;
    [SerializeField] public Sprite sr2;
    [SerializeField] public TextMeshProUGUI text;
    [SerializeField] public GameObject equippedText;

    public static EquipButtons Instance;
    public bool isEquipped = false;

    private void Start()
    {
        Instance = this;

        //equip
        if (isEquipped)
        {
            image.GetComponent<Image>().sprite = sr2;
            text.text = "Unequip";
            equippedText.SetActive(true);
        }
        //unequip
        if (!isEquipped)
        {
            image.GetComponent<Image>().sprite = sr1;
            text.text = "Equip";
            equippedText.SetActive(false);
        }
    }

    public void ToggleEquip(int towerNumber)
    {
        isEquipped = !isEquipped;

        //equip
        if (isEquipped)
        {
            //if its false that tower limit reached, let em equip
            if (!EquipSystem.Instance.hasTowerLimitReached())
            {
                image.GetComponent<Image>().sprite = sr2;
                text.text = "Unequip";
                EquipSystem.Instance.EquipTower(towerNumber);
                equippedText.SetActive(true);

                SoundManager.Instance.PlaySound(equipSound);
            }
            else
            {
                Announcer.main.Announce("Max Towers Equipped!");
                isEquipped = !isEquipped;
                return;
            }
        }

        //unequip
        if (!isEquipped)
        {
            {
                image.GetComponent<Image>().sprite = sr1;
                text.text = "Equip";
                EquipSystem.Instance.UnequipTower(towerNumber);
                equippedText.SetActive(false);
            }    
        }

        EquipSystem.Instance.SaveData();
    }
}
