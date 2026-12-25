using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum StatusType
{
    None = 0,
    Burn = 1,    // 燃烧
    Corrode = 2, // 腐蚀
    Poison = 3   // 中毒（新增）
}

public class StatusEffectManager : MonoBehaviour
{
    [Header("UI 引用")]
    public TextMeshProUGUI statusText;

    [Header("固定每回合伤害")]
    public int burnDamagePerTurn = 3;   // 燃烧：每回合固定造成 3 点伤害
    public int poisonDamagePerTurn = 2; // 中毒：每回合固定造成 2 点伤害

    private Dictionary<StatusType, int> statuses = new Dictionary<StatusType, int>();

    public void AddStatus(StatusType type, int stacks)
    {
        if (type == StatusType.None || stacks <= 0) return;

        if (!statuses.ContainsKey(type)) statuses[type] = 0;
        statuses[type] += stacks;

        Debug.Log($"{gameObject.name} 获得 {type} +{stacks} 层，当前 {statuses[type]} 层");
        UpdateUI();
    }

    public int GetStatus(StatusType type)
    {
        return statuses.TryGetValue(type, out int v) ? v : 0;
    }

    // 腐蚀增伤倍率：每层 +10% 受到伤害
    public float GetCorrodeMultiplier()
    {
        int c = GetStatus(StatusType.Corrode);
        return 1f + c * 0.1f;
    }

    // 回合结束时结算
    public void OnTurnEnd()
    {
        var player = GetComponent<PlayerUnit>();
        var enemy = GetComponent<EnemyUnit>();

        // 1. 燃烧：固定伤害，持续层数 -1
        int burn = GetStatus(StatusType.Burn);
        if (burn > 0)
        {
            Debug.Log($"{gameObject.name} 触发燃烧，固定受到 {burnDamagePerTurn} 点伤害");

            if (player != null && player.currentHealth > 0)
                player.TakeDamage(burnDamagePerTurn, true);

            if (enemy != null && enemy.currentHealth > 0)
                enemy.TakeDamage(burnDamagePerTurn, true);

            statuses[StatusType.Burn] = Mathf.Max(0, burn - 1);
            if (statuses[StatusType.Burn] == 0) statuses.Remove(StatusType.Burn);
        }

        // 2. 中毒：固定伤害，持续层数 -1
        int poison = GetStatus(StatusType.Poison);
        if (poison > 0)
        {
            Debug.Log($"{gameObject.name} 触发中毒，固定受到 {poisonDamagePerTurn} 点伤害");

            if (player != null && player.currentHealth > 0)
                player.TakeDamage(poisonDamagePerTurn, true);

            if (enemy != null && enemy.currentHealth > 0)
                enemy.TakeDamage(poisonDamagePerTurn, true);

            statuses[StatusType.Poison] = Mathf.Max(0, poison - 1);
            if (statuses[StatusType.Poison] == 0) statuses.Remove(StatusType.Poison);
        }

        // 腐蚀目前是持续增伤，不自动掉层
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (statusText == null) return;

        List<string> parts = new List<string>();
        foreach (var kv in statuses)
        {
            if (kv.Value > 0) parts.Add($"{kv.Key}: {kv.Value}");
        }
        statusText.text = string.Join("  ", parts);
    }
}