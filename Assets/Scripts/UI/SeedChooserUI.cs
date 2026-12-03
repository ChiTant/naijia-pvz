using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 管理战前阵容、候选按钮和卡片飞入飞回的界面动画。
public class SeedChooserUI : MonoBehaviour
{
    // 同一种植物在候选区和战斗栏中的对应关系。
    [Serializable]
    private struct Candidate
    {
        public Button button; // 候选区的彩卡按钮。
        public Card card; // 同一植物在战斗栏中的卡槽。
    }

    [SerializeField, Tooltip("候选按钮与战斗卡槽的对应关系")]
    private Candidate[] candidates;

    [SerializeField, Tooltip("确认阵容的按钮")]
    private Button startButton;

    private const float FlightDuration = 0.25f; // 单张卡飞入或飞回的秒数。
    private const int MaxSlots = 7; // 顶部木框实际容纳的战斗卡数，候选植物可多于此数。
    private readonly List<Card> selected = new List<Card>(); // 按点击顺序排列的入选卡。
    private readonly HashSet<Card> flying = new HashSet<Card>(); // 尚在飞行、暂不可再次点击的卡。
    private Vector2[] slotPositions; // 顶部卡栏从左到右的锚点坐标。
    private RectTransform canvasRect; // 临时卡面的父级，也是飞行坐标的基准。
    private bool isChoosing; // 当前是否接受战前选卡输入。

    // 缓存画布并绑定每张候选卡的点击入口。
    private void Awake()
    {
        canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        foreach (Candidate candidate in candidates) // 当前要绑定的按钮与卡槽。
            candidate.button.onClick.AddListener(() => Select(candidate));
    }

    // 镜头停在右侧时打开选卡，bar 是承载入选卡的顶部卡栏。
    public void Open(CardListUI bar)
    {
        Debug.Assert(candidates.Length == bar.cardList.Count, "候选按钮与战斗卡槽数量应一致。", this);
        slotPositions = new Vector2[bar.cardList.Count];
        for (int i = 0; i < bar.cardList.Count; i++) // i 是场景卡槽下标，随后按位置排序。
        {
            Card card = bar.cardList[i]; // 正在记录位置并收起的战斗卡。
            slotPositions[i] = ((RectTransform)card.transform).anchoredPosition;
            card.DisableCard();
            card.gameObject.SetActive(false);
        }
        Array.Sort(slotPositions, (left, right) => left.x.CompareTo(right.x)); // 比较两个卡槽的横坐标。
        Array.Resize(ref slotPositions, Mathf.Min(MaxSlots, slotPositions.Length));

        isChoosing = true;
        gameObject.SetActive(true);
        RefreshControls();
    }

    // 有入选卡且飞行动画结束时确认，返回 true 表示可以播放回程镜头。
    public bool TryConfirm()
    {
        if (!isChoosing || selected.Count == 0 || flying.Count != 0) return false;

        isChoosing = false;
        foreach (Card card in selected) // 当前要切换成战斗锁定状态的入选卡。
            card.DisableCard();

        gameObject.SetActive(false);
        return true;
    }

    // 点下方候选卡时加入阵容，candidate 提供候选按钮和要填入顶部的卡槽。
    private void Select(Candidate candidate)
    {
        Card card = candidate.card; // 本次选择的战斗卡。
        if (!isChoosing || selected.Count >= slotPositions.Length || selected.Contains(card) || flying.Contains(card)) return;

        selected.Add(card);
        AudioManager.Instance?.PlaySFX(Config.ButtonClickSound);
        ArrangeSelectedCards();
        candidate.button.interactable = false;
        FlyCard(candidate, (RectTransform)candidate.button.transform, (RectTransform)card.transform, () =>
        {
            card.ShowChooserPreview(() => Return(candidate));
            card.gameObject.SetActive(true);
        });
    }

    // 点顶部亮卡时移出阵容，candidate 指定退回到下方的哪张候选卡。
    private void Return(Candidate candidate)
    {
        Card card = candidate.card; // 本次退回的战斗卡。
        if (!isChoosing || flying.Contains(card) || !selected.Remove(card)) return;

        AudioManager.Instance?.PlaySFX(Config.ButtonClickSound);
        FlyCard(candidate, (RectTransform)card.transform, (RectTransform)candidate.button.transform,
            () => candidate.button.interactable = true);
        card.DisableCard();
        card.gameObject.SetActive(false);
        ArrangeSelectedCards();
    }

    // 按入选顺序填满左侧卡槽，移除一张后让右边的卡补位。
    private void ArrangeSelectedCards()
    {
        for (int i = 0; i < selected.Count; i++) // i 是当前入选卡的顺位和目标槽号。
            ((RectTransform)selected[i].transform).anchoredPosition = slotPositions[i];
    }

    // candidate 提供彩卡图，from 和 to 是飞行两端，onLanded 在卡面抵达后切换真实界面。
    private void FlyCard(Candidate candidate, RectTransform from, RectTransform to, Action onLanded)
    {
        flying.Add(candidate.card);
        RefreshControls();

        GameObject flight = new GameObject("Flying Seed Card", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); // 飞行用的临时卡面。
        RectTransform flightRect = (RectTransform)flight.transform; // 在根画布内移动和缩放。
        flightRect.SetParent(canvasRect, false);
        Image image = flight.GetComponent<Image>(); // 复用候选区的彩卡，并让鼠标点击穿透。
        image.sprite = candidate.button.image.sprite;
        image.raycastTarget = false;

        Rect origin = GetCanvasRect(from); // 启动时缓存起点，防止退牌补位使起点变化。
        flightRect.localPosition = origin.center;
        flightRect.sizeDelta = origin.size;
        DOVirtual.Float(0f, 1f, FlightDuration, progress => // progress 是动画经过缓动后的插值比例。
        {
            Rect target = GetCanvasRect(to); // 实时读取终点，其他卡退回时飞行中的卡也能补位。
            flightRect.localPosition = Vector2.LerpUnclamped(origin.center, target.center, progress);
            flightRect.sizeDelta = Vector2.LerpUnclamped(origin.size, target.size, progress);
        }).SetEase(Ease.OutCubic).SetLink(flight).OnComplete(() =>
        {
            flying.Remove(candidate.card);
            onLanded();
            Destroy(flight);
            RefreshControls();
        });
    }

    // 将 rect 的界面范围换算成根画布本地矩形，供临时卡面对齐位置和大小。
    private Rect GetCanvasRect(RectTransform rect)
    {
        Camera sourceCamera = rect.GetComponentInParent<Canvas>().rootCanvas.worldCamera; // 卡栏用主相机，覆盖界面的候选区返回 null。
        Vector2 screenMin = RectTransformUtility.WorldToScreenPoint(sourceCamera, rect.TransformPoint(rect.rect.min)); // 左下角的屏幕像素位置。
        Vector2 screenMax = RectTransformUtility.WorldToScreenPoint(sourceCamera, rect.TransformPoint(rect.rect.max)); // 右上角的屏幕像素位置。
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenMin, null, out Vector2 min); // 左下角在覆盖画布中的本地坐标。
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenMax, null, out Vector2 max); // 右上角在覆盖画布中的本地坐标。
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    // 同步确认按钮状态，并在当前按钮消失或禁用后恢复键盘导航焦点。
    private void RefreshControls()
    {
        foreach (Candidate candidate in candidates) // 按实际槽位容量更新候选卡可选状态。
            candidate.button.interactable = selected.Count < slotPositions.Length &&
                !selected.Contains(candidate.card) && !flying.Contains(candidate.card);
        startButton.interactable = selected.Count > 0 && flying.Count == 0;
        EventSystem events = EventSystem.current; // 当前场景的 UI 事件系统。
        if (events == null) return;

        GameObject focused = events.currentSelectedGameObject; // 键盘或手柄当前聚焦的对象。
        if (focused != null && focused.activeInHierarchy &&
            (!focused.TryGetComponent<Selectable>(out var selectable) || selectable.IsInteractable())) return; // selectable 是已聚焦的可选控件。

        foreach (Candidate candidate in candidates) // 查找第一个仍能选入的按钮。
        {
            if (!candidate.button.interactable) continue;
            candidate.button.Select();
            return;
        }
        if (startButton.interactable) startButton.Select();
    }
}
