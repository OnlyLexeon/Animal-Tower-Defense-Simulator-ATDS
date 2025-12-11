using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] GameObject settings;
    [SerializeField] PauseMenu pauseMenu;
    [SerializeField] TextMeshProUGUI songName;

    //by default, menu will open
    public bool isSettingsOpen = false;

    private void Update()
    {
        songName.text = "Song: " + SoundManager.Instance.clipName;
    }

    public void ToggleSettings()
    {
        if (pauseMenu.isPauseOpen == true) return;

        isSettingsOpen = !isSettingsOpen;

        if (isSettingsOpen == true)
        {
            settings.SetActive(true);
        }
        if (isSettingsOpen == false)
        {
            settings.SetActive(false);
        }
    }

    public void CloseButtonBugFix()
    {
        UIManager.main.SetHoveringState(false);
    }
}
