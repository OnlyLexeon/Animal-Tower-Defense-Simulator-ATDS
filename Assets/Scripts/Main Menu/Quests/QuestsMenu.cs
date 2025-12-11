using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestsMenu : MonoBehaviour
{
    [SerializeField] GameObject Quests;
    [SerializeField] private GameObject questItemPrefab;
    [SerializeField] private Transform questListContainer;

    bool isMenuOpen = false;

    private void OnEnable()
    {
        UpdateQuestUI();
    }

    public void ToggleQuestMenu()
    {
        isMenuOpen = !isMenuOpen;

        if (isMenuOpen == true)
        {
            Quests.SetActive(true);
        }
        if (isMenuOpen == false)
        {
            Quests.SetActive(false);
        }

        QuestsData.instance.SaveData();
    }

    public void ClaimQuestReward(string questName)
    {
        QuestsData.instance.ClaimReward(questName);
    }

    private void UpdateQuestUI()
    {
        foreach (Transform child in questListContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (Quest quest in QuestsData.instance.quests)
        {
            GameObject questItem = Instantiate(questItemPrefab, questListContainer);
            QuestItemUI questItemUI = questItem.GetComponent<QuestItemUI>();

            questItemUI.Setup(quest);
        }
    }
}
