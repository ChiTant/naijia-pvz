using System.Collections.Generic;
using UnityEngine;

// 奶鸡破壳后沿原行向右走，停下啄击接触的僵尸，并可被僵尸攻击。
public sealed class Naiji : Plant
{
    private static readonly int AttackingParameter = Animator.StringToHash("Attacking"); // 奶鸡 Animator 的啄击开关。
    private static readonly int AttackRateParameter = Animator.StringToHash("AttackRate"); // 一秒长的啄击片段的播放倍率。
    [SerializeField, Tooltip("向右移动的世界单位／秒")]
    private float speed = 0.287f; // 与路障奶僵相同的移速。
    [SerializeField, Tooltip("每次啄击伤害")]
    private int attackDamage = 100; // 单次啄击接触时扣除的生命点数。
    [SerializeField, Tooltip("两次啄击之间的秒数")]
    private float attackInterval = 1f; // 啄击动画循环一轮所需的游戏秒数。

    private Rigidbody2D body; // 负责横移的二维刚体。
    private Collider2D bodyCollider; // 与僵尸接触以及接收啃食的身体碰撞框。
    private Animator animator; // 播放破壳、迈步和啄击的组件。
    private SpriteRenderer chicken; // 用来判定奶鸡是否已经完全出画的身体精灵。
    private Camera battleCamera; // 判定画面右沿的游戏相机。
    private ContactFilter2D enemyFilter; // 只查询 Enemy 层，包含僵尸触发框。
    private readonly List<Collider2D> contacts = new List<Collider2D>(); // 重用本次接触的候选僵尸框。

    // 缓存组件并开启破壳动画，奶鸡现身后才开启碰撞。
    protected override void Awake()
    {
        base.Awake();
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        chicken = transform.Find("Body").GetComponent<SpriteRenderer>();
        battleCamera = Camera.main;
        enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        enemyFilter.useTriggers = true;
        animator.enabled = true;
    }

    // 破壳动画事件。奶鸡落地时启用战斗行为，移动时没有种植格归属。
    public void FinishHatching()
    {
        TransitionToEnable(null);
        animator.SetFloat(AttackRateParameter, 1f / attackInterval);
    }

    // 完整离开游戏相机右边后关闭接触并回收奶鸡。
    protected override void EnableUpdate()
    {
        if (battleCamera == null || battleCamera.WorldToViewportPoint(chicken.bounds.min).x <= 1f)
            return;

        bodyCollider.enabled = false;
        RemoveFromLawn();
    }

    // 每个物理步先检查接敌，单独保留动画躯干的伸缩和位移。
    private void FixedUpdate()
    {
        if (!bodyCollider.enabled || HP <= 0) return;

        bool attacking = FindTarget() != null; // 与朝右的奶鸡接触、仍活着的目标存在时停步。
        animator.SetBool(AttackingParameter, attacking);
        if (!attacking)
            body.MovePosition(body.position + Vector2.right * (speed * Time.fixedDeltaTime));
    }

    // 啄击动画事件。在低头前冲的关键帧重新确认仍可触及的敌人。
    public void Peck()
    {
        if (HP > 0 && bodyCollider.enabled)
            FindTarget()?.TakeDamage(attackDamage);
    }

    // 返回接触且位于前方的最近活僵尸，没有可打目标时返回空。
    private IZombieDamageable FindTarget()
    {
        bodyCollider.Overlap(enemyFilter, contacts);
        IZombieDamageable nearest = null; // 当前找到的最近可攻击僵尸。
        float nearestX = float.PositiveInfinity; // 当前最近目标的世界 X 坐标。
        foreach (Collider2D contact in contacts) // 与奶鸡碰撞框相交的一个敌人碰撞体。
        {
            float x = contact.bounds.center.x; // 候选敌人身体中心的世界 X 坐标。
            if (x < body.position.x || x >= nearestX ||
                !contact.TryGetComponent(out IZombieDamageable enemy) || enemy.RemainingHealth <= 0) // enemy 是候选碰撞体上的伤害入口。
                continue;

            nearestX = x;
            nearest = enemy;
        }

        return nearest;
    }
}
