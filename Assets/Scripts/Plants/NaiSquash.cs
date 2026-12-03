using System.Collections.Generic;
using UnityEngine;

// 奶窝瓜：同路近距离索敌，生气蓄力后跳砸一次并消失。
public sealed class NaiSquash : Plant
{
    private const int Damage = 1800; // 落点内每只僵尸承受的伤害。
    private const float Windup = 0.65f; // 从发怒到跳起的秒数。
    private const float Flight = 0.55f; // 跳跃至砸地的秒数。
    private const float Recovery = 0.45f; // 压扁后停留、淡出并消失的秒数。
    private const float JumpHeight = 1.8f; // 跳起的最大世界高度。

    public SpriteRenderer idle; // 待机立绘层。
    public SpriteRenderer angry; // 发怒立绘层。
    public AudioClip noticeSound; // 发现目标的窝瓜音效。
    public AudioClip impactSound; // 砸地音效。

    private Transform body; // 动画共同支点，位于脚底。
    private Vector3 restPosition; // 支点在植物根节点下的初始局部坐标。
    private Vector3 restScale; // 正常立绘缩放。
    private float tileWidth; // 同路相邻格心世界距离。
    private float laneMinY, laneMaxY; // 本路上下边界的世界坐标。
    private float lawnMinX, lawnMaxX; // 本路草坪左右边界。
    private Collider2D target; // 已锁定的僵尸身体碰撞框。
    private float attackAge = -1f; // 攻击已进行的秒数，负值表示待机。
    private float landingX; // 本次砸击的世界 X 坐标。
    private bool launched, landed; // 确保离地和伤害结算只发生一次。
    private readonly List<Collider2D> hits = new List<Collider2D>(); // 复用敌方碰撞查询结果。

    // 手持状态只显示待机立绘；预先缓存动画支点和基类受击高亮。
    protected override void Awake()
    {
        base.Awake();
        Debug.Assert(idle != null && angry != null && idle.transform.parent == angry.transform.parent, this);
        body = idle.transform.parent;
        restPosition = body.localPosition;
        restScale = body.localScale;
        SetAnger(0f);
    }

    // cell 是已接收植物的种植格；right 对单格植物为空。缓存实际格距和行边界。
    public override void TransitionToEnable(Cell cell, Cell right = null)
    {
        base.TransitionToEnable(cell, right);
        Vector3 center = cell.transform.position; // 所在种植格的中心。
        Bounds bounds = cell.GetComponent<Collider2D>().bounds; // 格子的实际触发框。
        tileWidth = float.PositiveInfinity;
        lawnMinX = lawnMaxX = center.x;
        laneMinY = center.y - bounds.size.y * 0.5f;
        laneMaxY = center.y + bounds.size.y * 0.5f;
        foreach (Cell other in cell.transform.parent.GetComponentsInChildren<Cell>()) // 草坪格子候选。
        {
            Vector3 p = other.transform.position; // 候选格中心。
            if (Mathf.Approximately(p.y, center.y))
            {
                lawnMinX = Mathf.Min(lawnMinX, p.x);
                lawnMaxX = Mathf.Max(lawnMaxX, p.x);
                if (other != cell) tileWidth = Mathf.Min(tileWidth, Mathf.Abs(p.x - center.x));
            }
            else if (p.y < center.y) laneMinY = Mathf.Max(laneMinY, (p.y + center.y) * 0.5f);
            else laneMaxY = Mathf.Min(laneMaxY, (p.y + center.y) * 0.5f);
        }
        if (float.IsInfinity(tileWidth)) tileWidth = bounds.size.x;
        lawnMinX -= tileWidth * 0.5f;
        lawnMaxX += tileWidth * 0.5f;
        Debug.Assert(tileWidth > 0f && laneMaxY > laneMinY, this);
    }

    // 仅在成功种植后推进待机、发怒、跳跃和落地动画。
    protected override void EnableUpdate()
    {
        if (attackAge < 0f)
        {
            target = FindTarget();
            if (target == null)
            {
                float breath = Mathf.Sin(Time.time * 3f) * 0.025f; // 待机轻微呼吸幅度。
                Pose(0f, 0f, 1f - breath, 1f + breath);
                return;
            }
            attackAge = 0f;
            landingX = target.bounds.center.x;
            GetComponent<Collider2D>().enabled = false; // 攻击承诺后不能再被啃食或铲除。
            GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = 65; // 发怒、腾空和落地时覆盖近身僵尸。
            if (noticeSound != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(noticeSound);
        }

        attackAge += Time.deltaTime;
        SetAnger(Mathf.Clamp01(attackAge / 0.12f));
        if (attackAge < Windup)
        {
            if (target != null && target.enabled) landingX = target.bounds.center.x;
            float t = Mathf.SmoothStep(0f, 1f, attackAge / Windup); // 蓄力压缩进度。
            Pose(0f, 0f, 1f + 0.20f * t, 1f - 0.23f * t);
            return;
        }

        if (!launched)
        {
            launched = true;
            if (target != null && target.enabled) landingX = target.bounds.center.x;
            landingX = Mathf.Clamp(landingX, lawnMinX, lawnMaxX);
        }

        float dx = landingX - transform.position.x; // 落点相对原种植位置的横向位移。
        if (attackAge < Windup + Flight)
        {
            float t = Mathf.Clamp01((attackAge - Windup) / Flight); // 飞行进度。
            float height = 4f * JumpHeight * t * (1f - t); // 抛物线抬升高度。
            float stretch = Mathf.Sin(t * Mathf.PI) * 0.13f; // 腾空拉伸幅度。
            Pose(dx * t, height, 1f - stretch, 1f + stretch);
            return;
        }

        if (!landed)
        {
            landed = true;
            Crush();
            ReleaseCell();
            if (impactSound != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(impactSound);
        }
        float end = Mathf.Clamp01((attackAge - Windup - Flight) / Recovery); // 压扁和淡出进度。
        Pose(dx, 0f, Mathf.Lerp(1.35f, 1.12f, end), Mathf.Lerp(0.28f, 0.16f, end));
        angry.color = new Color(1f, 1f, 1f, 1f - Mathf.InverseLerp(0.35f, 1f, end));
        if (end >= 1f) RemoveFromLawn();
    }

    // 在本路范围内查询敌人；minX、maxX 是范围左右边界，按碰撞框中心排除其他路。
    private void Query(float minX, float maxX)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = true }; // 仅查询现有 Enemy 层触发框。
        filter.SetLayerMask(LayerMask.GetMask("Enemy"));
        Physics2D.OverlapBox(new Vector2((minX + maxX) * 0.5f, (laneMinY + laneMaxY) * 0.5f),
            new Vector2(maxX - minX, laneMaxY - laneMinY), 0f, filter, hits);
        for (int i = hits.Count - 1; i >= 0; i--) // 剔除碰撞框跨边但中心不在范围内的目标。
        {
            Vector2 p = hits[i].bounds.center; // 僵尸身体碰撞中心。
            if (p.x < minX || p.x > maxX || p.y < laneMinY || p.y >= laneMaxY ||
                !hits[i].TryGetComponent<IZombieDamageable>(out _))
                hits.RemoveAt(i);
        }
    }

    // 搜索前方 1.5 格、身后 0.5 格的最近可伤害僵尸。
    private Collider2D FindTarget()
    {
        float x = transform.position.x; // 原种植格中心世界 X。
        Query(Mathf.Max(lawnMinX, x - tileWidth * 0.5f), Mathf.Min(lawnMaxX, x + tileWidth * 1.5f));
        Collider2D nearest = null; // 最近的有效敌人。
        float bestDistance = float.PositiveInfinity; // 迄今最小水平距离。
        foreach (Collider2D hit in hits) // 当前候选敌人。
        {
            float distance = Mathf.Abs(hit.bounds.center.x - x); // 到该候选的水平距离。
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            nearest = hit;
        }
        return nearest;
    }

    // 落点中心左右各半格，同路每个僵尸只承受一次伤害，护甲由现有接口处理。
    private void Crush()
    {
        Query(Mathf.Max(lawnMinX, landingX - tileWidth * 0.5f), Mathf.Min(lawnMaxX, landingX + tileWidth * 0.5f));
        foreach (Collider2D hit in hits) // 本次落点内的敌方身体。
        {
            // zombie 是碰撞体上接收伤害的僵尸组件。
            if (hit.TryGetComponent(out IZombieDamageable zombie))
                zombie.TakeDamage(Damage);
        }
    }

    // t 为发怒立绘的混合比例，两张立绘在相同支点快速交叉淡入淡出。
    private void SetAnger(float t)
    {
        idle.color = new Color(1f, 1f, 1f, 1f - t);
        angry.color = new Color(1f, 1f, 1f, t);
    }

    // offsetX 和 height 为局部位移，widthScale、heightScale 为相对基准的宽高倍率。
    private void Pose(float offsetX, float height, float widthScale, float heightScale)
    {
        body.localPosition = restPosition + new Vector3(offsetX, height, 0f);
        body.localScale = Vector3.Scale(restScale, new Vector3(widthScale, heightScale, 1f));
    }
}
