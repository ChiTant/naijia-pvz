using System;
using DG.Tweening;
using UnityEngine;

// 管理奶僵的头盔护甲、逐帧贴合、破损换图和脱落特效。
[RequireComponent(typeof(SpriteRenderer))]
public sealed class NaijiangHeadwear : MonoBehaviour
{
    // 记录一帧身体精灵和头盔在该帧的佩戴位置。
    [Serializable]
    private struct FrameAnchor
    {
        public Sprite bodySprite; // 原行走或啃食动画中的一帧。
        public Vector2 position; // 头盔支点相对奶僵根节点的本地坐标，单位为 Unity 单位。
    }

    [SerializeField, Tooltip("完整头盔的护甲值")]
    private int maxArmor; // 该种头盔生成时可吸收的伤害总量。
    [SerializeField, Tooltip("按完整、轻损、重损的顺序填写")]
    private Sprite[] damageSprites; // 同一头盔的三个受损阶段精灵，支点均为佩戴位置。
    [SerializeField, Tooltip("每帧身体对应的头盔位置")]
    private FrameAnchor[] frameAnchors; // 对齐原有行走和啃食帧的头部位置。

    private int armor; // 当前护甲值，归零后本次生成的头盔永久脱落。
    internal int Armor => armor; // 剩余头盔耐久，供波次血量与命中音效读取。
    private SpriteRenderer bodyRenderer; // 奶僵根节点上由 Animator 换图的身体渲染器。
    private SpriteRenderer helmetRenderer; // 在身体前绘制头盔的子节点渲染器。
    private Sprite lastBodySprite; // 上次处理的身体帧，帧变化时才查找支点。

    // 初始化护甲，并缓存头盔和身体的渲染器。
    private void Awake()
    {
        armor = maxArmor;
        bodyRenderer = transform.parent.GetComponent<SpriteRenderer>();
        helmetRenderer = GetComponent<SpriteRenderer>();
        UpdatePose();
    }

    // Animator 更新身体精灵后，将头盔对齐到对应帧的头部。
    private void LateUpdate()
    {
        if (armor > 0)
            UpdatePose();
    }

    // 查找当前身体帧的佩戴支点。没有佩戴位置的帧隐藏头盔。
    private void UpdatePose()
    {
        Sprite bodySprite = bodyRenderer.sprite; // 当前 Animator 输出的身体帧。
        if (bodySprite == lastBodySprite)
            return;

        lastBodySprite = bodySprite;
        foreach (FrameAnchor anchor in frameAnchors) // 当前待匹配的身体帧和佩戴位置。
        {
            if (anchor.bodySprite != bodySprite)
                continue;

            transform.localPosition = anchor.position;
            helmetRenderer.enabled = true;
            return;
        }

        helmetRenderer.enabled = false;
    }

    // 由本体在受击时传入正数 damage，返回护甲吸收后应扣除的本体伤害。
    public int AbsorbDamage(int damage)
    {
        if (armor == 0)
            return damage;

        int absorbed = Mathf.Min(armor, damage); // 本次由头盔承受的实际伤害。
        armor -= absorbed;
        if (armor == 0)
        {
            DropHelmet();
        }
        else
        {
            // 沿用原版的整数阈值，剩余护甲低于三分之二和三分之一时各换一次图。
            int stage = armor < maxArmor / 3 ? 2 : armor < maxArmor * 2 / 3 ? 1 : 0; // 当前破损贴图下标。
            helmetRenderer.sprite = damageSprites[stage];
        }

        return damage - absorbed;
    }

    // 隐藏佩戴中的头盔，从当前头部位置抛出一个独立的重损头盔。
    private void DropHelmet()
    {
        UpdatePose();
        bool wasVisible = helmetRenderer.enabled; // 身体是否还在有佩戴支点的帧上。
        helmetRenderer.enabled = false;
        if (!wasVisible)
            return;

        Transform zombie = transform.parent; // 用于计算当前草坪行落点的本体根节点。
        GameObject droppedHelmet = new GameObject("naijiang_dropped_helmet"); // 独立掉落物，本体倒地也可以播完。
        droppedHelmet.transform.SetPositionAndRotation(transform.position, transform.rotation);
        droppedHelmet.transform.localScale = transform.lossyScale;

        SpriteRenderer droppedRenderer = droppedHelmet.AddComponent<SpriteRenderer>(); // 绘制正在翻落的头盔。
        droppedRenderer.sprite = damageSprites[2];
        droppedRenderer.sortingLayerID = helmetRenderer.sortingLayerID;
        droppedRenderer.sortingOrder = helmetRenderer.sortingOrder;

        Vector3 crest = transform.position + zombie.TransformVector(new Vector3(-0.16f, 0.18f, 0f)); // 抛起最高点的世界坐标。
        Vector3 ground = zombie.TransformPoint(new Vector3(-0.52f, -0.96f, 0f)); // 同一草坪行上头盔落稳的世界坐标。
        DOTween.Sequence().SetLink(droppedHelmet)
            .Append(droppedHelmet.transform.DOMove(crest, 0.13f).SetEase(Ease.OutQuad))
            .Append(droppedHelmet.transform.DOMove(ground, 0.37f).SetEase(Ease.InQuad))
            .Insert(0f, droppedHelmet.transform.DORotate(new Vector3(0f, 0f, -100f), 0.5f))
            .OnComplete(() => Destroy(droppedHelmet, 2f)); // 落稳两秒后移除。
    }
}
