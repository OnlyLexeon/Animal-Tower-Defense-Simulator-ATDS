using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class Menu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    //gui
    [SerializeField] TextMeshProUGUI towerLimit;
    [SerializeField] TextMeshProUGUI towerUpgradePrice;
    //animation of menu
    [SerializeField] Animator anim;

    //by default, menu will open
    private bool isMenuOpen = true;

    //menu toggle animation
    public bool mouse_over = false;

    private void Start()
    {
        //if it's a level, the upgrade limit is disabled
        if (LevelManager.main.level)
        {
            Transform child = transform.Find("Upgrade Limit");
            child.gameObject.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouse_over = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouse_over = false;
    }

    public void ToggleMenu()
    {
        if (Time.timeScale == 0) return;

        //reverses everytime we call this func
        isMenuOpen = !isMenuOpen;
        //sets MenuOpen animation to isMenuOpen which is true
        anim.SetBool("MenuOpen", isMenuOpen);
    }

    private void Update()
    {
        //this updates tower limits
        towerLimit.text = "Animals: " + LevelManager.main.towerAmount.ToString() + "/" + LevelManager.main.towerLimit.ToString();

        //this updates tower price
        if (towerUpgradePrice != null) towerUpgradePrice.text = " " + LevelManager.main.UpgradeTowerLimitCost().ToString();
    }

    public void UpgradeTowerLimit()
    {
        LevelManager.main.UpgradeTowerLimit();
    }
}
