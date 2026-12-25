using UnityEngine;

[CreateAssetMenu(fileName = "New Relic", menuName = "Card System/Relic")]
public class RelicSO : ScriptableObject
{
    public string relicName = "新饰品";
    [TextArea] public string description;
    public Sprite icon;

    [Header("整局生效的永久效果")]
    public float bonusDamageReduction = 0f; // 永久减伤，0.1 = 10%
    public int bonusMaxHealth = 0;
    public int bonusGoldOnPickup = 0;

    [Header("攻击牌加成")]
    public int bonusAttackCardDamage = 0;   // 攻击牌伤害 +N（例如 2）
}
