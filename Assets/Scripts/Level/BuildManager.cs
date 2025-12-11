using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager main;

    [Header("References")]
    [SerializeField] private Tower[] towers;

    public int selectedTower = -1;

    private void Awake()
    {
        main = this;
    }

    //make game object selected tower
    public Tower GetSelectedTower()
    {
        return towers[selectedTower];
    }

    //select towers
    public void SetSelectedTower(int _selectedTower)
    {
        selectedTower = _selectedTower;
    }
}
