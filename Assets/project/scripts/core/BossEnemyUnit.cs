using UnityEngine;

public class BossEnemyUnit : EnemyUnit
{
    [Header("Boss 行动模式")]
    public int normalAttacksBeforeEnhanced = 2;   // 普攻几次后强化
    public float enhancedDamageMultiplier = 2f;   // 强化攻击伤害倍率
    public int enhancedCorrodeStacks = 2;         // 强化攻击附带腐蚀层数

    private int normalAttackCount = 0;

    public override void TakeTurn(PlayerUnit player)
    {
        if (IsDead || player == null || player.currentHealth <= 0) return;

        if (normalAttackCount < normalAttacksBeforeEnhanced)
        {
            // 普攻
            normalAttackCount++;
            Debug.Log($"史莱姆王普通攻击（{normalAttackCount}/{normalAttacksBeforeEnhanced}），伤害：{attackDamage}");
            player.TakeDamage(attackDamage);
        }
        else
        {
            // 强化攻击
            int enhancedDamage = Mathf.RoundToInt(attackDamage * enhancedDamageMultiplier);
            Debug.Log($"史莱姆王发动强化攻击！伤害：{enhancedDamage}");
            player.TakeDamage(enhancedDamage);

            // 附带腐蚀（可把 enhancedCorrodeStacks 设为 0 关闭）
            if (enhancedCorrodeStacks > 0)
            {
                var playerStatus = player.GetComponent<StatusEffectManager>();
                if (playerStatus != null)
                {
                    playerStatus.AddStatus(StatusType.Corrode, enhancedCorrodeStacks);
                    Debug.Log($"玩家被施加 {enhancedCorrodeStacks} 层腐蚀");
                }
            }

            // 重置计数，下一轮重新普攻×2
            normalAttackCount = 0;
        }
    }
}