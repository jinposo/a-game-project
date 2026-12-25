using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CampfireUI : MonoBehaviour
{
    [Header("篝火主面板")]
    public GameObject campfirePanel;

    [Header("5 个选项按钮")]
    public Button upgradeCardButton;   // 升级牌
    public Button gainRelicButton;     // 获得饰品
    public Button gainCardButton;      // 随机获得一张牌
    public Button gainGoldButton;      // 获得金币
    public Button gainMaxHpButton;     // 提升最大生命值

    [Header("结果与确认")]
    public TextMeshProUGUI resultText;
    public Button confirmReturnButton; // 确认返回地图

    [Header("奖励池")]
    public RelicSO[] relicPool;
    public CardSO[] cardPool;
    public int minGold = 15;
    public int maxGold = 30;
    public int maxHpBonus = 10;

    [Header("升级选牌子面板")]
    public GameObject deckSelectPanel;
    public Transform deckListParent;
    public Button cardButtonPrefab;
    public Button cancelUpgradeButton;

    private bool hasChosen = false;
    private bool waitingUpgradeSelection = false;
    public bool IsOpen => campfirePanel != null && campfirePanel.activeSelf;

    void Awake()
    {
        if (campfirePanel != null) campfirePanel.SetActive(false);
        if (deckSelectPanel != null) deckSelectPanel.SetActive(false);

        Bind(upgradeCardButton, OnClickUpgradeCard);
        Bind(gainRelicButton, OnClickGainRelic);
        Bind(gainCardButton, OnClickGainCard);
        Bind(gainGoldButton, OnClickGainGold);
        Bind(gainMaxHpButton, OnClickGainMaxHp);

        if (confirmReturnButton != null)
        {
            confirmReturnButton.onClick.RemoveAllListeners();
            confirmReturnButton.onClick.AddListener(OnConfirmReturn);
            confirmReturnButton.gameObject.SetActive(false);
        }

        if (cancelUpgradeButton != null)
        {
            cancelUpgradeButton.onClick.RemoveAllListeners();
            cancelUpgradeButton.onClick.AddListener(CloseDeckSelect);
        }
    }

    private void Bind(Button btn, UnityEngine.Events.UnityAction action)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

    // 由 MapController 调用打开篝火
    public void OpenCampfire()
    {
        hasChosen = false;
        waitingUpgradeSelection = false;

        if (campfirePanel != null)
        {
            campfirePanel.SetActive(true);
            campfirePanel.transform.SetAsLastSibling();
        }

        if (deckSelectPanel != null)
            deckSelectPanel.SetActive(false);

        if (resultText != null)
        {
             resultText.gameObject.SetActive(true);
            resultText.text = "选择一项篝火奖励（只能选择其一）";
        }

        if (confirmReturnButton != null)
            confirmReturnButton.gameObject.SetActive(false);

        SetOptionsInteractable(true);
    }

    private void SetOptionsInteractable(bool interactable)
    {
        if (upgradeCardButton != null) upgradeCardButton.interactable = interactable;
        if (gainRelicButton != null) gainRelicButton.interactable = interactable;
        if (gainCardButton != null) gainCardButton.interactable = interactable;
        if (gainGoldButton != null) gainGoldButton.interactable = interactable;
        if (gainMaxHpButton != null) gainMaxHpButton.interactable = interactable;
    }

    // 1. 升级牌：打开选牌面板
   private void OnClickUpgradeCard()
    {
        if (hasChosen || waitingUpgradeSelection) return;

        if (RunManager.Instance == null || RunManager.Instance.deck.Count == 0)
        {
            if (resultText != null) resultText.text = "牌组为空，无法升级";
            return;
        }

        waitingUpgradeSelection = true;

    // 隐藏主面板内容，避免重叠
        if (upgradeCardButton != null) upgradeCardButton.gameObject.SetActive(false);
        if (gainRelicButton != null) gainRelicButton.gameObject.SetActive(false);
        if (gainCardButton != null) gainCardButton.gameObject.SetActive(false);
        if (gainGoldButton != null) gainGoldButton.gameObject.SetActive(false);
        if (gainMaxHpButton != null) gainMaxHpButton.gameObject.SetActive(false);
        if (resultText != null) resultText.gameObject.SetActive(false);
        if (confirmReturnButton != null) confirmReturnButton.gameObject.SetActive(false);

        if (deckSelectPanel != null)
        {
            deckSelectPanel.SetActive(true);
            deckSelectPanel.transform.SetAsLastSibling();
        }

        BuildDeckList();
    }


    private void BuildDeckList()
    {
        if (deckListParent == null || cardButtonPrefab == null) return;

        foreach (Transform child in deckListParent)
            Destroy(child.gameObject);

        foreach (CardSO card in RunManager.Instance.deck)
        {
            CardSO captured = card;
            Button btn = Instantiate(cardButtonPrefab, deckListParent);

            TextMeshProUGUI txt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
                txt.text = $"{captured.cardName} - {captured.description}";

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnCardSelectedForUpgrade(captured));
        }
    }

    private void OnCardSelectedForUpgrade(CardSO card)
    {
        if (hasChosen) return;

        CardSO upgraded = RunManager.Instance.UpgradeCard(card);
        waitingUpgradeSelection = false;
        CloseDeckSelect();

        if (upgraded != null)
        {
            FinishChoice($"已升级卡牌：{upgraded.cardName}");
        }
    }

    private void CloseDeckSelect()
    {
        waitingUpgradeSelection = false;

        if (deckSelectPanel != null) deckSelectPanel.SetActive(false);

    // 如果还没选过奖励，恢复 5 个选项
        if (!hasChosen)
        {
            if (upgradeCardButton != null) upgradeCardButton.gameObject.SetActive(true);
            if (gainRelicButton != null) gainRelicButton.gameObject.SetActive(true);
            if (gainCardButton != null) gainCardButton.gameObject.SetActive(true);
            if (gainGoldButton != null) gainGoldButton.gameObject.SetActive(true);
            if (gainMaxHpButton != null) gainMaxHpButton.gameObject.SetActive(true);
            if (resultText != null)
            {
                resultText.gameObject.SetActive(true);
                resultText.text = "选择一项篝火奖励（只能选择其一）";
            }
        }
    }   

    // 2. 获得饰品
    private void OnClickGainRelic()
    {
        if (hasChosen) return;

        if (relicPool == null || relicPool.Length == 0)
        {
            FinishChoice("没有可获得的饰品");
            return;
        }

        RelicSO relic = relicPool[Random.Range(0, relicPool.Length)];
        RunManager.Instance.AddRelic(relic);
        FinishChoice($"获得饰品：{relic.relicName}\n{relic.description}");
    }

    // 3. 随机获得一张牌
    private void OnClickGainCard()
    {
        if (hasChosen) return;

        if (cardPool == null || cardPool.Length == 0)
        {
            FinishChoice("没有可获得的卡牌");
            return;
        }

        CardSO card = cardPool[Random.Range(0, cardPool.Length)];
        RunManager.Instance.AddCard(card);
        FinishChoice($"获得卡牌：{card.cardName}\n{card.description}");
    }

    // 4. 获得金币
    private void OnClickGainGold()
    {
        if (hasChosen) return;

        int gold = Random.Range(minGold, maxGold + 1);
        RunManager.Instance.AddGold(gold);
        FinishChoice($"获得金币：{gold}");
    }

    // 5. 提升最大生命值
    private void OnClickGainMaxHp()
    {
        if (hasChosen) return;

        RunManager.Instance.bonusMaxHealth += maxHpBonus;
        FinishChoice($"最大生命值永久提升 {maxHpBonus}");
    }

    private void FinishChoice(string message)
        {
        hasChosen = true;
        SetOptionsInteractable(false);

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.transform.SetAsLastSibling(); // 防止被按钮盖住
            resultText.text = message;
        }

        if (confirmReturnButton != null)
        {
            confirmReturnButton.gameObject.SetActive(true);
            confirmReturnButton.transform.SetAsLastSibling();
        }
    }
    private void OnConfirmReturn()
    {
        if (RunManager.Instance != null)
        {
            RunManager.Instance.floor++;
        }

        SceneManager.LoadScene("MapScene");
    }
}
