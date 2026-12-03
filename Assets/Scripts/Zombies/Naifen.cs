using DG.Tweening;
using UnityEngine;

// 控制 naifen 的疾走、捶击、受击高亮、断手和倒地。动画只移动身体和四肢，脸始终使用同一张图。
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(Animator))]
public sealed class Naifen : MonoBehaviour, IZombieDamageable
{
    private const string AttackingParameter = "Attacking"; // Animator 的出拳状态参数。
    private const string DeadParameter = "Dead"; // Animator 的倒地状态参数。

    [SerializeField, Tooltip("疾走速度，单位为世界单位每秒")]
    private float speed = 0.95f; // 沿草坪行向左的速度。
    [SerializeField, Tooltip("初始生命值")]
    private int maxHealth = 400; // 用于初始化当前生命和计算断手阈值。
    [SerializeField, Tooltip("每次捶击造成的伤害")]
    private int punchDamage = 30; // 仅在拳头到达打击姿势时扣除。
    [SerializeField, Tooltip("超过半数生命损失时掉落的拳头")]
    private SpriteRenderer looseFist; // 随手腕移动的后侧拳头，断手时隐藏。

    private Rigidbody2D body; // 沿当前草坪行移动的刚体。
    private BoxCollider2D bodyCollider; // 用于接触植物和接收发射物命中的触发框。
    private Animator animator; // 播放疾走、捶击和倒地的控制器。
    private HitFlash hitFlash; // 控制各层精灵受击后的淡出高亮。
    private Plant targetPlant; // 当前阻挡行走的植物，没有目标时为空。
    private Collider2D targetCollider; // 当前目标的触发体，用于确认分离或失效。
    private int health; // 当前剩余生命值，0 表示已经倒地。
    int IZombieDamageable.RemainingHealth => health; // 催波使用的本体剩余生命。

    // 初始化生命值、受击高亮并缓存预制体上的必要组件。
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        hitFlash = new HitFlash(this, 250f / 255f); // 与奶僵相同的受击峰值亮度比例。
        health = maxHealth;
        Debug.Assert(looseFist != null, "naifen 缺少可掉落的拳头。", this);
    }

    // 每帧按游戏时间更新受击高亮，倒地期间也继续淡出。
    private void Update()
    {
        hitFlash.Update();
    }

    // 每个物理步前检查植物是否仍可接触，没有目标时沿当前草坪行疾走。
    private void FixedUpdate()
    {
        if (health == 0)
            return;

        if (targetPlant != null && targetCollider != null && targetCollider.isActiveAndEnabled)
            return;

        StopPunching();
        body.MovePosition(body.position + Vector2.left * (speed * Time.fixedDeltaTime));
    }

    // collision 是当前重叠的碰撞体。每个物理步都能找到仍在身前的植物，包括前一目标消失后仍相交的植物。
    private void OnTriggerStay2D(Collider2D collision)
    {
        // plant 是候选目标，用格心位置排除已经走过的植物。
        if (health == 0 || targetPlant != null || !collision.CompareTag("Plant") ||
            !collision.TryGetComponent(out Plant plant) || !plant.CanBeBittenFrom(bodyCollider.bounds.center.x))
            return;

        targetPlant = plant;
        targetCollider = collision;
        animator.SetBool(AttackingParameter, true);
    }

    // collision 是刚分离的碰撞体。只有当前目标分离才结束捶击。
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == targetCollider)
            StopPunching();
    }

    // 捶击动画在拳头压到目标时调用一次，确认此时仍有有效目标才扣血。
    public void PunchImpact()
    {
        if (health > 0 && targetPlant != null && targetCollider != null && targetCollider.isActiveAndEnabled)
        {
            targetPlant.TakeDamage(punchDamage);
            AudioManager.Instance?.PlaySFX(Config.ZombieSmashSound, 0.7f);
        }
    }

    // 清理当前目标并复位出拳参数，以便恢复疾走或进入倒地。
    private void StopPunching()
    {
        if (targetCollider == null && !animator.GetBool(AttackingParameter))
            return;

        targetPlant = null;
        targetCollider = null;
        animator.SetBool(AttackingParameter, false);
    }

    // 有效命中时扣除 damage 点生命并触发高亮。低于半血掉手，血量归零时倒地并停止碰撞。
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || health == 0)
            return;

        health = Mathf.Max(0, health - damage);
        if (health < maxHealth * 0.5f && looseFist.enabled)
            DropFist();

        hitFlash.Play();

        if (health > 0)
            return;

        StopPunching();
        bodyCollider.enabled = false;
        body.linearVelocity = Vector2.zero;
        animator.SetBool(DeadParameter, true);
        Destroy(gameObject, 1.45f);
    }

    // 断手时从当前腕部位置抛出独立拳头，落到同一草坪行，停留两秒后移除。
    private void DropFist()
    {
        Transform wrist = looseFist.transform; // 当前姿势下的拳头精灵支点，位于手腕。
        SpriteRenderer fallen = Instantiate(looseFist, wrist.position, wrist.rotation); // 独立于角色的掉落精灵。
        fallen.name = "naifen_dropped_fist";
        fallen.transform.localScale = wrist.lossyScale;
        fallen.sortingOrder = 1;
        looseFist.enabled = false;

        Vector3 landing = transform.position + new Vector3(-0.55f, -0.53f, 0f); // 同行草坪上拳头落稳时的世界坐标。
        const float fallTime = 0.34f; // 从手腕到草坪的动画秒数。
        DOTween.Sequence().SetLink(fallen.gameObject)
            .Join(fallen.transform.DOJump(landing, 0.15f, 1, fallTime))
            .Join(fallen.transform.DORotate(new Vector3(0f, 0f, -135f), fallTime, RotateMode.FastBeyond360))
            .OnComplete(() => Destroy(fallen.gameObject, 2f));
    }
}
