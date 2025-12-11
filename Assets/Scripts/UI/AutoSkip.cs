using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AutoSkip : MonoBehaviour
{
    [SerializeField] public bool autoSkip = false;
    [SerializeField] public GameObject tick;

    public static AutoSkip instance;

    private void Awake()
    {
        instance = this;
    }

    public void toggleAuto()
    {
        autoSkip = !autoSkip;

        tick.SetActive(autoSkip);
    }
}
