using UnityEngine;
using DG.Tweening;
using NUnit.Framework;

// 控制奶僵的行走、啃食、受伤和掉手，有头盔时先由护甲吸收伤害。
public sealed class Naijiang : MonoBehaviour, IZombieDamageable
{
    // 决定奶僵每帧执行的行为。
    private enum ZombieState
    {
        Move, // 沿当前草坪行向左移动。
        Eat,  // 停在植物前播放啃食动画。
        Die   // 停止移动并播放倒地动画。
    }

    private const string AttackParameter = "isAtakking"; // Animator 中控制啃食的布尔参数。
    private const float ArmDropThreshold = 2f / 3f; // 本体生命低于 180 点时掉手，与 Animator 阈值一致。
    private const float DeathThreshold = 0.00001f; // Animator 进入倒地的生命比例上限，不含该值。

    public float speed = 0.218f; // 按原版步态的典型位移折算，约 6.2 秒走一格，单位为世界单位／秒。
    private ZombieState zombieState = ZombieState.Move; // 当前行为，生成时开始行走。
    private Rigidbody2D body; // 驱动二维移动的刚体。
    private Collider2D bodyCollider; // 用于触发接触和读取奶僵身体中心的碰撞框。
    private Animator animator; // 根据啃食和生命比例参数播放动画的组件。
    public int atkValue = 100; // 每次啃食结算的伤害，按原版每秒伤害折算。
    public float atkDuration = 1.0f; // 啃食植物时每次造成伤害的间隔时间，单位秒。
    private float atkTimer = 0.0f; // 计时器，记录上次造成伤害的时间。

    private Plant targetPlant; // 当前啃食的植物对象，离开时置空。
    private Collider2D biteTarget; // 当前啃食的植物碰撞体，用来识别分离事件。
    private AudioSource chewingVoice; // 首次啃食时创建，由这只奶僵独立控制的循环语音音源。

    public int HP = 270; // 奶僵的本体生命，受攻击时减少，减到 0 时死亡。
    private int currentHP; // 当前生命值，受攻击时减少，减到 0 时死亡。
    private HitFlash hitFlash; // 控制奶僵精灵中弹时的淡出高亮。
    private NaijiangHeadwear headwear; // 变体的头盔组件，普通奶僵没有此组件。
    [SerializeField, Tooltip("断手后掉到草坪上的手部精灵")]
    private Sprite droppedHandSprite; // 掉落物用的独立手部精灵。
    private bool handDropped; // 当前奶僵是否已经触发过掉手。
    int IZombieDamageable.RemainingHealth => zombieState == ZombieState.Die ? 0 : currentHP + (headwear != null ? headwear.Armor : 0); // 本体与头盔的剩余总生命。

    // 缓存移动、接触判定和切换动画所需的组件。
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        currentHP = HP;
        headwear = GetComponentInChildren<NaijiangHeadwear>();
        hitFlash = new HitFlash(this, 250f / 255f); // 原版僵尸中弹时的峰值亮度比例。
    }

    // 重新启用时，仍在啃食有效目标才重新播放语音。
    private void OnEnable()
    {
        if (zombieState == ZombieState.Eat && targetPlant != null && chewingVoice != null)
            chewingVoice.Play();
    }

    // 停用或回收奶僵时关闭语音，包括只停用本组件的情况。
    private void OnDisable()
    {
        if (chewingVoice != null)
            chewingVoice.Stop();
    }

    // 每个渲染帧更新受击高亮，并在啃食状态累计攻击计时。
    private void Update()
    {
        hitFlash.Update();
        if (zombieState == ZombieState.Eat)
            EatUpdate();
    }

    // 每个固定物理步沿当前行向左移动，啃食和倒地时停步。
    private void FixedUpdate()
    {
        if (zombieState == ZombieState.Move)
            body.MovePosition(body.position + Vector2.left * (speed * Time.fixedDeltaTime));
    }

    // 啃食期间按间隔扣除植物生命值，目标销毁后恢复行走。
    private void EatUpdate()
    {
        if (targetPlant == null)
        {
            StopBiting();
            return;
        }

        UpdateChewingVoice();
        atkTimer += Time.deltaTime;
        if (atkTimer >= atkDuration)
        {
            atkTimer = 0.0f;
            targetPlant.TakeDamage(atkValue);
            AudioManager.Instance?.PlaySFX(Config.ZombieBiteSound, 0.45f);
        }
    }
    

    // collision 是刚重叠的碰撞体。走过种植格中心后，忽略身后新种下的植物。
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // plant 是候选的啃食目标，负责按种植位置判断能否开始啃食。
        if (isActiveAndEnabled && zombieState == ZombieState.Move && collision.CompareTag("Plant") &&
            collision.TryGetComponent(out Plant plant) && plant.CanBeBittenFrom(bodyCollider.bounds.center.x))
        {
            zombieState = ZombieState.Eat;
            atkTimer = 0.0f;
            animator.SetBool(AttackParameter, true);
            targetPlant = plant;
            biteTarget = collision;
            PlayChewingVoice();
        }
    }

    // 开始啃食时播放循环语音，换目标时复用这只奶僵的音源并从头播放。
    private void PlayChewingVoice()
    {
        if (chewingVoice == null && AudioManager.Instance != null)
            chewingVoice = AudioManager.Instance.CreateSfxLoop(gameObject, Config.ChewingVoiceSound);

        if (chewingVoice != null)
            chewingVoice.Play();
    }

    // 啃食期间同步音效音量；游戏暂停或结算冻结时暂停语音，解冻后接着播放。
    private void UpdateChewingVoice()
    {
        if (chewingVoice == null)
            return;

        if (AudioManager.Instance != null)
            chewingVoice.volume = AudioManager.Instance.SfxVolume;

        if (Time.timeScale == 0f)
        {
            if (chewingVoice.isPlaying)
                chewingVoice.Pause();
        }
        else if (!chewingVoice.isPlaying)
        {
            chewingVoice.UnPause();
        }
    }

    // collision 是刚分离的碰撞体，离开当前啃食的植物时恢复行走。
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (zombieState == ZombieState.Eat && collision == biteTarget)
            StopBiting();
    }

    // 清除啃食目标并停止语音，恢复向左行走。
    private void StopBiting()
    {
        zombieState = ZombieState.Move;
        animator.SetBool(AttackParameter, false);
        targetPlant = null;
        biteTarget = null;
        if (chewingVoice != null)
            chewingVoice.Stop();
    }

    // 将 healthPercent 限制到 0 到 1 并同步给 Animator，同时处理掉手与倒地。
    public void SetHealthPercent(float healthPercent)
    {
        if (zombieState == ZombieState.Die)
            return;

        healthPercent = Mathf.Clamp01(healthPercent);
        animator.SetFloat("HPPercent", healthPercent);
        if (!handDropped && healthPercent < ArmDropThreshold)
        {
            handDropped = true;
            DropHand();
        }

        if (healthPercent < DeathThreshold)
        {
            StopBiting();
            zombieState = ZombieState.Die;
            bodyCollider.enabled = false; // 倒地后不再触发碰撞。
            Destroy(gameObject, 2f); // 倒地后保留 2 秒游戏时间，再移除整个奶僵。
        }
    }

    // 让手独立于奶僵掉到当前草坪行，落稳后保留两秒游戏时间再销毁。
    private void DropHand()
    {
        if (droppedHandSprite == null)
            return;

        Vector3 sleevePosition = zombieState == ZombieState.Eat
            ? new Vector3(-0.14f, -0.08f, 0f)
            : new Vector3(-0.17f, -0.16f, 0f); // 手在啃食或行走姿势下的大致本地坐标。
        Vector3 groundPosition = transform.TransformPoint(new Vector3(-0.51f, -1.06f, 0f)); // 此行草坪上手的中心世界坐标。
        Quaternion groundRotation = transform.rotation * Quaternion.Euler(0f, 0f, -20f); // 手落稳时的世界朝向。
        GameObject droppedHand = new GameObject("naijiang_dropped_hand"); // 脱离奶僵，避免跟随走动或倒地销毁。
        droppedHand.transform.SetPositionAndRotation(transform.TransformPoint(sleevePosition), transform.rotation);
        droppedHand.transform.localScale = transform.lossyScale;

        SpriteRenderer zombieRenderer = GetComponent<SpriteRenderer>(); // 提供奶僵当前的渲染层和顺序。
        SpriteRenderer handRenderer = droppedHand.AddComponent<SpriteRenderer>(); // 绘制独立的掉落精灵。
        handRenderer.sprite = droppedHandSprite;
        handRenderer.sortingLayerID = zombieRenderer.sortingLayerID;
        handRenderer.sortingOrder = zombieRenderer.sortingOrder + 1;

        const float fallDuration = 0.32f; // 手从袖口到草坪的时长，单位秒。
        DOTween.Sequence().SetLink(droppedHand)
            .Join(droppedHand.transform.DOMove(groundPosition, fallDuration).SetEase(Ease.InQuad))
            .Join(droppedHand.transform.DORotateQuaternion(groundRotation, fallDuration))
            // 只有下落结束后才开始两秒销毁计时。
            .OnComplete(() => Destroy(droppedHand, 2f));
    }

    // 先用护甲吸收 damage 点伤害，剩余伤害扣本体并更新受损动画。
    public void TakeDamage(int damage)
    {
        if (damage > 0 && zombieState != ZombieState.Die)
        {
            hitFlash.Play();
            if (headwear != null)
            {
                damage = headwear.AbsorbDamage(damage);
                if (damage == 0)
                    return;
            }
        }

        currentHP -= damage;
        if (currentHP <= 0)
        {
            currentHP = 0;
            SetHealthPercent(0.0f);
        }
        else
        {
            SetHealthPercent((float)currentHP / HP);
        }
    }
}
