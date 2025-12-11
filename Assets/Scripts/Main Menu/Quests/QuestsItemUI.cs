using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questNameText;
    [SerializeField] private TextMeshProUGUI questDescriptionText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject grayedOutOverlay;

    private Quest currentQuest;

    public void Setup(Quest quest)
    {
        currentQuest = quest;

        questNameText.text = quest.questName;
        questDescriptionText.text = quest.description;
        progressText.text = $"{quest.currentProgress} / {quest.goal}";
        rewardText.text = "Reward: " + quest.rewardMoney.ToString();
        progressBar.maxValue = quest.goal;
        progressBar.value = quest.currentProgress;

        if (quest.isRewardClaimed)
        {
            claimButton.gameObject.SetActive(false);
            grayedOutOverlay.SetActive(true);
        }
        else if (quest.isCompleted)
        {
            claimButton.interactable = true;
            grayedOutOverlay.SetActive(false);
        }
        else
        {
            claimButton.interactable = false;
            grayedOutOverlay.SetActive(false);
        }

        claimButton.onClick.AddListener(ClaimReward);
    }

    private void ClaimReward()
    {
        if (currentQuest != null && currentQuest.isCompleted && !currentQuest.isRewardClaimed)
        {
            QuestsData.instance.ClaimReward(currentQuest.questName);
            Setup(currentQuest); // Refresh the UI
        }
    }
}
