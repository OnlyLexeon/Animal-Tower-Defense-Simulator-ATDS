using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] public GameObject firstDialogue;
    [SerializeField] public GameObject[] dialogue;

    public static UnityEvent newWave = new UnityEvent();

    private void Awake()
    {
        newWave.AddListener(NextDialogue);
        firstDialogue.SetActive(true);
    }

    private void NextDialogue()
    {
        int waveNumber = LevelSpawner.currentWave; // remember to set array Element <value>, value = wave number
        if (dialogue[waveNumber] == null)
        {
            return;
        }
        if (dialogue[waveNumber] != null)
        {
            dialogue[waveNumber].SetActive(true);
        }
    }
}
