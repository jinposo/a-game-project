using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BattleController : MonoBehaviour
{
    [Header("场景引用")]
    public Button endTurnButton;
    public EnemyUnit enemy;
    public PlayerUnit player;

    [Header("结算 UI")]
    public BattleResultUI resultUI;

    private bool isPlayerTurn = false;
    private bool battleInitialized = false;
    private bool isBattleOver = false;

    void Start()
    {
        if (battleInitialized) return;
        battleInitialized = true;

        if (endTurnButton != null)
        {
            endTurnButton.onClick.RemoveAllListeners();
            endTurnButton.onClick.AddListener(OnEndTurnClicked);
            endTurnButton.interactable = false;
        }

        // 1. 先应用整局饰品加成
        if (RunManager.Instance != null && player != null)
        {
            RunManager.Instance.ApplyRelicsToPlayer(player);
        }

        // 2. 订阅死亡事件（敌人和玩家都要订阅）
        if (enemy != null)
            enemy.OnEnemyDied += OnEnemyDied;

        if (player != null)
            player.OnPlayerDied += OnPlayerDied;

        Debug.Log("战斗开始：玩家先手！");
        StartCoroutine(StartPlayerTurn());
        if (RunManager.Instance != null && enemy != null)
        {
            enemy.ApplyFloorScaling(RunManager.Instance.floor);
        }
        bool isBoss = RunManager.Instance != null && RunManager.Instance.isBossBattle;
        AudioManager.PlayBattleBGM(isBoss);
    }

    void OnDestroy()
    {
        if (enemy != null) enemy.OnEnemyDied -= OnEnemyDied;
        if (player != null) player.OnPlayerDied -= OnPlayerDied;
    }

    private IEnumerator StartPlayerTurn()
    {
        if (isBattleOver) yield break;

        isPlayerTurn = true;

        if (player != null)
            player.ClearTurnReduction();

        if (DeckManager.Instance != null)
            DeckManager.Instance.DrawCards(4);

        yield return null;

        if (endTurnButton != null)
            endTurnButton.interactable = true;

        Debug.Log("=== 玩家回合开始 ===");
    }

    public void OnEndTurnClicked()
    {
        if (!isPlayerTurn || isBattleOver) return;

        isPlayerTurn = false;
        if (endTurnButton != null) endTurnButton.interactable = false;

        StartCoroutine(EnemyTurn());
    }

    private IEnumerator EnemyTurn()
    {
        if (isBattleOver) yield break;

        Debug.Log("=== 玩家回合结束，进入敌人回合 ===");

        // 1. 回合结束 Buff 结算
        if (player != null)
        {
            var psm = player.GetComponent<StatusEffectManager>();
            if (psm != null) psm.OnTurnEnd();
        }

        if (enemy != null && enemy.currentHealth > 0)
        {
            var esm = enemy.GetComponent<StatusEffectManager>();
            if (esm != null) esm.OnTurnEnd();
        }

        // 统一检查战斗是否结束（Buff 可能把敌人或玩家打死）
        CheckBattleEnd();
        if (isBattleOver) yield break;

        yield return new WaitForSeconds(0.4f);

        // 2. 敌人攻击
        if (enemy != null && enemy.currentHealth > 0 && player != null && !player.IsDead)
        {
            enemy.TakeTurn(player);
        }

        CheckBattleEnd();
        if (isBattleOver) yield break;

        yield return new WaitForSeconds(0.4f);
        StartCoroutine(StartPlayerTurn());
    }

    private void CheckBattleEnd()
    {
        if (isBattleOver) return;

        // 敌人死亡 -> 胜利
        if (enemy == null || enemy.currentHealth <= 0)
        {
            isBattleOver = true;
            isPlayerTurn = false;
            if (endTurnButton != null) endTurnButton.interactable = false;

            Debug.Log("战斗结束：玩家胜利");
            if (resultUI != null) resultUI.ShowVictory();
            return;
        }

        // 玩家死亡 -> 失败
        if (player != null && player.currentHealth <= 0)
        {
            isBattleOver = true;
            isPlayerTurn = false;
            if (endTurnButton != null) endTurnButton.interactable = false;

            Debug.Log("战斗结束：玩家失败");
            if (resultUI != null) resultUI.ShowDefeat();
        }
    }

    private void OnPlayerDied()
    {
        CheckBattleEnd();
    }
    private void OnEnemyDied()
    {
        CheckBattleEnd();
    }
}