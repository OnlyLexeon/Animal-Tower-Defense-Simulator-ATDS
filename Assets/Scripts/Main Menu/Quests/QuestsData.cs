using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using UnityEngine;

[Serializable]
public class Quest
{
    public enum QuestType { Kill, Purchase, MaxEndless }

    public string questName;
    public string description;
    public QuestType questType;
    public int goal;
    public int currentProgress;
    public bool isCompleted;
    public bool isRewardClaimed;
    public int rewardMoney;

    public Quest(string name, string desc, QuestType type, int goal, int reward)
    {
        questName = name;
        description = desc;
        questType = type;
        this.goal = goal;
        currentProgress = 0;
        isCompleted = false;
        isRewardClaimed = false;
        rewardMoney = reward;
    }

    public void UpdateProgress(int amount)
    {
        if (!isCompleted && !isRewardClaimed)
        {
            currentProgress += amount;
            if (currentProgress >= goal)
            {
                isCompleted = true;
                // Notify player that the quest is complete
            }
        }
    }

    public void SetProgress(int amount)
    {
        if (!isCompleted && !isRewardClaimed)
        {
            currentProgress = amount;
            if (currentProgress >= goal)
            {
                isCompleted = true;
                // Notify player that the quest is complete
            }
        }
    }
}

public class QuestsData : MonoBehaviour
{
    public static QuestsData instance;

    [Header("Quests")]
    [SerializeField] public List<Quest> quests = new List<Quest>();

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        LoadData();
    }

    public void SaveData()
    {
        for (int i = 0; i < quests.Count; i++)
        {
            PlayerPrefs.SetInt($"isCompleted{i}", quests[i].isCompleted ? 1 : 0);
            PlayerPrefs.SetInt($"isRewardClaimed{i}", quests[i].isRewardClaimed ? 1 : 0);
            PlayerPrefs.SetInt($"currentProgress{i}", quests[i].currentProgress);
        }
    }

    public void LoadData()
    {
        for (int i = 0; i < quests.Count; i++)
        {
            quests[i].isCompleted = PlayerPrefs.GetInt($"isCompleted{i}", 0) == 1;
            quests[i].isRewardClaimed = PlayerPrefs.GetInt($"isRewardClaimed{i}", 0) == 1;
            quests[i].currentProgress = PlayerPrefs.GetInt($"currentProgress{i}", 0);
        }
    }

    public void UpdateQuestProgress(Quest.QuestType type, int amount)
    {
        foreach (var quest in quests)
        {
            if (quest.questType == type)
            {
                quest.UpdateProgress(amount);
            }
        }

        SaveData();
    }

    public void SetQuestProgress(Quest.QuestType type, int amount)
    {
        foreach (var quest in quests)
        {
            if (quest.questType == type)
            {
                quest.SetProgress(amount);
            }
        }

        SaveData();
    }

    public void ClaimReward(string questName)
    {
        Quest quest = quests.Find(q => q.questName == questName);
        if (quest != null && quest.isCompleted && !quest.isRewardClaimed)
        {
            // Give the player the reward
            quest.isRewardClaimed = true;
            MoneyManager.Instance.IncreaseMoney(quest.rewardMoney);
            SaveData();
        }
    }
}
