using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleResultUI : MonoBehaviour
{
    [Header("胜利面板")]
    public GameObject victoryPanel;
    public Button victoryConfirmButton;

    [Header("奖励面板")]
    public GameObject rewardPanel;
    public TMP_Text relicNameText;
    public TMP_Text relicDescText;
    public Image relicIcon;
    public TMP_Text rewardCardNameText;
    public TMP_Text rewardCardDescText;
    public TMP_Text goldText;
    public Button claimRewardButton;
    public Button returnToMapButton;

    [Header("失败面板")]
    public GameObject defeatPanel;
    public Button defeatConfirmButton;

    [Header("奖励配置")]
    public RelicSO[] rewardRelicPool;
    public CardSO[] rewardCardPool;
    public int minGold = 10;
    public int maxGold = 25;

    private RelicSO pendingRelic;
    private CardSO pendingCard;
    private int pendingGold;
    private bool rewardClaimed = false;

    void Awake()
    {
        HideAll();

        if (victoryConfirmButton != null)
        {
            victoryConfirmButton.onClick.RemoveAllListeners();
            victoryConfirmButton.onClick.AddListener(OnVictoryConfirm);
        }

        if (claimRewardButton != null)
        {
            claimRewardButton.onClick.RemoveAllListeners();
            claimRewardButton.onClick.AddListener(OnClaimReward);
        }

        if (returnToMapButton != null)
        {
            returnToMapButton.onClick.RemoveAllListeners();
            returnToMapButton.onClick.AddListener(OnReturnToMap);
        }

        if (defeatConfirmButton != null)
        {
            defeatConfirmButton.onClick.RemoveAllListeners();
            defeatConfirmButton.onClick.AddListener(OnDefeatConfirm);
        }
    }

    public void HideAll()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (rewardPanel != null) rewardPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
    }

    // ---------- 胜利流程 ----------
    public void ShowVictory()
    {
        HideAll();
        if (victoryPanel != null) victoryPanel.SetActive(true);
    }

    private void OnVictoryConfirm()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        ShowReward();
    }

    private void ShowReward()
    {
        if (rewardPanel != null) rewardPanel.SetActive(true);

        rewardClaimed = false;

        // 随机饰品
        pendingRelic = null;
        if (rewardRelicPool != null && rewardRelicPool.Length > 0)
            pendingRelic = rewardRelicPool[Random.Range(0, rewardRelicPool.Length)];

        // 随机卡牌
        pendingCard = null;
        if (rewardCardPool != null && rewardCardPool.Length > 0)
            pendingCard = rewardCardPool[Random.Range(0, rewardCardPool.Length)];

        // 随机金币
        pendingGold = Random.Range(minGold, maxGold + 1);

        // 刷新 UI
        if (relicNameText != null)
            relicNameText.text = pendingRelic != null ? pendingRelic.relicName : "无饰品";
        if (relicDescText != null)
            relicDescText.text = pendingRelic != null ? pendingRelic.description : "";
        if (relicIcon != null)
            relicIcon.sprite = pendingRelic != null ? pendingRelic.icon : null;

        if (rewardCardNameText != null)
            rewardCardNameText.text = pendingCard != null ? pendingCard.cardName : "无卡牌";
        if (rewardCardDescText != null)
            rewardCardDescText.text = pendingCard != null ? pendingCard.description : "";

        if (goldText != null)
            goldText.text = $"获得金币：{pendingGold}";

        if (claimRewardButton != null)
        {
            claimRewardButton.gameObject.SetActive(true);
            claimRewardButton.interactable = true;
        }

        if (returnToMapButton != null)
            returnToMapButton.gameObject.SetActive(false);
    }

    private void OnClaimReward()
    {
        if (rewardClaimed) return;
        rewardClaimed = true;

        if (RunManager.Instance != null)
        {
            RunManager.Instance.AddRelic(pendingRelic);
            RunManager.Instance.AddCard(pendingCard);
            RunManager.Instance.AddGold(pendingGold);
        }

        if (claimRewardButton != null)
            claimRewardButton.gameObject.SetActive(false);

        if (returnToMapButton != null)
            returnToMapButton.gameObject.SetActive(true);
    }

     private void OnReturnToMap()
    {
        if (RunManager.Instance != null)
        {
            RunManager.Instance.floor++; // 打赢得一层
        }

        SceneManager.LoadScene("MapScene");
        if (RunManager.Instance != null && RunManager.Instance.isBossBattle)
        {
            Debug.Log("击败史莱姆王，本局通关！");
            SceneManager.LoadScene("MainMenuScene");
            return;
        }
    }
    // ---------- 失败流程 ----------
    public void ShowDefeat()
    {
        HideAll();
        if (defeatPanel != null) defeatPanel.SetActive(true);
    }

   private void OnDefeatConfirm()
    {
        // 失败返回主界面；如果没有主界面，也可以先回地图
        SceneManager.LoadScene("MainMenuScene");
    }
}