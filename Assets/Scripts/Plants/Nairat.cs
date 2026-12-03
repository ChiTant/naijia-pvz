using System.Collections.Generic;
using UnityEngine;

// 奶鼠植物：待机、投掷、近身蹲下，遇到同路前方的 naifen 时转身逃跑。
public class Nairat : Plant
{
    // 根据同路敌人的距离选择动作。
    private enum PoseState
    {
        Idle,   // 前方没有目标，播放待机动作。
        Attack, // 前方有目标且距离足够远，可以投掷。
        Fear,  // 目标太近，蹲下并中断当前投掷动作。
        Escape // 发现同路前方的 naifen，转身向左逃跑直到离开画面。
    }

    // 开始蓄力到奶酪离手的秒数。
    private const float WindupTime = 0.42f;
    private const float MaxShotJitter = 0.14f; // 连续投掷间隔最多缩短的秒数。
    // 奶酪离手后继续播放出手姿势的秒数。
    private const float FollowTime = 0.28f;
    // 姿势完全交叉淡入淡出所需的秒数。
    private const float BlendTime = 0.12f;
    private const float EscapeAnticipation = 0.12f; // 发现威胁后缩身蓄势的秒数。
    private const float TurnFrameTime = 0.07f; // 转身中间姿势各自保留的秒数。
    private const float RunStart = EscapeAnticipation + 2f * TurnFrameTime; // 从蹬地帧开始向左移动的时刻。
    private const float LaunchFrameTime = 0.075f; // 蹬地起步姿势在奔跑循环前保留的秒数。
    private const float RunCycle = 0.32f; // 左右脚各迈一步所需的秒数。
    private const float RunAccelerationTime = 0.26f; // 起步到全速的秒数。
    private const float RunSpeed = 3.6f; // 全速逃跑时每秒向左移动的世界单位。
    private const float VacateDistance = 0.75f; // 离开原格中心到允许重种的世界距离。

    [SerializeField] private SpriteRenderer front;  // 前层渲染器，逐渐显示目标姿势。
    [SerializeField] private SpriteRenderer back;   // 后层渲染器，逐渐隐藏上一张保留的姿势。
    [SerializeField] private Sprite idlePose;       // 无目标时的待机图。
    [SerializeField] private Sprite windupPose;     // 投掷前的蓄力图。
    [SerializeField] private Sprite throwPose;      // 奶酪离手后的出手图。
    [SerializeField] private Sprite fearPose;       // 敌人近身时的蹲下图。
    [SerializeField] private Sprite[] escapePoses;  // 缩身、转身、蹬地四帧，以及按顺序循环的四帧跑步图。
    [SerializeField] private NairatCheese cheesePrefab; // 投掷时生成的奶酪预制体。
    // 奶酪离手点在植物根节点上的本地坐标。
    [SerializeField, Tooltip("奶酪离手点，相对格子中心")] private Vector2 releaseOffset = new Vector2(0.28f, 0.38f);
    // 前方射线允许命中的碰撞层。
    [SerializeField, Tooltip("同路敌人碰撞层")] private LayerMask enemyLayers;
    // 敌人进入这个距离时触发蹲下，单位为世界单位。
    [SerializeField, Tooltip("害怕距离")] private float fearDistance = 1.5f;
    // 奶酪离手后，开始下一次蓄力前的最长等待秒数。
    [SerializeField, Tooltip("投掷后的最长等待时间")] private float attackInterval = 2.58f;

    private PoseState state;        // 当前动作状态，也用于决定起身的距离阈值。
    private float time;             // 种下后累计的表现时间，供周期动作取样。
    private float cooldown;         // 距离允许开始下一次蓄力剩余的秒数。
    private float attackTime = -1f; // 本轮投掷已进行的秒数，-1 表示当前没有投掷动作。
    private float blend = 1f;       // 目标姿势的透明度权重，范围为 0 到 1。
    private Transform body;        // 以脚下为支点、同时驱动两层姿势的立绘父节点。
    private Vector3 basePosition;  // 角色立绘父节点在预制体中的初始局部位置。
    private Vector3 baseScale;     // 角色立绘父节点在预制体中的初始局部缩放。
    private readonly List<RaycastHit2D> laneHits = new List<RaycastHit2D>(); // 复用的同路命中列表，避免每帧创建数组。
    private float escapeTime;      // 从缩身开始累计的逃跑秒数。
    private Camera escapeCamera;   // 用来判断精灵是否已离开左侧画面的游戏相机。

    // 初始化手持预览，缓存立绘基准，并以待机姿势作为两层混合的起点。
    protected override void Awake()
    {
        base.Awake();
        body = front.transform.parent;
        basePosition = body.localPosition;
        baseScale = body.localScale;
        front.sprite = idlePose;
        back.sprite = idlePose;
        back.color = new Color(1, 1, 1, 0);
        Debug.Assert(idlePose && windupPose && throwPose && fearPose && cheesePrefab && enemyLayers.value != 0, this);
        Debug.Assert(escapePoses != null && escapePoses.Length == 8 &&
            System.Array.TrueForAll(escapePoses, pose => pose != null), "奶鼠缺少逃跑姿势图。", this); // pose 是逐一检查的姿势图。
    }

    // 种下后每帧检测目标，推进投掷时序并更新立绘的姿势和形变。
    protected override void EnableUpdate()
    {
        if (state == PoseState.Escape)
        {
            UpdateEscape();
            return;
        }

        // 投掷、蹲下和逃跑共用草坪内的前方命中，按距离排序。
        FindLawnLaneEnemies(enemyLayers, laneHits);
        RaycastHit2D hit = laneHits.Count > 0 ? laneHits[0] : default; // 本行前方最近的敌人及碰撞距离。
        if (HasNaifenAhead())
        {
            state = PoseState.Escape;
            attackTime = -1f;
            GetComponent<Collider2D>().enabled = false; // 缩身脱离战斗，重叠的僵尸会放弃攻击目标。
            UpdateEscape();
            return;
        }
        // 本帧切换恐惧的距离阈值。已蹲下时提高阈值，避免在边缘反复切换。
        float limit = fearDistance + (state == PoseState.Fear ? 0.25f : 0f);
        state = hit.collider == null ? PoseState.Idle :
            hit.distance <= limit ? PoseState.Fear : PoseState.Attack;
        time += Time.deltaTime;
        cooldown = Mathf.Max(0f, cooldown - Time.deltaTime);
        Sprite pose = idlePose;     // 本帧要显示的目标姿势。
        float bounce = Mathf.Max(0f, Mathf.Sin(time * 6f)); // 待机弹跳的归一化幅度。
        float stretch = 0.04f * Mathf.Sin(time * 6f);      // 纵向拉伸量，横向应用相反的量。
        float height = bounce * 0.055f;                     // 相对基准位置的局部抬升距离。
        float angle = 3f * Mathf.Sin(time * 3f);             // 绕局部 Z 轴旋转的角度，单位为度。

        if (state == PoseState.Fear)
        {
            attackTime = -1f;
            pose = fearPose;
            height = 0f;
            stretch = 0.025f * Mathf.Sin(time * 24f);
            angle = 1.6f * Mathf.Sin(time * 25f);
        }
        else if (state == PoseState.Attack)
        {
            if (attackTime < 0f && cooldown <= 0f)
                attackTime = 0f;
            if (attackTime >= 0f)
            {
                float previous = attackTime; // 更新前的动作时间，用于检测蓄力结束边界。
                attackTime += Time.deltaTime;
                // 只有跨过蓄力结束时刻的那一帧才投出奶酪。
                if (previous < WindupTime && attackTime >= WindupTime)
                {
                    // 从离手点生成的奶酪实例，发射时记录敌人当前的碰撞体中心。
                    var cheese = Instantiate(cheesePrefab, transform.TransformPoint(releaseOffset), Quaternion.identity);
                    cheese.Launch(hit.collider.bounds.center);
                    cooldown = attackInterval - Random.Range(0f, MaxShotJitter);
                }
                pose = attackTime < WindupTime ? windupPose : throwPose;
                float action = Mathf.Clamp01(attackTime / (WindupTime + FollowTime)); // 整轮投掷的归一化进度。
                stretch = -0.065f * Mathf.Sin(action * Mathf.PI * 2f);
                height = 0.045f * Mathf.Sin(action * Mathf.PI);
                angle = 6f * Mathf.Sin(action * Mathf.PI * 2f);
                if (attackTime >= WindupTime + FollowTime)
                    attackTime = -1f;
            }
        }
        else
        {
            attackTime = -1f;
        }

        ChangePose(pose);
        MoveBody(height, stretch, angle);
    }

    // 检查草坪内的全部命中，有仍启用且位于奶鼠右侧的 naifen 时返回 true。
    private bool HasNaifenAhead()
    {
        foreach (RaycastHit2D hit in laneHits) // hit 是当前检查的敌人碰撞体命中结果。
        {
            Naifen naifen = hit.collider.GetComponentInParent<Naifen>(); // 碰撞体所属的 naifen，普通敌人为 null。
            // 射线也会命中盖住起点的触发框，用角色根节点排除已经走到身后的 naifen。
            if (naifen != null && naifen.isActiveAndEnabled && naifen.transform.position.x > transform.position.x)
                return true;
        }

        return false;
    }

    // 依次播放缩身、转身、蹬地和循环跑步；角色完全越过游戏相机左边缘时销毁。
    private void UpdateEscape()
    {
        float previousTravel = EscapeTravel(escapeTime); // 更新前已向左移动的世界距离。
        escapeTime += Time.deltaTime;
        transform.position += Vector3.left * (EscapeTravel(escapeTime) - previousTravel);

        if (PlantedCell != null && PlantedCell.transform.position.x - transform.position.x >= VacateDistance)
            ReleaseCell();

        float runTime = escapeTime - RunStart - LaunchFrameTime; // 进入循环跑步后的秒数，起跑前为负值。
        float stride = Mathf.Repeat(Mathf.Max(0f, runTime) / RunCycle, 1f); // 一个完整步态周期内的归一化进度。
        int frame = runTime >= 0f ? 4 + (int)(stride * 4f) : // 循环使用后四帧。
            escapeTime < EscapeAnticipation ? 0 : // 缩身后依次转身和蹬地。
            Mathf.Min(3, 1 + (int)((escapeTime - EscapeAnticipation) / TurnFrameTime));
        float lift = 0.036f * Mathf.Pow(Mathf.Sin(stride * Mathf.PI * 2f), 2f); // 每步随离地而抬升的局部距离。
        float stretch = frame < 3 ? -0.05f : 0.02f * Mathf.Cos(stride * Mathf.PI * 4f); // 缩身或跑动时的纵向伸缩量。
        float lean = frame < 2 ? 0f : 4f + 2f * Mathf.Sin(stride * Mathf.PI * 4f); // 向左前倾的 Z 轴角度，单位为度。
        ChangePose(escapePoses[frame], frame == 0 ? EscapeAnticipation : 0.032f);
        MoveBody(lift, stretch, lean);

        if (escapeTime < RunStart)
            return;

        if (escapeCamera == null)
            escapeCamera = Camera.main;
        // 主相机正对草坪。用两层精灵最右端判定，避免尾巴仍可见时提前消失。
        Vector3 rightEdge = transform.position; // 待换算成游戏相机视口坐标的右缘位置。
        rightEdge.x = blend < 1f ? Mathf.Max(front.bounds.max.x, back.bounds.max.x) : front.bounds.max.x;
        if (escapeCamera != null && escapeCamera.WorldToViewportPoint(rightEdge).x < 0f)
            Destroy(gameObject);
    }

    // elapsed 是从缩身开始的秒数。返回向左的累计世界距离，起跑阶段平滑加速且与帧率无关。
    private static float EscapeTravel(float elapsed)
    {
        float movingTime = Mathf.Max(0f, elapsed - RunStart); // 完成转身后实际跑动的秒数。
        float ramp = Mathf.Clamp01(movingTime / RunAccelerationTime); // 加速阶段的归一化时间。
        float rampDistance = RunAccelerationTime * ramp * ramp * ramp * (1f - 0.5f * ramp); // 平滑速度曲线积分后的等效全速时长。
        return RunSpeed * (rampDistance + Mathf.Max(0f, movingTime - RunAccelerationTime));
    }

    // 以脚下为支点平滑更新立绘。height 是本地抬升距离，stretch 是纵向缩放增量，angle 是 Z 轴角度。
    private void MoveBody(float height, float stretch, float angle)
    {
        float smoothing = 1f - Mathf.Exp(-18f * Time.deltaTime); // 本帧向目标位置、缩放和角度插值的权重。
        body.localPosition = Vector3.Lerp(body.localPosition, basePosition + Vector3.up * height, smoothing);
        body.localScale = Vector3.Lerp(body.localScale, Vector3.Scale(baseScale, new Vector3(1f - stretch, 1f + stretch, 1f)), smoothing);
        body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.Euler(0, 0, angle), smoothing);
    }

    // 两张姿势图叠在一起，一张渐显、一张渐隐。中途切回原姿势时沿用当前透明度。
    // pose 是本帧希望显示的姿势图，duration 是每次混合所需的秒数。
    private void ChangePose(Sprite pose, float duration = BlendTime)
    {
        if (front.sprite != pose)
        {
            if (back.sprite == pose)
            {
                Sprite previous = front.sprite; // 互换两层前暂存原前层图。
                front.sprite = back.sprite;
                back.sprite = previous;
                blend = 1f - blend;
            }
            else
            {
                back.sprite = blend >= 0.5f ? front.sprite : back.sprite;
                front.sprite = pose;
                blend = 0f;
            }
        }
        blend = Mathf.MoveTowards(blend, 1f, Time.deltaTime / duration);
        front.color = new Color(1, 1, 1, blend);
        back.color = new Color(1, 1, 1, 1f - blend);
    }
}
