using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] public GameObject waveManager;
    [SerializeField] public GameObject[] wave;

    public static WaveManager instance;

    private void Awake()
    {
        WavesToArray();
    }

    void WavesToArray()
    {
        int childCount = waveManager.transform.childCount;
        wave = new GameObject[childCount];
        for (int i = 0; i < childCount; i++)
        {
            wave[i] = waveManager.transform.GetChild(i).gameObject;
        }
    }


    public void SpawnEnemy(int waveNumber)
    {
        // minus 1 cuz its an array, wave 1 = 0
        Wave spawningWave = wave[waveNumber].GetComponent<Wave>();
    }
}
