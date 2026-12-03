using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// 控制共用卡栏的水平滑动，并在战斗开始时解锁入选卡槽。
public class CardListUI : MonoBehaviour
{
    // 本场景的卡槽面板实例，由 Awake 注册。
    public static CardListUI Instance { get; private set; }

    // 场景中的全部战斗卡槽，战前只显示入选的卡。
    [Tooltip("战斗卡栏中的全部卡牌")]
    public List<Card> cardList;

    // 注册面板实例，确保动画进场前各卡槽处于锁定状态。
    private void Awake()
    {
        Instance = this;
        foreach (Card card in cardList) // card 是本轮锁定的卡槽。
        {
            card.DisableCard();
        }
    }

    // 准备提示结束后，按阳光余额解锁已显示的战斗卡槽。
    public void EnableCardList()
    {
        foreach (Card card in cardList) // card 是本轮解锁的卡槽。
        {
            if (card.gameObject.activeSelf) card.EnableCard();
        }
    }

    // 用放大后木框的左边缘对齐旧战斗位置，水平滑到锚点 X = 813.72，耗时 1 秒。
    public void ShowCardListUI()
    {
        GetComponent<RectTransform>().DOAnchorPosX(813.72f, 1f)
            .SetEase(Ease.OutBack)
            .SetLink(gameObject);
    }
}
