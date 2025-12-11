using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipSystem : MonoBehaviour
{
    public static EquipSystem Instance;
    [Header("References")]
    [SerializeField] public int numberOfTowersEquipped;
    [SerializeField] public int[] towersEquipped;
    [SerializeField] public int towerLimit = 6;

    private void Start()
    {
        //Make this thing forever baby
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        //start of the game
        numberOfTowersEquipped = 0;
        towerLimit = 6;
        towersEquipped = new int[towerLimit];

        Update1Point4Reset();

        LoadData();
    }

    public void Update1Point4Reset()
    {
        if (!PlayerPrefs.HasKey("Update1Point4Reset"))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("Update1Point4Reset", 1);
            
        }
    }

    public void ClearEquipped()
    {
        EquipSystem.Instance.numberOfTowersEquipped = 0;

        for (int i = 0; i < towersEquipped.Length; i++) 
        {
            towersEquipped[i] = -1;    
        }

        InventoryDisplayPanel.main.SetUnequip();
    }

    public bool hasTowerLimitReached()
    {
        if (numberOfTowersEquipped >= towerLimit)
        {
            return true;
        }
        else return false;
    }

    public void EquipTower(int towerNumber)
    {
        //has tower been equipped before?
        for (int i = 0; i < towerLimit; i++) 
        {
            if (towersEquipped[i] == towerNumber)
            {
                //if tower is already equipped, return
                return;
            }
        }
        
        //got room for a tower? proceed
        if (numberOfTowersEquipped < towerLimit)
        {
            //checks every slot
            for (int i = 0; i < towerLimit; i++)
            {
                //if there's an empty slot, replace it with selected tower
                if (towersEquipped[i] == -1)
                {
                    towersEquipped[i] = towerNumber;
                    numberOfTowersEquipped++;
                    return;
                }
            } 
        }
        else
        {
            //if slots are full, return
            Announcer.main.Announce("Max Towers Equipped!");
            return;
        }
    }

    public void UnequipTower(int towerNumber)
    {
        for (int i =0; i < towerLimit; i++)
        {
            if (towersEquipped[i] == towerNumber)
            {
                towersEquipped[i] = -1;
                numberOfTowersEquipped--;
                return;
            }
        }
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("Slot1", towersEquipped[0]);
        PlayerPrefs.SetInt("Slot2", towersEquipped[1]);
        PlayerPrefs.SetInt("Slot3", towersEquipped[2]);
        PlayerPrefs.SetInt("Slot4", towersEquipped[3]);
        PlayerPrefs.SetInt("Slot5", towersEquipped[4]);
        PlayerPrefs.SetInt("Slot6", towersEquipped[5]);
    }

    public void LoadData()
    {
        if (!PlayerPrefs.HasKey("Slot1")) PlayerPrefs.SetInt("Slot1", -1);
        if (!PlayerPrefs.HasKey("Slot2")) PlayerPrefs.SetInt("Slot2", -1);
        if (!PlayerPrefs.HasKey("Slot3")) PlayerPrefs.SetInt("Slot3", -1);
        if (!PlayerPrefs.HasKey("Slot4")) PlayerPrefs.SetInt("Slot4", -1);
        if (!PlayerPrefs.HasKey("Slot5")) PlayerPrefs.SetInt("Slot5", -1);
        if (!PlayerPrefs.HasKey("Slot6")) PlayerPrefs.SetInt("Slot6", -1);

        towersEquipped[0] = PlayerPrefs.GetInt("Slot1");
        towersEquipped[1] = PlayerPrefs.GetInt("Slot2");
        towersEquipped[2] = PlayerPrefs.GetInt("Slot3");
        towersEquipped[3] = PlayerPrefs.GetInt("Slot4");
        towersEquipped[4] = PlayerPrefs.GetInt("Slot5");
        towersEquipped[5] = PlayerPrefs.GetInt("Slot6");

        for (int i = 0;  i < towersEquipped.Length; i++) 
        {
            if (towersEquipped[i] != -1)
            {
                numberOfTowersEquipped++;
            }
        }  
    }
}
