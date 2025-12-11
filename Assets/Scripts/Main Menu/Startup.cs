using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Startup : MonoBehaviour
{
    [Header("Menu Screens")]
    [SerializeField] private GameObject[] banners;
    [SerializeField] private GameObject loadingScreen;

    [Header("Slider")]
    [SerializeField] private Slider loadingSlider;

    private void Start()
    {
        LoadSceneButton("Main Menu");
        Time.timeScale = 1.0f;
    }

    //Scene loader + loading screen
    public void LoadSceneButton(string sceneName)
    {
        GameObject banner = banners[Random.Range(0, banners.Length)];

        loadingScreen.SetActive(true);
        banner.SetActive(true);

        StartCoroutine(LoadScene(sceneName));
    }
    IEnumerator LoadScene(string sceneToLoad)
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad);

        while (!loadOperation.isDone)
        {
            //clamps betwewen null and 1, 
            float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
            loadingSlider.value = progressValue;

            yield return null;
        }
    }
}
