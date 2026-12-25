using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)] // 保证比其他脚本先初始化
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("整局数据")]
    public int floor = 1;
    public int gold = 0;
    public List<RelicSO> relics = new List<RelicSO>();
    public List<CardSO> deck = new List<CardSO>();

    [Header("初始牌组")]
    public List<CardSO> starterDeck = new List<CardSO>();

    [Header("篝火永久加成")]
    public int bonusMaxHealth = 0;

    [Header("当前战斗信息")]
    public bool isEliteBattle = false;

    [Header("Boss 层配置")]
    public int bossFloor = 10;
    public bool isBossBattle = false;

     void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 保证 deck 初始就是 starterDeck 的副本
        if (starterDeck != null && starterDeck.Count > 0)
        {
            deck = new List<CardSO>(starterDeck);
        }
    }

    // 主界面点击“开始游戏”时调用
    public void StartNewRun()
    {
        isBossBattle = false;
        isEliteBattle = false;
        floor = 1;
        gold = 0;
        bonusMaxHealth = 0;
        relics.Clear();
        deck = new List<CardSO>(starterDeck);
        Debug.Log($"开始新的一局！初始牌组数量：{deck.Count}");
        isEliteBattle = false;
    }

    public void AddRelic(RelicSO relic)
    {
        if (relic == null) return;

        relics.Add(relic);
        if (relic.bonusGoldOnPickup > 0)
            gold += relic.bonusGoldOnPickup;

        Debug.Log($"获得饰品：{relic.relicName}");
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        gold += amount;
        Debug.Log($"获得金币：{amount}，当前总金币：{gold}");
    }

    public void AddCard(CardSO card)
    {
        if (card == null) return;
        deck.Add(card);
        Debug.Log($"卡牌加入整局牌组：{card.cardName}，当前牌组数量：{deck.Count}");
    }

    public void ApplyRelicsToPlayer(PlayerUnit player)
    {
        if (player == null) return;

        float extraReduction = 0f;
        int extraMaxHp = bonusMaxHealth; // 篝火提升的最大生命

        foreach (var relic in relics)
        {
            if (relic == null) continue;
            extraReduction += relic.bonusDamageReduction;
            extraMaxHp += relic.bonusMaxHealth;
        }

        player.ApplyRelicBonuses(extraReduction, extraMaxHp);
    }
        public CardSO UpgradeCard(CardSO card)
    {
        if (card == null) return null;

        int index = deck.IndexOf(card);
        if (index < 0) return null;

        CardSO upgraded = Instantiate(card); // 运行时克隆一份
        bool changed = false;

        if (upgraded.damageValue > 0)
        {
            upgraded.damageValue += 3;
            changed = true;
        }

        if (upgraded.damageReductionBonus > 0f)
        {
            upgraded.damageReductionBonus = Mathf.Clamp01(upgraded.damageReductionBonus + 0.1f);
            changed = true;
        }

        if (upgraded.statusStacks > 0)
        {
            upgraded.statusStacks += 1;
            changed = true;
        }

        if (upgraded.discardDamage > 0)
        {
            upgraded.discardDamage += 2;
            changed = true;
        }

        if (upgraded.discardDrawCount > 0)
        {
            upgraded.discardDrawCount += 1;
            changed = true;
        }

        if (upgraded.discardReductionBonus > 0f)
        {
            upgraded.discardReductionBonus = Mathf.Clamp01(upgraded.discardReductionBonus + 0.1f);
            changed = true;
        }

        if (upgraded.discardStatusStacks > 0)
        {
            upgraded.discardStatusStacks += 1;
            changed = true;
        }

        // 兜底：如果这张牌全是 0，至少加伤害
        if (!changed)
        {
            upgraded.damageValue += 2;
        }

        upgraded.cardName += "+";
        upgraded.description += "（已升级）";

        deck[index] = upgraded;
        Debug.Log($"卡牌升级：{card.cardName} → {upgraded.cardName}");
        return upgraded;
    }
    public int GetAttackCardDamageBonus()
    {
        int bonus = 0;
        if (relics == null) return bonus;

        foreach (var relic in relics)
        {
        if (relic != null)
            bonus += relic.bonusAttackCardDamage;
        }
        return bonus;
    }
}