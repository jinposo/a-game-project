using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// 地图节点类型
public enum MapNodeType
{
    Battle,   // 普通战斗
    Campfire, // 篝火
    Elite,    // 精英战斗
    Boss      // Boss 战（第 10 层固定出现）
}

public class MapController : MonoBehaviour
{
    [Header("地图信息 UI")]
    public TextMeshProUGUI floorText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI relicText;
    public TextMeshProUGUI deckCountText;

    [Header("两个方向选项 UI")]
    public Button optionButtonA;
    public TextMeshProUGUI optionTextA;
    public Button optionButtonB;
    public TextMeshProUGUI optionTextB;

    [Header("节点池（非Boss层从中不放回抽2个不同项）")]
    public List<MapNodeType> optionPool = new List<MapNodeType>
    {
        MapNodeType.Battle,
        MapNodeType.Elite,
        MapNodeType.Campfire
    };

    [Header("篝火 UI")]
    public CampfireUI campfireUI;

    private MapNodeType optionTypeA;
    private MapNodeType optionTypeB;
    private bool optionSelected = false;

    void Start()
    {
        optionSelected = false;

        RefreshInfoUI();
        GenerateTwoOptions();

        if (optionButtonA != null)
        {
            optionButtonA.onClick.RemoveAllListeners();
            optionButtonA.onClick.AddListener(() => OnSelectOption(optionTypeA));
        }

        if (optionButtonB != null)
        {
            optionButtonB.onClick.RemoveAllListeners();
            optionButtonB.onClick.AddListener(() => OnSelectOption(optionTypeB));
        }
        AudioManager.PlayMapBGM();
    }

    // 刷新顶部地图信息
    private void RefreshInfoUI()
    {
        if (RunManager.Instance == null) return;

        if (floorText != null)
            floorText.text = $"第 {RunManager.Instance.floor} 层";

        if (goldText != null)
            goldText.text = $"金币：{RunManager.Instance.gold}";

        if (deckCountText != null)
            deckCountText.text = $"牌组：{RunManager.Instance.deck.Count} 张";

        if (relicText != null)
        {
            if (RunManager.Instance.relics.Count == 0)
            {
                relicText.text = "饰品：无";
            }
            else
            {
                string names = "";
                foreach (var r in RunManager.Instance.relics)
                {
                    if (r != null) names += r.relicName + "  ";
                }
                relicText.text = $"饰品：{names}";
            }
        }
    }

    // 生成当前层的探索选项
    private void GenerateTwoOptions()
    {
        // 1. 第 10 层（Boss 层）固定只出现 Boss
        if (RunManager.Instance != null &&
            RunManager.Instance.floor >= RunManager.Instance.bossFloor)
        {
            optionTypeA = MapNodeType.Boss;

            if (optionButtonA != null)
            {
                optionButtonA.gameObject.SetActive(true);
                optionButtonA.interactable = true;
            }

            if (optionButtonB != null)
                optionButtonB.gameObject.SetActive(false);

            ApplyOptionUI(optionButtonA, optionTextA, optionTypeA);
            return;
        }

        // 2. 非 Boss 层：恢复两个按钮显示
        if (optionButtonA != null)
        {
            optionButtonA.gameObject.SetActive(true);
            optionButtonA.interactable = true;
        }

        if (optionButtonB != null)
        {
            optionButtonB.gameObject.SetActive(true);
            optionButtonB.interactable = true;
        }

        // 3. 从节点池不放回抽 2 个不同项
        if (optionPool == null || optionPool.Count == 0)
        {
            optionTypeA = MapNodeType.Battle;
            optionTypeB = MapNodeType.Campfire;
        }
        else if (optionPool.Count == 1)
        {
            optionTypeA = optionPool[0];
            optionTypeB = optionPool[0];
        }
        else
        {
            int firstIndex = Random.Range(0, optionPool.Count);
            optionTypeA = optionPool[firstIndex];

            List<MapNodeType> remaining = new List<MapNodeType>(optionPool);
            remaining.RemoveAt(firstIndex);
            optionTypeB = remaining[Random.Range(0, remaining.Count)];

            // 50% 概率交换左右位置
            if (Random.value > 0.5f)
            {
                MapNodeType temp = optionTypeA;
                optionTypeA = optionTypeB;
                optionTypeB = temp;
            }
        }

        ApplyOptionUI(optionButtonA, optionTextA, optionTypeA);
        ApplyOptionUI(optionButtonB, optionTextB, optionTypeB);
    }

    private void ApplyOptionUI(Button btn, TextMeshProUGUI text, MapNodeType type)
    {
        if (btn != null)
            btn.interactable = true;

        if (text != null)
            text.text = GetOptionDescription(type);
    }

    private string GetOptionDescription(MapNodeType type)
    {
        switch (type)
        {
            case MapNodeType.Battle:
                return "普通战斗\n击败敌人获取金币、饰品与卡牌";

            case MapNodeType.Campfire:
                return "篝火\n升级卡牌 / 获得饰品 / 卡牌 / 金币 / 生命";

            case MapNodeType.Elite:
                return "精英战斗\n敌人更强，但奖励更丰厚";

            case MapNodeType.Boss:
                return "史莱姆王（Boss）\n最终挑战，击败后通关";

            default:
                return type.ToString();
        }
    }

    // 玩家点击其中一个方向
    private void OnSelectOption(MapNodeType type)
    {
        // 防止重复点击 / 篝火已打开时误触
        if (optionSelected) return;
        if (campfireUI != null && campfireUI.IsOpen) return;

        optionSelected = true;

        // 立即锁定两个按钮，防止加载前连点
        if (optionButtonA != null) optionButtonA.interactable = false;
        if (optionButtonB != null) optionButtonB.interactable = false;

        switch (type)
        {
            case MapNodeType.Battle:
                if (RunManager.Instance != null)
                {
                    RunManager.Instance.isEliteBattle = false;
                    RunManager.Instance.isBossBattle = false;
                }
                SceneManager.LoadScene("BattleScene");
                break;

            case MapNodeType.Elite:
                if (RunManager.Instance != null)
                {
                    RunManager.Instance.isEliteBattle = true;
                    RunManager.Instance.isBossBattle = false;
                }
                SceneManager.LoadScene("EliteBattleScene");
                break;

            case MapNodeType.Boss:
                if (RunManager.Instance != null)
                {
                    RunManager.Instance.isEliteBattle = false;
                    RunManager.Instance.isBossBattle = true;
                }
                SceneManager.LoadScene("BossScene");
                break;

            case MapNodeType.Campfire:
                if (campfireUI != null)
                {
                    campfireUI.OpenCampfire();
                }
                else
                {
                    Debug.LogError("CampfireUI 未绑定！");
                    optionSelected = false;
                }
                break;
        }
    }
}