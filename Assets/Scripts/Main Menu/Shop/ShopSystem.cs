using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public static ShopSystem instance;

    //all towers purchasable
    public bool hasBee = false;
    public bool hasSquirrel = false;
    public bool hasPorcupine = false;
    public bool hasSalamander = false;
    public bool hasBearzooka = false;
    public bool hasGoatmancer = false;
    public bool hasCapybara = false;
    public bool hasCow = false;
    public bool hasOwl = false;
    public bool hasMantis = false;
    public bool hasWebber = false;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        Update1Point4Reset();

        LoadPurchase();
    }

    public void Update1Point4Reset()
    {
        if (!PlayerPrefs.HasKey("Update1Point4Reset"))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("Update1Point4Reset", 1);
        }
    }

    public void SetTrue(int towerCode)
    {
        if (towerCode == 0) hasBee = true;
        if (towerCode == 1) hasSquirrel = true;
        if (towerCode == 2) hasPorcupine = true;
        if (towerCode == 3) hasSalamander = true;
        if (towerCode == 4) hasBearzooka = true;
        if (towerCode == 5) hasGoatmancer = true;
        if (towerCode == 6) hasCapybara = true;
        if (towerCode == 7) hasCow = true;
        if (towerCode == 8) hasOwl = true;
        if (towerCode == 9) hasMantis = true;
        if (towerCode == 10) hasWebber = true;
    }

    public void SavePurchase()
    {
        if (hasBee == true) PlayerPrefs.SetInt("hasBee", 1);
        if (hasSquirrel == true) PlayerPrefs.SetInt("hasSquirrel", 1);
        if (hasPorcupine == true) PlayerPrefs.SetInt("hasPorcupine", 1);
        if (hasSalamander == true) PlayerPrefs.SetInt("hasSalamander", 1);
        if (hasBearzooka == true) PlayerPrefs.SetInt("hasBearzooka", 1);
        if (hasGoatmancer == true) PlayerPrefs.SetInt("hasGoatmancer", 1);
        if (hasCapybara == true) PlayerPrefs.SetInt("hasCapybara", 1);
        if (hasCow == true) PlayerPrefs.SetInt("hasCow", 1);
        if (hasOwl == true) PlayerPrefs.SetInt("hasOwl", 1);
        if (hasMantis == true) PlayerPrefs.SetInt("hasMantis", 1);
        if (hasWebber == true) PlayerPrefs.SetInt("hasWebber", 1);
    }

    public void LoadPurchase()
    {
        if (!PlayerPrefs.HasKey("hasBee")) hasBee = false;
        if (!PlayerPrefs.HasKey("hasSquirrel")) hasSquirrel = false;
        if (!PlayerPrefs.HasKey("hasPorcupine")) hasPorcupine = false;
        if (!PlayerPrefs.HasKey("hasSalamander")) hasSalamander = false;
        if (!PlayerPrefs.HasKey("hasBearzooka")) hasBearzooka = false;
        if (!PlayerPrefs.HasKey("hasGoatmancer")) hasGoatmancer = false; 
        if (!PlayerPrefs.HasKey("hasCapybara")) hasCapybara = false;
        if (!PlayerPrefs.HasKey("hasCow")) hasCow = false;
        if (!PlayerPrefs.HasKey("hasOwl")) hasOwl = false;
        if (!PlayerPrefs.HasKey("hasMantis")) hasMantis = false;
        if (!PlayerPrefs.HasKey("hasWebber")) hasWebber = false;

        if (PlayerPrefs.GetInt("hasBee") == 1) hasBee = true;
        if (PlayerPrefs.GetInt("hasSquirrel") == 1) hasSquirrel = true;
        if (PlayerPrefs.GetInt("hasPorcupine") == 1) hasPorcupine = true;
        if (PlayerPrefs.GetInt("hasSalamander") == 1) hasSalamander = true;
        if (PlayerPrefs.GetInt("hasBearzooka") == 1) hasBearzooka = true;
        if (PlayerPrefs.GetInt("hasGoatmancer") == 1) hasGoatmancer = true;
        if (PlayerPrefs.GetInt("hasCapybara") == 1) hasCapybara = true;
        if (PlayerPrefs.GetInt("hasCow") == 1) hasCow = true;
        if (PlayerPrefs.GetInt("hasOwl") == 1) hasOwl = true;
        if (PlayerPrefs.GetInt("hasMantis") == 1) hasMantis = true;
        if (PlayerPrefs.GetInt("hasWebber") == 1) hasWebber = true;
    }
}
