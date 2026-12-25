using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [Header("UI 设置")]
    public Transform handArea;           
    public GameObject cardPrefab;        

    [Header("测试用卡牌数据")]
    public List<CardSO> startingDeck = new List<CardSO>();
    
    [Header("规则设置")]
    public int maxHandSize = 10; 

    private List<CardSO> drawPile = new List<CardSO>();    
    private List<CardSO> discardPile = new List<CardSO>(); 
    private List<GameObject> handCards = new List<GameObject>(); 

    public static DeckManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (RunManager.Instance != null)
        {
            // 如果 RunManager 的 deck 为空，但 DeckManager 自己配了初始牌，就同步给 RunManager
            if (RunManager.Instance.deck == null || RunManager.Instance.deck.Count == 0)
            {
                if (startingDeck != null && startingDeck.Count > 0)
                {
                    RunManager.Instance.deck = new List<CardSO>(startingDeck);
                }
            }

            // 最终以 RunManager.deck 为准
            startingDeck = new List<CardSO>(RunManager.Instance.deck);
        }

        drawPile = new List<CardSO>(startingDeck);
        Shuffle(drawPile);
    }
    void Start()
    {
    }
    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (handCards.Count >= maxHandSize)
            {
                Debug.Log("手牌已满，停止抽牌！");
                break; 
            }
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0)
                {
                    Debug.Log($"抽牌堆和弃牌堆全空了，本次只抽到了 {i} 张牌。");
                    break; 
                }
                
                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
                Debug.Log("洗牌：将弃牌堆洗回抽牌堆。");
            }
            CardSO drawnCard = drawPile[0];
            drawPile.RemoveAt(0);
            GameObject newCardObj = Instantiate(cardPrefab, handArea);
            handCards.Add(newCardObj);
            CardUI cardUI = newCardObj.GetComponent<CardUI>();
            if (cardUI != null)
            {
                cardUI.Setup(drawnCard);
            }
        }
    }

    private void Shuffle(List<CardSO> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            CardSO temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
    public void OnCardPlayed(CardUI cardUI)
    {
        handCards.Remove(cardUI.gameObject);
        discardPile.Add(cardUI.cardData);
        Debug.Log($"卡牌进入弃牌堆。当前抽牌堆：{drawPile.Count}，弃牌堆：{discardPile.Count}");
        Destroy(cardUI.gameObject);
    }
        // 主动弃置一张手牌，并触发其“被弃置时”效果
    public void DiscardCard(CardUI cardUI)
    {
        if (cardUI == null || cardUI.cardData == null) return;

        CardSO data = cardUI.cardData;

        // 1. 从手牌列表移除，放入弃牌堆
        handCards.Remove(cardUI.gameObject);
        discardPile.Add(data);

        Debug.Log($"弃置了卡牌：{data.cardName}，触发弃牌效果");

        // 2. 执行弃牌触发效果
        ExecuteDiscardEffect(data);

        // 3. 销毁卡牌 UI
        Destroy(cardUI.gameObject);
    }

    private void ExecuteDiscardEffect(CardSO data)
    {
        // 弃牌造成伤害
        if (data.discardDamage > 0)
        {
            EnemyUnit[] enemies = FindObjectsOfType<EnemyUnit>();
            foreach (var e in enemies)
            {
                if (e != null && e.currentHealth > 0)
                    e.TakeDamage(data.discardDamage);
            }
        }

        // 弃牌获得减伤
        if (data.discardReductionBonus > 0f)
        {
            PlayerUnit player = FindObjectOfType<PlayerUnit>();
            if (player != null)
                player.GainDamageReduction(data.discardReductionBonus);
        }

        // 弃牌施加状态
        if (data.discardStatus != StatusType.None && data.discardStatusStacks > 0)
        {
            if (data.discardStatusToSelf)
            {
                PlayerUnit player = FindObjectOfType<PlayerUnit>();
                if (player != null)
                {
                    var sm = player.GetComponent<StatusEffectManager>();
                    if (sm != null) sm.AddStatus(data.discardStatus, data.discardStatusStacks);
                }
            }
            else
            {
                EnemyUnit[] enemies = FindObjectsOfType<EnemyUnit>();
                foreach (var e in enemies)
                {
                    if (e == null) continue;
                    var sm = e.GetComponent<StatusEffectManager>();
                    if (sm != null) sm.AddStatus(data.discardStatus, data.discardStatusStacks);
                }
            }
        }

        // 弃牌抽牌（放在最后，避免刚抽的牌又被立刻弃掉）
        if (data.discardDrawCount > 0)
        {
            DrawCards(data.discardDrawCount);
        }
    }
}