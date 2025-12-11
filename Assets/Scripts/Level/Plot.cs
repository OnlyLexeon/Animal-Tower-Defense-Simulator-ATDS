using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Plot : MonoBehaviour
{
    //null by default, no tower to start with, we must build a tower there, a value
    public GameObject towerObj;

    public Fox turret;
    public Bee turret2;
    public Squirrel turret3;
    public Cat turret4;
    public Porcupine turret5;
    public Salamander turret6;
    public Bear turret7;
    public Goat turret8;
    public Capybara turret9;
    public Cow turret10;
    public Owl turret11;
    public Mantis turret12;
    public Spider turret13;

    private Color startColor;
    private int selectedTower;

    //for announcer
    private string Announcement;

    [Header("References")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color hoverColor;

    private void Start()
    {
        startColor = sr.color;
    }

    private void OnMouseEnter()
    {
        sr.color = hoverColor;
    }

    private void OnMouseExit()
    {
        sr.color = startColor;
    }

    //on click
    private void OnMouseDown()
    {
        //if your gui is above the plot, return
        if (UIManager.main.IsHoveringUI()) return;

        //if game is paused, return
        if (Time.timeScale == 0) return;

        //if there's already a tower (placed), open upgrades:
        if (towerObj != null)
        {
            if (towerObj.TryGetComponent<Fox>(out Fox turret))
            {
                turret.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Bee>(out Bee turret2))
            {
                turret2.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Squirrel>(out Squirrel turret3))
            {
                turret3.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Cat>(out Cat turret4))
            {
                turret4.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Porcupine>(out Porcupine turret5))
            {
                turret5.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Salamander>(out Salamander turret6))
            {
                turret6.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Bear>(out Bear turret7))
            {
                turret7.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Goat>(out Goat turret8))
            {
                turret8.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Capybara>(out Capybara turret9))
            {
                turret9.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Cow>(out Cow turret10))
            {
                turret10.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Owl>(out Owl turret11))
            {
                turret11.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Mantis>(out Mantis turret12))
            {
                turret12.OpenUpgradeUI();
                return;
            }
            else if (towerObj.TryGetComponent<Spider>(out Spider turret13))
            {
                turret13.OpenUpgradeUI();
                return;
            }
        }

        //if tower reaches limit, return
        if (LevelManager.main.towerAmount == LevelManager.main.towerLimit)
        {
            Announcement = "Tower Limit Reached!";
            Announcer.main.Announce(Announcement);
            return;
        }

        //if no tower selected, warn
        selectedTower = BuildManager.main.selectedTower;
        if (selectedTower == -1)
        {
            Announcement = "No Tower Selected!";
            Announcer.main.Announce(Announcement);
            return;
        }

        //tower to build = selected tower
        Tower towerToBuild = BuildManager.main.GetSelectedTower();

        //if tower cost is more than currency, do nothing
        if (towerToBuild.cost > LevelManager.main.currency)
        {
            Announcement = "Not Enough Nuts!";
            Announcer.main.Announce(Announcement);
            return;
        }

        //spend money = success placement
        LevelManager.main.SpendCurrency(towerToBuild.cost);
        //also increases tower count
        LevelManager.main.towerAmount++;

        //gets the tower we wanna build
        towerObj = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);

        if (towerObj.TryGetComponent<Fox>(out Fox foxTurret))
        {
            turret = foxTurret.GetComponent<Fox>();
        }
        else if (towerObj.TryGetComponent<Bee>(out Bee beeTurret))
        {
            turret2 = beeTurret.GetComponent<Bee>();
        }
        else if (towerObj.TryGetComponent<Squirrel>(out Squirrel squirrelTurret))
        {
            turret3 = squirrelTurret.GetComponent<Squirrel>();
        }
        else if (towerObj.TryGetComponent<Cat>(out Cat catTurret))
        {
            turret4 = catTurret.GetComponent<Cat>();
        }
        else if (towerObj.TryGetComponent<Porcupine>(out Porcupine porcupineTurret))
        {
            turret5 = porcupineTurret.GetComponent<Porcupine>();
        }
        else if (towerObj.TryGetComponent<Salamander>(out Salamander SalamanderTurret))
        {
            turret6 = SalamanderTurret.GetComponent<Salamander>();
        }
        else if (towerObj.TryGetComponent<Bear>(out Bear BearTurret))
        {
            turret7 = BearTurret.GetComponent<Bear>();
        }
        else if (towerObj.TryGetComponent<Goat>(out Goat GoatTurret))
        {
            turret8 = GoatTurret.GetComponent<Goat>();
        }
        else if (towerObj.TryGetComponent<Capybara>(out Capybara CapybaraTurret))
        {
            turret9 = CapybaraTurret.GetComponent<Capybara>();
        }
        else if (towerObj.TryGetComponent<Cow>(out Cow CowTurret))
        {
            turret10 = CowTurret.GetComponent<Cow>();
        }
        else if (towerObj.TryGetComponent<Owl>(out Owl OwlTurret))
        {
            turret11 = OwlTurret.GetComponent<Owl>();
        }
        else if (towerObj.TryGetComponent<Mantis>(out Mantis MantisTurret))
        {
            turret12 = MantisTurret.GetComponent<Mantis>();
        }
        else if (towerObj.TryGetComponent<Spider>(out Spider SpiderTurret))
        {
            turret13 = SpiderTurret.GetComponent<Spider>();
        }
    }
}