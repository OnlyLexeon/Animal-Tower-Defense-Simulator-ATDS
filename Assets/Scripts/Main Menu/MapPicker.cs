using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MapInfo
{
    public Sprite thumbnail;
    public string sceneName;
    public string mapName;
}

public class MapPicker : MonoBehaviour
{
    public Image thumbnailImage;
    public GameObject blackScreen;
    public TextMeshProUGUI text;

    public AudioClip[] randomPickSound;

    [SerializeField]
    private MapInfo[] maps;

    private bool isPicking = false;

    public void StartPicking()
    {
        if (!isPicking)
        {
            StartCoroutine(PickMap());
        }
    }

    //make sure screen is black when picking
    public void FixedUpdate()
    {
        if (isPicking)
        {
            blackScreen.SetActive(true);
        }
        else
        {
            blackScreen.SetActive(false);
        }
    }

    IEnumerator PickMap()
    {
        isPicking = true;

        int numThumbnails = 12; //10 maps to rotate
        float flashTime = 0.15f; //1 map every flashtime secs

        for (int i = 0; i < numThumbnails; i++)
        {
            // Display a random map thumbnail
            MapInfo randomMap = maps[UnityEngine.Random.Range(0, maps.Length)];
            thumbnailImage.sprite = randomMap.thumbnail;
            text.text = randomMap.mapName;

            //Sound
            AudioClip sound = randomPickSound[UnityEngine.Random.Range(0, randomPickSound.Length)];
            SoundManager.Instance.PlaySound(sound);

            yield return new WaitForSeconds(flashTime);
        }

        // Stop on a specific map
        MapInfo finalMap = maps[UnityEngine.Random.Range(0, maps.Length)];
        thumbnailImage.sprite = finalMap.thumbnail;
        text.text = finalMap.mapName;

        //make it bigger
        transform.localScale = new Vector3(1.2f,1.2f,1);

        yield return new WaitForSeconds(2); //waits 1 second before actually loading

        //load the final map
        MainMenu.main.LoadSceneButton(finalMap.sceneName);

        isPicking = false;
    }
}
