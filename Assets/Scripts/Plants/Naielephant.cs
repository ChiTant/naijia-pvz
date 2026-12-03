using UnityEngine;

// 双格汉堡象以独立帧驱动尾巴、踩踏和甩鼻，装好一枚后等候玩家指定落点。
public sealed class Naielephant : Plant
{
    private const float FirstLoad = 6.25f; // 从成功种下到首枚汉堡就绪的游戏秒数。
    private const float Reload = 34.75f; // 从汉堡离手到下一枚就绪的游戏秒数。
    private const float Stomp = 1.1f; // 装填末尾踩踏和卷起汉堡的秒数。
    private const float ThrowFps = 18f; // 甩鼻每秒播放的帧数。
    private const int ReleaseFrame = 8; // 鼻尖扬起并放开发射物的帧号，从零计。
    public SpriteRenderer body; // 按动作逐帧更换的象身。
    public SpriteRenderer burger; // 脚边及鼻尖上的一枚汉堡。
    public Sprite[] idleFrames, stompFrames, throwFrames; // 分别是轻摇尾巴、抬脚踩下和甩鼻回收的有序帧。
    public Sprite[] ingredients; // 爆开时散出的面包、生菜、肉饼、番茄。
    public Sprite crumbBurst; // 在落点扩展到九格的面包屑冲击圈。
    public Sprite sightSprite, sightShadow; // 鼠标准星的主图和阴影。
    private SpriteRenderer sight; // 瞄准期间跟随鼠标的独立渲染层。
    private float readyAt; // 本轮装填结束的游戏时间。
    private bool reloadSoundPlayed; // 本轮装填完成的叫声是否已经触发。
    private float throwTime; // 甩鼻已经播放的秒数。
    private Cell target; // 此次发射锁定的中心格，甩鼻结束后清空。
    private Vector2 landing; // 第二次左击锁定的精确世界落点。
    private bool released; // 甩鼻动作是否已生成独立飞行物。
    private static readonly Vector3 Foot = new Vector3(0.09f, -0.63f); // 前脚踩踏点，相对双格中心。
    private static readonly Vector3 Hook = new Vector3(0.72f, -0.32f); // 平举汉堡时鼻钩内侧的局部坐标。
    // 从每张甩鼻帧的鼻钩内侧取样，按局部世界单位记录汉堡中心。
    private static readonly Vector2[] ThrowGrip = {
        new Vector2(.72f,-.32f), new Vector2(.70f,-.308f), new Vector2(.681f,-.294f),
        new Vector2(.663f,-.279f), new Vector2(.676f,-.29f), new Vector2(.741f,-.331f),
        new Vector2(.854f,-.368f), new Vector2(1.03f,-.356f), new Vector2(1.189f,-.265f)
    };
    private static readonly float[] NoseAngles = { 0, -4, -8, -12, -9, 4, 24, 53, 83 }; // 出手前各帧鼻尖向上旋转的角度。
    private static readonly Vector3 Flat = new Vector3(0.30f, 0.125f, 1f); // 压扁的汉堡相对精灵原尺寸的缩放。
    private bool Ready => PlantedCell != null && readyAt > 0f && Time.time >= readyAt && target == null; // 当前是否有一枚可发射的汉堡。

    // cell、right 是本次占据的左、右两格。首枚汉堡从成功落地这一刻开始计时。
    public override void TransitionToEnable(Cell cell, Cell right = null)
    {
        base.TransitionToEnable(cell, right);
        readyAt = Time.time + FirstLoad;
        reloadSoundPlayed = false;
        PlayElephantVoice();
    }

    // 只在种下后计时；待机摇尾，装填末段先踩扁汉堡，再送至卷鼻内侧。
    protected override void EnableUpdate()
    {
        if (target != null)
        {
            AnimateThrow();
            return;
        }

        float remaining = readyAt - Time.time; // 距离这一枚装好还有多少秒。
        if (remaining <= 0f && !reloadSoundPlayed)
        {
            reloadSoundPlayed = true;
            PlayElephantVoice();
        }

        if (remaining > Stomp || remaining <= 0f)
        {
            body.sprite = idleFrames[(int)(Time.time * 5f) % idleFrames.Length];
            burger.enabled = remaining <= 0f;
            if (burger.enabled) PoseBurger(Hook, Flat, 0f);
            return;
        }

        float t = 1f - remaining / Stomp; // 本次踩踏的归一化进度。
        int frame = Mathf.Min((int)(t * stompFrames.Length), stompFrames.Length - 1); // 踩踏或收鼻的帧号。
        body.sprite = stompFrames[frame];
        burger.enabled = true;
        float squash = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.54f, 0.68f, t)); // 脚落下时压薄。
        Vector3 size = Vector3.Lerp(new Vector3(0.24f, 0.24f, 1), Flat, squash); // 当前汉堡宽高。
        Vector3 footCenter = Foot + Vector3.up * (0.19f - 0.13f * squash); // 保持脚边汉堡底部落在地面。
        Vector3 grip = frame == 7 ? Hook : new Vector3(.366f, -.491f); // 卷鼻收回的两帧各自的汉堡中心。
        PoseBurger(frame >= 6 ? grip : footCenter, size, 0f);
    }

    // 通过全局音效播放器播一次奶象叫声，使用音效音量设置。
    private static void PlayElephantVoice()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(Config.NaielephantVoiceSound);
    }

    // 设置手持弹的局部位置 point、缩放 size 和平面旋转角 angle。
    private void PoseBurger(Vector3 point, Vector3 size, float angle)
    {
        burger.transform.localPosition = point;
        burger.transform.localScale = size;
        burger.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    // position 为鼠标世界坐标。只允许已装填的植物显示准星。
    internal bool BeginAim(Vector2 position)
    {
        if (!Ready) return false;
        if (sight == null)
        {
            sight = new GameObject("BurgerSight").AddComponent<SpriteRenderer>();
            sight.sprite = sightSprite;
            sight.sortingLayerName = "Foreground";
            sight.sortingOrder = 100;
            SpriteRenderer shadow = new GameObject("Shadow").AddComponent<SpriteRenderer>(); // 准星下方的投影。
            shadow.transform.SetParent(sight.transform, false);
            shadow.transform.localPosition = new Vector3(0.04f, -0.07f, 0f);
            shadow.sprite = sightShadow;
            shadow.sortingLayerID = sight.sortingLayerID;
            shadow.sortingOrder = 99;
        }
        sight.gameObject.SetActive(true);
        MoveSight(position);
        return true;
    }

    // 准星在草坪平面跟随鼠标世界位置 position。
    internal void MoveSight(Vector2 position) => sight.transform.position = position;

    // 右键、切卡或确认目标时隐藏准星。
    internal void HideSight()
    {
        if (sight != null) sight.gameObject.SetActive(false);
    }

    // 格子触发框间存在小缝隙，按相邻格心中线补足；position 是鼠标的世界落点。
    internal Cell FindTargetCell(Vector2 position) => BurgerShot.CellAt(PlantedCell, position);

    // 锁定 cell 及精确的落点 position。发射动画完成前不会再次响应选中。
    internal void ThrowAt(Cell cell, Vector2 position)
    {
        if (!Ready) return;
        target = cell;
        landing = position;
        throwTime = 0f;
        released = false;
    }

    // 按甩鼻帧定位汉堡，越过出手帧后只生成一次，随后收鼻并继续装填。
    private void AnimateThrow()
    {
        throwTime += Time.deltaTime;
        int frame = Mathf.Min((int)(throwTime * ThrowFps), throwFrames.Length - 1); // 当前动作帧。
        body.sprite = throwFrames[frame];
        if (!released)
        {
            float angle = NoseAngles[Mathf.Min(frame, ReleaseFrame)]; // 与象鼻图集同步的角度。
            PoseBurger(ThrowGrip[Mathf.Min(frame, ReleaseFrame)], Flat, angle);
            if (frame >= ReleaseFrame)
            {
                BurgerShot.Launch(burger, ingredients, crumbBurst, target, landing);
                burger.enabled = false;
                released = true;
                readyAt = Time.time + Reload;
                reloadSoundPlayed = false;
            }
        }
        if (throwTime >= throwFrames.Length / ThrowFps) target = null;
    }

    // 被啃死或场景退出时回收独立准星。
    private void OnDestroy()
    {
        if (sight != null) Destroy(sight.gameObject);
    }
}
