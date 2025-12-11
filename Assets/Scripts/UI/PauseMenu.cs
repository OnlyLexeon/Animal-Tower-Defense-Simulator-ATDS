using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;


public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] SettingsMenu settingsMenu;

    //by default, menu will open
    public bool isPauseOpen = false;
    public static PauseMenu main;

    private void Start()
    {
        main = this;
    }

    public void TogglePause()
    {
        if (settingsMenu.isSettingsOpen == true) return;

        isPauseOpen = !isPauseOpen;

        if (isPauseOpen == true)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0;
            SoundManager.Instance.PauseMusic();
        }
        if (isPauseOpen == false)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1;
            SoundManager.Instance.UnPauseMusic();
        }
    }

    public void ToggleRetry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1.0f;
        TogglePause();
    }

    public void ToggleQuit()
    {
        SceneManager.LoadScene("Startup Loading");
        Time.timeScale = 1.0f;
        TogglePause();
    }

    public void CloseButtonBugFix()
    {
        UIManager.main.SetHoveringState(false);
    }
}
