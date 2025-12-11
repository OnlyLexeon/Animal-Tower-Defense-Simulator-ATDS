using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryMenu : MonoBehaviour

{
    [SerializeField] GameObject Inventory;
    [SerializeField] TextMeshProUGUI towersSelected;

    bool isInventoryOpen = false;

    private void Update()
    {
        towersSelected.text = "Towers Selected: " + EquipSystem.Instance.numberOfTowersEquipped + "/" + EquipSystem.Instance.towerLimit;
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;

        if (isInventoryOpen == true)
        {
            Inventory.SetActive(true);
        }
        if (isInventoryOpen == false)
        {
            Inventory.SetActive(false);
        }
        
        EquipSystem.Instance.SaveData();
    }
}
