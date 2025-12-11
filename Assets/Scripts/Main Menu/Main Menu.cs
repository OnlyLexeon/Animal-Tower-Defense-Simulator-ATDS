using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Set Active")]
    [SerializeField] private GameObject FirstPage;
    [SerializeField] private GameObject SelectButtons;

    [Header("Set Inactive")]
    [SerializeField] private GameObject SelectionMenu;
    [SerializeField] private GameObject LoadingScreen;
    [SerializeField] private GameObject InventoryMenu;
    [SerializeField] private GameObject ShopMenu;
    [SerializeField] private GameObject SettingsMenu;
    [SerializeField] private GameObject LevelsPanel;
    [SerializeField] private GameObject QuestsMenu;

    [Header("Menu Screens")]
    [SerializeField] private GameObject[] banners;
    [SerializeField] private string[] tips;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject mainMenu;

    [Header("Slider")]
    [SerializeField] private Slider loadingSlider;

    public static MainMenu main;
    float time = 0f;

    private void Start()
    {
        main = this;
        Time.timeScale = 1.0f;

        FirstPage.SetActive(true);
        SelectButtons.SetActive(true);

        SelectionMenu.SetActive(false);
        InventoryMenu.SetActive(false);
        ShopMenu.SetActive(false);
        LoadingScreen.SetActive(false);
        SettingsMenu.SetActive(false);
        LevelsPanel.SetActive(false);
        QuestsMenu.SetActive(false);
    }

    private void Update()
    {
        time += Time.deltaTime;
    }

    //Scene loader + loading screen
    public void LoadSceneButton(string sceneName)
    {
        if (EquipSystem.Instance.numberOfTowersEquipped == 0)
        {
            Announcer.main.Announce("No Towers Equipped!");
            return;
        }

        GameObject banner = banners[Random.Range(0, banners.Length)];

        mainMenu.SetActive(false);
        loadingScreen.SetActive(true);
        banner.SetActive(true);

        string tip = tips[Random.Range(0, tips.Length)];
        tipText.text = "Tip: " + tip;

        StartCoroutine(LoadScene(sceneName));
    }
    IEnumerator LoadScene(string sceneToLoad)
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad);

        while (!loadOperation.isDone)
        { 
            float progressValue = Mathf.Clamp01(loadOperation.progress);
            loadingSlider.value = progressValue;

            //change tip every 5 seconds
            if (time >= 5f)
            {
                string tip = tips[Random.Range(0, tips.Length)];
                tipText.text = "Tip: " + tip;
                time = 0f;
            }

            yield return null;
        }
    }

    public void QuitApp()
    {
        PlayerPrefs.Save();

        Application.Quit();
    }
}
