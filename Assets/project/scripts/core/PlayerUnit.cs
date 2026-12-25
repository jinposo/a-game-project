using System;
using UnityEngine;
using TMPro;

public class PlayerUnit : MonoBehaviour
{
    [Header("玩家属性")]
    public int maxHealth = 80;
    public int currentHealth;

    [Header("百分比减伤 (0~1，例如 0.3 = 30%)")]
    [Range(0f, 1f)] public float baseDamageReduction = 0f;
    [Range(0f, 1f)] public float maxDamageReduction = 0.8f;
    private float tempDamageReduction = 0f;

    public float CurrentDamageReduction =>
        Mathf.Clamp(baseDamageReduction + tempDamageReduction, 0f, maxDamageReduction);

    [Header("UI 引用")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI reductionText;

    public event Action OnPlayerDied;

    private Animator animator;
    private bool isDead = false;
    public bool IsDead => isDead;

    private bool relicApplied = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        UpdateUI();
    }

    public void GainDamageReduction(float percent)
    {
        tempDamageReduction += percent;
        tempDamageReduction = Mathf.Max(0f, tempDamageReduction);
        Debug.Log($"获得 {percent * 100f}% 减伤，当前总减伤：{CurrentDamageReduction * 100f}%");
        UpdateUI();
    }

    public void ClearTurnReduction()
    {
        tempDamageReduction = 0f;
        UpdateUI();
    }

    public void TakeDamage(int rawDamage, bool ignoreReduction = false)
    {
        if (isDead || rawDamage <= 0) return;

        float damageFloat = rawDamage;
        float reduction = 0f;

        if (!ignoreReduction)
        {
            reduction = CurrentDamageReduction;
            damageFloat *= (1f - reduction);

            var status = GetComponent<StatusEffectManager>();
            if (status != null)
                damageFloat *= status.GetCorrodeMultiplier();
        }

        int finalDamage = Mathf.Max(0, Mathf.RoundToInt(damageFloat));
        if (finalDamage <= 0)
        {
            Debug.Log("伤害被完全减免！");
            return;
        }

        currentHealth -= finalDamage;
        if (currentHealth < 0) currentHealth = 0;

        // 触发受击动画
        if (animator != null)
            animator.SetTrigger("Hit");

        Debug.Log($"原始伤害 {rawDamage}，减伤 {reduction * 100f}%，实际受到 {finalDamage} 点伤害，剩余血量：{currentHealth}");
        UpdateUI();

        if (currentHealth <= 0)
            Die();
    }

    private void UpdateUI()
    {
        if (healthText != null)
            healthText.text = $"{currentHealth}/{maxHealth}";

        if (reductionText != null)
        {
            int p = Mathf.RoundToInt(CurrentDamageReduction * 100f);
            reductionText.text = p > 0 ? $"减伤 {p}%" : "";
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("玩家阵亡！");
        OnPlayerDied?.Invoke();
    }
    public void ApplyRelicBonuses(float extraReduction, int extraMaxHealth)
    {
        if (relicApplied) return;
        relicApplied = true;

        baseDamageReduction = Mathf.Clamp(baseDamageReduction + extraReduction, 0f, 1f);

        if (extraMaxHealth > 0)
        {
            maxHealth += extraMaxHealth;
            currentHealth += extraMaxHealth;
        }

        UpdateUI();
    }
}