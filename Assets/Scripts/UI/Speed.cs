using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Speed : MonoBehaviour
{
    public Image image;
    public Sprite sr1;
    public Sprite sr2;
    //false = speed doesnt change if damage taken
    public static bool isLocked = false;

    [Header("References")]
    //gui
    [SerializeField] TextMeshProUGUI speedState;

    // Update is called once per frame
    private void Update()
    {
        speedState.text = "x" + Time.timeScale.ToString();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleSpeedUp();
        }
    }

    private void Start()
    {
        if (isLocked == false)
        {
            image.GetComponent<Image>().sprite = sr2;
        }
        if (isLocked == true)
        {
            image.GetComponent<Image>().sprite = sr1;

        }
    }

    public void ToggleLock()
    {
        isLocked = !isLocked;

        if (isLocked == false)
        {
            image.GetComponent<Image>().sprite = sr2;
        }
        if (isLocked == true)
        {
            image.GetComponent<Image>().sprite = sr1;

        }
    }

    public void ToggleSpeedUp()
    {
        if (Time.timeScale == 1)
        {
            Time.timeScale = 2;
            return;
        }

        if (Time.timeScale == 2)
        { 
            Time.timeScale = 4;
            return;
        }

        if (Time.timeScale == 4)
        { 
            Time.timeScale = 1;
            return;
        }
    }
}
