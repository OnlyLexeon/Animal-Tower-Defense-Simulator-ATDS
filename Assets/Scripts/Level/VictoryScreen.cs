using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    //display game over screen
    [SerializeField] GameObject victoryScreen;
    //game over screen
    [SerializeField] TextMeshProUGUI kills;
    [SerializeField] TextMeshProUGUI timePlayed;
    [SerializeField] TextMeshProUGUI endedWave;
    [SerializeField] TextMeshProUGUI creditsEarned;

    [Header("CHANGE")]
    [SerializeField] public int FixedMoneyToPlayer;
    [SerializeField] public int LevelNumber;
    //audio
    [SerializeField] AudioClip[] GameOverSong;

    private float currentTime;
    public GameObject spawner;

    //main
    public static VictoryScreen main;

    private void Awake()
    {
        main = this;

        //if it's player's first time, lesser money
        if (PlayerPrefs.GetInt("LevelWin") >= LevelNumber)
        {
            FixedMoneyToPlayer = Mathf.RoundToInt(FixedMoneyToPlayer/10);
        }
    }

    public void CallVictory()
    {
        //set won before, if won before /10 earnings
        if (PlayerPrefs.GetInt("LevelWin") < LevelNumber) PlayerPrefs.SetInt("LevelWin", LevelNumber);

        //unlocked level = level won + 1
        PlayerPrefs.SetInt("UnlockedLevel", PlayerPrefs.GetInt("LevelWin") + 1);

        //open it
        Time.timeScale = 0;
        victoryScreen.SetActive(true);
        //play sound
        AudioClip clip = GameOverSong[Random.Range(0, GameOverSong.Length)];
        SoundManager.Instance.GameOverSong(clip);

        //displays stats
        kills.text = "Kills " + LevelManager.main.kills;

        if (spawner.TryGetComponent<LevelSpawner>(out LevelSpawner spawnerScript))
        {
            endedWave.text = "Wave " + LevelSpawner.currentWave.ToString();
        }
        else { endedWave.text = "Wave " + EnemySpawner.currentWave.ToString(); }

        currentTime = LevelManager.main.currentTime;
        int minute, second;
        minute = (int) currentTime / 60;
        second = (int) currentTime % 60;

        timePlayed.text = "Time Played " + minute.ToString("00") + ":" + second.ToString("00");

        creditsEarned.text = "+" + FixedMoneyToPlayer.ToString();

        SaveCreditsEarned(FixedMoneyToPlayer);
    }

    private void SaveCreditsEarned(int currencyToEarn)
    {
        int MoneyAmount;
        MoneyAmount = PlayerPrefs.GetInt("MoneyAmount");
        MoneyAmount += currencyToEarn;
        PlayerPrefs.SetInt("MoneyAmount", MoneyAmount);
    }

    public void QuitGameOver()
    {
        SceneManager.LoadScene("Startup Loading");
        Time.timeScale = 1.0f;
    }
}
