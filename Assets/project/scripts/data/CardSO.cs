using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card System/Card")]
public class CardSO : ScriptableObject
{
    public string cardName;
    [TextArea] public string description;
    public Sprite artwork;

    [Header("效果数值")]
    public int damageValue = 0;              // 对敌人造成的伤害（0表示不造成伤害）
    [Range(0f, 1f)] public float damageReductionBonus = 0f; // 增加减伤，0.3 = 30%
    [Header("Buff 效果")]
    public StatusType applyStatus = StatusType.None;
    public int statusStacks = 0;
    public bool buffToSelf = false; // false=给敌人加（燃烧/腐蚀），true=给自己加
    [Header("被弃置时触发的效果")]
    public int discardDamage = 0;          // 弃置时对敌人造成伤害
    public int discardDrawCount = 0;       // 弃置时抽牌
    [Range(0f, 1f)] public float discardReductionBonus = 0f; // 弃置时获得减伤（0.2 = 20%）
    public StatusType discardStatus = StatusType.None;
    public int discardStatusStacks = 0;
    public bool discardStatusToSelf = false; // true=给自己，false=给敌人
}