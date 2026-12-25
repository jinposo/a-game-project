    using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering; // SortingGroup 需要

public class CardUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerClickHandler
{
    [Header("卡牌 UI 元素引用")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descText;
    public Image artworkImage;

    public CardSO cardData { get; private set; }

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private Canvas rootCanvas;
    private SortingGroup sortingGroup;

    private bool isDragging = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = transform.localScale;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rootCanvas = FindRootCanvas();
        sortingGroup = GetComponent<SortingGroup>();
    }

    // 防止卡牌自己带了子 Canvas 时拿错缩放比例
    private Canvas FindRootCanvas()
    {
        Canvas[] canvases = GetComponentsInParent<Canvas>();
        foreach (var c in canvases)
        {
            if (c != null && c.isRootCanvas) return c;
        }
        return GetComponentInParent<Canvas>();
    }

    // 注入卡牌数据并刷新 UI
    public void Setup(CardSO data)
    {
        cardData = data;

        nameText.text = data.cardName;

        string desc = data.description;
        if (data.damageValue > 0 && RunManager.Instance != null)
        {
            int bonus = RunManager.Instance.GetAttackCardDamageBonus();
            if (bonus > 0)
            {
                int finalDamage = data.damageValue + bonus;
                desc += $"\n（当前伤害：{finalDamage}）";
            }
        }
        descText.text = desc;

        if (data.artwork != null)
        {
            artworkImage.sprite = data.artwork;
            artworkImage.color = Color.white;
        }
    }

    // ---------------- 鼠标悬停 ----------------

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isDragging) return;

        transform.localScale = originalScale * 1.2f;
        if (sortingGroup != null) sortingGroup.sortingOrder = 10;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isDragging) return;

        transform.localScale = originalScale;
        if (sortingGroup != null) sortingGroup.sortingOrder = 0;
    }

    // ---------------- 右键弃牌 ----------------

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && !isDragging)
        {
            if (DeckManager.Instance != null)
            {
                DeckManager.Instance.DiscardCard(this);
            }
        }
    }

    // ---------------- 拖拽 ----------------

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;

        transform.SetParent(rootCanvas.transform);

        if (sortingGroup != null) sortingGroup.sortingOrder = 20;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (rootCanvas == null) return;
        rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        canvasGroup.blocksRaycasts = true;

        if (sortingGroup != null) sortingGroup.sortingOrder = 0;

        // 拖到屏幕上半部分：打出
        if (Input.mousePosition.y > Screen.height / 2f)
        {
            PlayCard();
            return;
        }

        // 否则弹回手牌区
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalPosition;
        transform.localScale = originalScale;
    }

    // ---------------- 打出结算 ----------------

    private void PlayCard()
    {
        if (cardData == null)
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log($"打出了卡牌：{cardData.cardName}");

        // 1. 伤害（含饰品攻击牌加成）
        if (cardData.damageValue > 0)
        {
            int bonus = RunManager.Instance != null
                ? RunManager.Instance.GetAttackCardDamageBonus()
                : 0;

            int finalDamage = cardData.damageValue + bonus;

            Debug.Log($"攻击牌最终伤害：{cardData.damageValue} + 饰品加成 {bonus} = {finalDamage}");

            EnemyUnit[] enemies = FindObjectsOfType<EnemyUnit>();
            foreach (EnemyUnit enemy in enemies)
            {
                if (enemy != null && enemy.currentHealth > 0)
                    enemy.TakeDamage(finalDamage);
            }
        }

        // 2. 百分比减伤
        if (cardData.damageReductionBonus > 0f)
        {
            PlayerUnit player = FindObjectOfType<PlayerUnit>();
            if (player != null)
                player.GainDamageReduction(cardData.damageReductionBonus);
        }

        // 3. 施加状态
        if (cardData.applyStatus != StatusType.None && cardData.statusStacks > 0)
        {
            if (cardData.buffToSelf)
            {
                PlayerUnit player = FindObjectOfType<PlayerUnit>();
                if (player != null)
                {
                    var sm = player.GetComponent<StatusEffectManager>();
                    if (sm != null)
                        sm.AddStatus(cardData.applyStatus, cardData.statusStacks);
                }
            }
            else
            {
                EnemyUnit[] enemies = FindObjectsOfType<EnemyUnit>();
                foreach (var enemy in enemies)
                {
                    if (enemy == null) continue;
                    var sm = enemy.GetComponent<StatusEffectManager>();
                    if (sm != null)
                        sm.AddStatus(cardData.applyStatus, cardData.statusStacks);
                }
            }
        }

        // 4. 进入弃牌堆并销毁 UI
        if (DeckManager.Instance != null)
            DeckManager.Instance.OnCardPlayed(this);
        else
            Destroy(gameObject);
    }
}