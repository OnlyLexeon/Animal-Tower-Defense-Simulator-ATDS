using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Endless : MonoBehaviour
{
    [SerializeField] public string[] Scenes;

    public void PlayEndless()
    {
        string sceneToLoad = Scenes[Random.Range(0, Scenes.Length)];

        MainMenu.main.LoadSceneButton(sceneToLoad);
    }
}
