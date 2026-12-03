using System.Collections.Generic;
using UnityEngine;

// 大型奶僵沿一行慢走，发现前方植物后蓄力下砸，受伤时闪光并在失去生命后倒地。
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(Animator))]
public sealed class NaijiangSigma : MonoBehaviour, IZombieDamageable
{
    private static readonly int SmashParameter = Animator.StringToHash("Smash"); // 两手下砸的触发参数。
    private static readonly int DeadParameter = Animator.StringToHash("Dead"); // 倒地状态参数。
    private static readonly int WalkRateParameter = Animator.StringToHash("WalkRate"); // 仅调节行走状态的播放倍率。
    private const float WalkReferenceSpeed = 0.22f; // 制作步态时的世界速度，单位为世界单位每秒。
    private const float DeathDuration = 4.22f; // 从倒地开始到实例回收的游戏秒数。
    private const float SmashReach = 1.50f; // 从格心高度的根节点向前检查的世界距离。

    [SerializeField, Tooltip("初始生命值")] private int maxHealth = 3000; // 本体承伤上限。
    [SerializeField, Tooltip("向左行走的速度范围，单位为世界单位每秒")]
    private Vector2 speedRange = new Vector2(0.186f, 0.259f); // 每次出场在范围内取一个固定速度。
    [SerializeField, Tooltip("两层受损时的精灵着色")]
    private Color lightDamageColor = new Color(0.94f, 0.82f, 0.73f); // 轻损阶段的底色。
    [SerializeField] private Color heavyDamageColor = new Color(0.83f, 0.66f, 0.56f); // 重损阶段的底色。
    [SerializeField, Tooltip("砸中植物时的短促音效")]
    private AudioClip smashSound; // 只在落拳并确实砸中植物时播放。

    private Rigidbody2D body; // 沿行移动的刚体。
    private BoxCollider2D bodyCollider; // 敌人层碰撞框，以行心为中心供索敌、投射物和房屋使用。
    private Animator animator; // 管理行走、下砸和倒地状态。
    private HitFlash hitFlash; // 与现有僵尸共用的闪光和淡出。
    private SpriteRenderer[] renderers; // 所有动画精灵层，包含默认隐藏的下砸帧。
    private ContactFilter2D plantFilter; // 从植物层查询已启用的触发体。
    private readonly List<Collider2D> plants = new List<Collider2D>(); // 复用的下砸范围查询结果。
    private float speed; // 本只僵尸向左移动的世界速度。
    private int health; // 当前生命值。
    int IZombieDamageable.RemainingHealth => health; // 催波使用的本体剩余生命。
    private int damageStage; // 0 为正常，1 为轻损，2 为重损。
    private bool smashing; // 从起手到收势期间保持原地。

    // 缓存预制体组件，恢复满血，并让步频与本次出场的速度对应。
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        hitFlash = new HitFlash(this, 250f / 255f);
        plantFilter.SetLayerMask(LayerMask.GetMask("Plant"));
        plantFilter.useTriggers = true;
        health = maxHealth;
        speed = Random.Range(speedRange.x, speedRange.y);
        animator.SetFloat(WalkRateParameter, speed / WalkReferenceSpeed);
    }

    // 每帧推进受击高亮的淡出，包括倒地期间。
    private void Update()
    {
        hitFlash.Update();
    }

    // 本物理步有同路植物时停止，开始下砸。其他情况沿草坪向左移动。
    private void FixedUpdate()
    {
        if (health <= 0 || smashing)
            return;

        if (FindPlantAhead() != null)
        {
            smashing = true;
            animator.SetTrigger(SmashParameter);
            return;
        }

        body.MovePosition(body.position + Vector2.left * (speed * Time.fixedDeltaTime));
    }

    // 查询格心高度附近的前方区域，返回最先挡路的已种植植物；前方没有植物时返回空。
    private Plant FindPlantAhead()
    {
        Vector2 origin = body.position; // 根节点的世界位置与本行格心同高。
        Vector2 center = origin + Vector2.left * (SmashReach * 0.5f); // 下砸查询框的世界中心。
        Physics2D.OverlapBox(center, new Vector2(SmashReach, 0.24f), 0f, plantFilter, plants);
        Plant nearest = null; // 当前找到的前方最近植物。
        float nearestX = float.NegativeInfinity; // 最近植物的世界 X，朝左移动时优先较大的 X。
        foreach (Collider2D candidate in plants) // candidate 是查询框内的一个植物碰撞体。
        {
            if (!candidate.CompareTag("Plant") || !candidate.TryGetComponent(out Plant plant) || plant.HP <= 0 ||
                !plant.CanBeBittenFrom(origin.x) || Mathf.Abs(plant.transform.position.y - origin.y) > 0.25f)
                continue;

            float x = candidate.bounds.max.x; // 候选植物碰撞框朝向 Sigma 的一侧，双格植物也按实际边缘比较。
            if (x > nearestX)
            {
                nearestX = x;
                nearest = plant;
            }
        }
        return nearest;
    }

    // 落拳帧触发，重新确认同路前方目标，然后一击移除整株并释放格子。
    public void SmashImpact()
    {
        if (health <= 0 || !smashing)
            return;

        Plant plant = FindPlantAhead(); // 可能是蓄力期间重新种下的植物。
        if (plant == null)
            return;

        plant.TakeDamage(plant.HP);
        if (AudioManager.Instance != null)
        {
            if (smashSound != null) AudioManager.Instance.PlaySFX(smashSound);
            else AudioManager.Instance.PlaySFX(Config.ZombieSmashSound);
        }
    }

    // 收势后由动画事件调用，恢复移动或发现下一株植物。
    public void FinishSmash()
    {
        smashing = false;
    }

    // damage 是本次有效伤害点数。低于三分之二与三分之一时切换受损表现，归零立即停止攻击和碰撞。
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || health <= 0)
            return;

        health = Mathf.Max(0, health - damage);
        int nextStage = health < maxHealth / 3 ? 2 : health < maxHealth * 2 / 3 ? 1 : 0; // 扣血后所在的受损阶段。
        if (nextStage != damageStage)
        {
            damageStage = nextStage;
            foreach (SpriteRenderer sprite in renderers) // sprite 是共享当前着色的一层身体或攻击精灵。
                sprite.color = damageStage == 1 ? lightDamageColor : heavyDamageColor;
        }

        hitFlash.Play();
        if (health > 0)
            return;

        smashing = false;
        animator.ResetTrigger(SmashParameter);
        animator.SetBool(DeadParameter, true);
        bodyCollider.enabled = false;
        body.linearVelocity = Vector2.zero;
        Destroy(gameObject, DeathDuration);
    }
}
