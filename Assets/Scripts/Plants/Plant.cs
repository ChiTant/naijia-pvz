using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 植物生命周期中用于选择每帧行为的状态。
enum PlantState
{
    Enable,  // 已种下，可以攻击或生产阳光
    Disable, // 手持预览，跟随鼠标
}

// 所有植物共用的基类，负责从鼠标上的预览切换到种下后的工作状态。
public class Plant : MonoBehaviour
{
    private const float BitePastCenterAllowance = 0.05f; // 僵尸身体中心可越过种植格中心的距离，单位为世界单位。

    // 当前处于手持预览还是已种植状态，创建时默认为手持预览。
    PlantState plantState = PlantState.Disable;
    // 与卡槽约定的植物类型，供 HandManager 查找本预制体。
    [Tooltip("该植物对应的植物类型")]
    public PlantType plantType = PlantType.Sunflower;

    public int HP = 100; // 植物的生命值，受攻击时减少，减到 0 时死亡。
    private HitFlash hitFlash; // 控制植物各层精灵受伤时的淡出高亮。
    private float? lawnLaneRightEdge; // 本行草坪右缘的世界 X，首次索敌时读取。
    protected Cell PlantedCell { get; private set; } // 当前占用的种植格，手持或离格后为空。

    private Cell secondCell; // 双格植物同时占用的右格。

    // 手持预览从创建时就保持静止，种植后才启用动画。
    protected virtual void Awake()
    {
        hitFlash = new HitFlash(this, 75f / 255f); // 原版植物被啃时的峰值亮度比例。
        TransitionToDisable();
    }
    // 每帧按当前植物状态分发到对应的更新方法。
    void Update()
    {
        hitFlash.Update();
        switch (plantState)
        {
            case PlantState.Enable:
                EnableUpdate();
                break;
            case PlantState.Disable:
                DisableUpdate();
                break;
            default:
                break;
        }
    }
    // 种下后每帧调用。具体植物在这里实现自己的行为，例如向日葵为下一次产阳光计时。
    protected virtual void EnableUpdate()
    {

    }
    // 手持期间的更新入口，目前位置由 HandManager 控制，此处没有额外行为。
    void DisableUpdate()
    {

    }
    // 切到手持预览，并关闭动画和碰撞。
     void TransitionToDisable()
    {
        plantState = PlantState.Disable;
        // animator 是植物自身可选的动画组件。
        if (TryGetComponent<Animator>(out var animator))
            animator.enabled = false;
            GetComponent<Collider2D>().enabled=false;
    }
    // 种植成功后由 cell（接收植物的格子）调用，记录归属并开启碰撞和已有的 Animator。
    public virtual void TransitionToEnable(Cell cell, Cell right = null)
    {
        secondCell = right; // right 是可选的第二个占用格。
        PlantedCell = cell;
        lawnLaneRightEdge = null;
        plantState = PlantState.Enable;
        // animator 是植物自身可选的动画组件。
        if (TryGetComponent<Animator>(out var animator))
            animator.enabled = true;
            GetComponent<Collider2D>().enabled=true;
    }

    // 种下后沿本行向右查询。enemyLayers 是敌人层，hits 接收按距离排序、中心已进草坪的命中。
    protected void FindLawnLaneEnemies(LayerMask enemyLayers, List<RaycastHit2D> hits)
    {
        float rightEdge = lawnLaneRightEdge ??= GetLawnLaneRightEdge(); // 草坪右缘的世界 X。
        Vector2 origin = transform.position; // 植物在本行格心上的世界坐标。
        ContactFilter2D filter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers }; // 沿用场景的触发器查询设置。
        filter.SetLayerMask(enemyLayers);
        Physics2D.Raycast(origin, Vector2.right, filter, hits, Mathf.Max(0f, rightEdge - origin.x));

        // 触发框的前缘可能先进入草坪，从后往前移除中心仍在草坪外的命中。
        for (int index = hits.Count - 1; index >= 0; index--) // index 是待检查命中的下标。
        {
            if (hits[index].collider.bounds.center.x > rightEdge)
                hits.RemoveAt(index);
        }
    }

    // 找到同排最右格，从外面沿格心高度射入，返回碰撞轮廓右缘的世界 X。
    private float GetLawnLaneRightEdge()
    {
        Cell rightCell = PlantedCell; // 目前找到的本行最右种植格。
        Vector3 plantedCenter = PlantedCell.transform.position; // 本行格心高度，使用世界坐标。
        foreach (Cell cell in PlantedCell.transform.parent.GetComponentsInChildren<Cell>()) // cell 是草坪中的一个种植格。
        {
            Vector3 center = cell.transform.position; // 候选格的世界坐标。
            if (Mathf.Approximately(center.y, plantedCenter.y) && center.x > rightCell.transform.position.x)
                rightCell = cell;
        }

        Collider2D rightCollider = rightCell.GetComponent<Collider2D>(); // 最右种植格的草坪轮廓。
        Vector2 outside = new Vector2(rightCollider.bounds.max.x + 1f, plantedCenter.y); // 草坪右缘外的射线起点。
        float reach = outside.x - rightCell.transform.position.x; // 向左射到最右格中心的距离。
        RaycastHit2D edge = Physics2D.Raycast(outside, Vector2.left, reach, 1 << rightCell.gameObject.layer); // 射线与本行草坪外缘的交点。
        return edge.collider == rightCollider ? edge.point.x : rightCell.transform.position.x;
    }

    // 移动型植物离开时释放种植格。只清除自己的占用记录。
    protected void ReleaseCell()
    {
        if (PlantedCell != null && PlantedCell.currentPlant == this)
            PlantedCell.currentPlant = null;

        if (secondCell != null && secondCell.currentPlant == this) secondCell.currentPlant = null;
        secondCell = null;
        PlantedCell = null;
    }
    
    // 触发框接触已种下的植物时调用。zombieBodyX 是僵尸碰撞框中心的世界 X 坐标。
    // 两类僵尸都朝左走，返回是否还未越过格心左侧的啃食边界。
    internal bool CanBeBittenFrom(float zombieBodyX)
    {
        return zombieBodyX >= (secondCell != null ? PlantedCell.transform.position.x : transform.position.x) - BitePastCenterAllowance;
    }

    // 扣除 damage 点生命值，非致命的正数伤害会触发高亮。
    public void TakeDamage(int damage)
    {
        if (HP <= 0) return;

        this.HP -= damage;
        if (this.HP <= 0)
        {
            OnLethalDamage();
            RemoveFromLawn();
        }
        else if (damage > 0)
        {
            hitFlash.Play();
        }
    }

    // 首次受到致命伤害时、离开种植格前调用，供植物触发死亡效果。
    protected virtual void OnLethalDamage()
    {
    }
    // selected 为真时持续显示铲子悬停提示，移开后恢复当前受击亮度。
    internal void SetShovelHighlight(bool selected) => hitFlash.SetHighlighted(selected);

    // 被铲除或生命耗尽时立即释放全部占用格，并销毁整株。
    internal void RemoveFromLawn()
    {
        ReleaseCell();
        Destroy(this.gameObject);
    }
}
