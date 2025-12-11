using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextWave : MonoBehaviour
{
    public static NextWave Instance;
    
    public GameObject spawner;

    public AudioClip awake;
    public AudioClip clicked;

    private void Start()
    {
        Instance = this;
    }

    private void Awake()
    {
        SoundManager.Instance.PlaySound(awake);
    }

    public void CallNextWave()
    {
        //tells levelmanager that it was skipped
        LevelManager.main.skipped = true;

        if (spawner.TryGetComponent<LevelSpawner>(out LevelSpawner spawnerScript))
        {
            spawnerScript.EndWave();
        }
        else { EnemySpawner.main.EndWave(); }

        //Sound
        SoundManager.Instance.PlaySound(clicked);

        //bug fix for closing ui
        UIManager.main.SetHoveringState(false);

        gameObject.SetActive(false);
    }

    public void StartWave()
    {
        if (spawner.TryGetComponent<LevelSpawner>(out LevelSpawner spawnerScript))
        {
            spawnerScript.CallStartWave();
        }
        else { EnemySpawner.main.CallStartWave(); }
        
        SoundManager.Instance.PlaySound(clicked);

        //bug fix for closing ui
        UIManager.main.SetHoveringState(false);

        gameObject.SetActive(false);
    }
}
