using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager main;

    public bool ishoveringUI;

    private void Awake()
    {
        main = this;
    }

    public void SetHoveringState(bool state)
    {
        ishoveringUI = state;
    }

    public bool IsHoveringUI()
    {
        return ishoveringUI;
    }
}