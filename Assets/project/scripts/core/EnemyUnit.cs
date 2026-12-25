using System;
using UnityEngine;
using TMPro;

public class EnemyUnit : MonoBehaviour
{
    [Header("敌人属性")]
    public int maxHealth = 50;
    public int currentHealth;
    public int attackDamage = 5;

    [Header("UI 引用")]
    public TextMeshProUGUI healthText;

    // 敌人死亡时通知外部（BattleController 监听）
    public event Action OnEnemyDied;

    private Animator animator;
    private bool isDead = false;

    public bool IsDead => isDead;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        UpdateHealthUI();
    }

    public void TakeDamage(int amount, bool ignoreModifiers = false)
    {
        if (isDead || amount <= 0) return;

        if (!ignoreModifiers)
        {
            var status = GetComponent<StatusEffectManager>();
            if (status != null)
            {
                amount = Mathf.RoundToInt(amount * status.GetCorrodeMultiplier());
            }
        }

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        Debug.Log($"敌人受到 {amount} 点伤害，剩余血量：{currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void TakeTurn(PlayerUnit player)
    {
        if (isDead || player == null || player.currentHealth <= 0) return;

        Debug.Log($"敌人发起攻击，原始伤害：{attackDamage}");
        player.TakeDamage(attackDamage);
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("敌人被击败了！");
        OnEnemyDied?.Invoke();

        // 暂时隐藏物体，保留引用供结算逻辑使用
        gameObject.SetActive(false);
    }
        public void ApplyFloorScaling(int floor)
    {
        int extra = Mathf.Max(0, floor - 1);
        maxHealth += extra * 20;
        attackDamage += extra * 2;
        currentHealth = maxHealth;
        UpdateHealthUI();
    }
}