using System.Collections.Generic;
using UnityEngine;

// 奶康按草坪行列索敌、换武器，并在各动作的出手帧结算或发射。
[RequireComponent(typeof(Animator))]
public class Naikang : Plant
{
    // 攻击数值在此修改。伤害单位为点，攻击间隔和寿命单位为秒，速度单位为世界单位/秒。
    internal const int RifleDamage = 50; // 步枪弹单发命中伤害。
    private const float RifleInterval = 2f; // 步枪两次出手的最短间隔。
    internal const float RifleSpeed = 15f; // 步枪弹飞行速度。
    internal const float RifleLifetime = 2.5f; // 步枪弹未命中时的存活时长。

    internal const int ScatterDamage = 270; // 霰弹每轮对同一目标结算一次的伤害。
    private const float ScatterInterval = 2f; // 短管枪两轮齐射的最短间隔。
    internal const float ScatterSpeed = 13f; // 霰弹横向基准速度，各弹丸按扇形略有快慢。

    internal const int DartDamage = 10; // 飞镖命中锁定目标的伤害。
    private const float DartInterval = 0.5f; // 两次甩镖的最短间隔。
    internal const float DartSpeed = 13f; // 飞镖的巡航速度。
    internal const float DartLifetime = 3f; // 飞镖持续追踪的最长时间。

    private const int LaserDamage = 135; // 激光在出手帧对每个穿透目标结算的伤害。
    private const float LaserInterval = 3f; // 两次激光出手的最短间隔。

    private const int StaffDamage = 90; // 长棍在击打帧对最近目标结算的伤害。
    private const float StaffInterval = 0.5f; // 两次挥棍出手的最短间隔。

    // 动作编号也是独立冷却与动画表的下标。
    private enum Weapon
    {
        Idle,    // 无可攻击目标，做原来的待机手势。
        Rifle,   // 同路第 4–6 格，使用原来的步枪。
        Laser,   // 同路第 7–8 格，使用金白长枪。
        Scatter, // 同路第 2–3 格，使用深灰短管枪。
        Staff,   // 同路前方第 0–1 格，挥动红金长棍。
        Dart     // 草坪内没有同路前方敌人，向最近的敌人甩追踪飞镖。
    }

    private const float BreathPeriod = 2f; // 原待机呼吸的周期，单位秒。
    private const float RifleLowerTime = 0.34f; // 原步枪收枪的完整时长，单位秒。
    private const float OtherLowerTime = 0.16f; // 新武器回到待机姿势的完整时长，单位秒。
    private static readonly int IdleState = Animator.StringToHash("Base Layer.Idle"); // 原来的呼吸待机状态。
    private static readonly int Breath = Animator.StringToHash("Breath"); // 原步枪动画的呼吸混合参数。

    // Equip 和 Attack 为 Animator 状态哈希。Raise 是举起所需秒数，Release 是出手时刻，
    // Duration 是攻击动画总秒数，Interval 是同一武器两次出手的最短间隔。
    private static readonly (int Equip, int Attack, float Raise, float Release, float Duration, float Interval)[] Moves =
    {
        default,
        (Animator.StringToHash("Base Layer.Aim"), 0, 0.30f, 0f, 0f, RifleInterval),
        (Animator.StringToHash("Base Layer.LaserEquip"), Animator.StringToHash("Base Layer.LaserAttack"), 0.33f, 0.16f, 0.48f, LaserInterval),
        (Animator.StringToHash("Base Layer.ScatterEquip"), Animator.StringToHash("Base Layer.ScatterAttack"), 0.25f, 0.10f, 0.37f, ScatterInterval),
        (Animator.StringToHash("Base Layer.StaffEquip"), Animator.StringToHash("Base Layer.StaffAttack"), 0.17f, 0.14f, 0.42f, StaffInterval),
        (Animator.StringToHash("Base Layer.DartEquip"), Animator.StringToHash("Base Layer.DartAttack"), 0.17f, 0.12f, 0.34f, DartInterval)
    };

    [SerializeField, Tooltip("脚底为支点的角色立绘")] private SpriteRenderer spriteRenderer; // 各武器共用的身体精灵。
    [SerializeField] private GameObject bulletPrefab; // 原有步枪弹预制体。
    [SerializeField, Tooltip("步枪枪口的立绘本地坐标")] private Vector2 muzzleOffset; // 原有步枪在 Body 内的枪口位置。
    [SerializeField, Tooltip("索敌和弹丸命中使用的层")] private LayerMask enemyLayers; // 可被查询的敌人碰撞层。
    [SerializeField, Tooltip("金白长枪枪口的立绘本地坐标")] private Vector2 laserMuzzle; // 长枪发射帧在 Body 内的枪口位置。
    [SerializeField, Tooltip("短管枪枪口的立绘本地坐标")] private Vector2 scatterMuzzle; // 短管枪发射帧在 Body 内的枪口位置。
    [SerializeField, Tooltip("蓄力飞镖的立绘本地坐标")] private Vector2 dartHoverOffset; // 待发飞镖在抬起的手背上方。
    [SerializeField, Tooltip("甩出飞镖的立绘本地坐标")] private Vector2 dartReleaseOffset; // 甩镖帧手指前的位置。
    [SerializeField, Tooltip("长棍击打帧的棍尖本地坐标")] private Vector2 staffTip; // 从挥棍伸展姿势测得的棍尖位置。
    [SerializeField] private Sprite laserSprite; // 金白激光条的透明贴图。
    [SerializeField] private Sprite pelletSprite; // 一颗可独立飞行的灰色霰弹弹丸。
    [SerializeField] private Sprite dartSprite; // 悬浮和飞行时共用的水平银灰飞镖。
    [SerializeField] private Sprite goldFlash; // 长枪蓄力、开火及穿透命中的金白星芒。
    [SerializeField] private Sprite scatterFlash; // 短管枪枪口及弹丸碰撞的暖铜火花。
    [SerializeField] private Sprite staffArc; // 红金长棍划过的金色弧线。
    [SerializeField] private Sprite dartFlash; // 飞镖出手及命中的银紫小闪光。

    private readonly List<float> rowCenters = new List<float>(); // 底至顶排列的草坪行中心世界 Y。
    private readonly List<float> columns = new List<float>(); // 本行从左至右的实际格心世界 X。
    private readonly List<Collider2D> enemies = new List<Collider2D>(); // 本帧在草坪行范围内的敌人触发框。
    private readonly float[] nextAttackTime = new float[Moves.Length]; // 各武器下次可出手的游戏时间。
    private Animator animator; // 暂停自动播放后由脚本按动作进度取帧。
    private Transform art; // 动画绑定的 Body 节点，也用于转换武器锚点。
    private SpriteRenderer heldDart; // 腕上单独摆动、出手时隐藏的飞镖。
    private SpriteRenderer chargingFlash; // 金白长枪开火前贴在枪口的短暂蓄光。
    private Vector3 artRestPosition; // 无位移动画时 Body 的原始本地坐标。
    private ContactFilter2D enemyFilter; // 复用的层与触发器筛选器。
    private Rect lawnBounds; // 草坪格外缘组成的索敌范围，使用世界坐标。
    private int plantedColumn = -1; // 奶康所在列的下标，尚未读取时为 -1。
    private float laneBottom; // 本行下边界的世界 Y。
    private float laneTop; // 本行上边界的世界 Y。
    private float laneLeft; // 本行首格左边界的世界 X。
    private float laneRight; // 本行末格右边界的世界 X。
    private float idleTime; // 原呼吸循环内累计的秒数。
    private Weapon drawnWeapon; // 此刻实际显示并可操作的武器。
    private float drawProgress; // 武器就绪进度，0 为原待机姿势，1 为举稳。
    private float attackTime = -1f; // 当前攻击动画已过秒数，-1 表示还没开始。

    // 创建手持预览，缓存动画、触发器过滤器和挂在 Body 下的蓄力精灵。
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        animator.speed = 0f;
        art = spriteRenderer.transform;
        artRestPosition = art.localPosition;
        enemyFilter = new ContactFilter2D { useTriggers = true };
        enemyFilter.SetLayerMask(enemyLayers);
        heldDart = CreateHeldSprite("Hovering Dart", dartSprite, 0.26f);
        chargingFlash = CreateHeldSprite("Laser Charge", goldFlash, 0.20f);
        Debug.Assert(animator.runtimeAnimatorController != null && bulletPrefab != null && enemyLayers.value != 0 &&
                     laserSprite != null && pelletSprite != null && dartSprite != null && goldFlash != null &&
                     scatterFlash != null && staffArc != null && dartFlash != null, this);
    }

    // sprite 是装在 Body 下的临时精灵，name 用于层级识别，width 是本地宽度。返回隐藏的渲染器。
    private SpriteRenderer CreateHeldSprite(string name, Sprite sprite, float width)
    {
        SpriteRenderer renderer = NaikangShot.AddSprite(name, sprite, spriteRenderer.sortingLayerID, 11);
        renderer.transform.SetParent(art, false);
        if (sprite != null) renderer.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
        renderer.enabled = false;
        return renderer;
    }

    // 停用时复位出手、冷却和姿势，重新启用后可从待机继续。
    private void OnDisable()
    {
        drawnWeapon = Weapon.Idle;
        drawProgress = 0f;
        attackTime = -1f;
        idleTime = 0f;
        System.Array.Clear(nextAttackTime, 0, nextAttackTime.Length);
        if (heldDart != null) heldDart.enabled = false;
        if (chargingFlash != null) chargingFlash.enabled = false;
    }

    // 根据实际种植格读取行与列。相邻格心的中点是距离切换的边界。
    private void ReadLawn()
    {
        Vector3 center = PlantedCell.transform.position; // 奶康所在格的世界坐标。
        float minX = center.x; // 所有种植格最靠左的中心坐标。
        float maxX = center.x; // 所有种植格最靠右的中心坐标。
        foreach (Cell cell in PlantedCell.transform.parent.GetComponentsInChildren<Cell>()) // 扫描场景 CellList 下的格子。
        {
            Vector3 position = cell.transform.position; // 当前格的世界坐标。
            if (!rowCenters.Contains(position.y)) rowCenters.Add(position.y);
            if (position.y == center.y) columns.Add(position.x);
            minX = Mathf.Min(minX, position.x);
            maxX = Mathf.Max(maxX, position.x);
        }

        rowCenters.Sort();
        columns.Sort();
        plantedColumn = columns.IndexOf(center.x);
        int row = rowCenters.IndexOf(center.y); // 从最下面数起的奶康行号。
        laneBottom = RowBoundary(row - 1);
        laneTop = RowBoundary(row);
        float bottom = RowBoundary(-1); // 所有种植行的有效下边界。
        float top = RowBoundary(rowCenters.Count - 1); // 所有种植行的有效上边界。
        laneLeft = ColumnBoundary(-1);
        laneRight = ColumnBoundary(columns.Count - 1);
        // 各行格心略有横向错位，按最外格心加半格覆盖整块草坪。
        float left = minX - (columns[0] - laneLeft); // 草坪查询的最左世界 X。
        float right = maxX + (laneRight - columns[columns.Count - 1]); // 草坪查询的最右世界 X。
        lawnBounds = Rect.MinMaxRect(left, bottom, right, top);
    }

    // 返回 row 行上方的世界 Y。首尾用最近两行的半间距外推。
    private float RowBoundary(int row)
    {
        int first = Mathf.Clamp(row, 0, rowCenters.Count - 2); // 参与插值的较低行。
        float bottom = rowCenters[first]; // 较低行的格心 Y。
        float spacing = rowCenters[first + 1] - bottom; // 两行之间的世界距离。
        return bottom + (row - first + 0.5f) * spacing;
    }

    // 返回 column 列右侧的世界 X。首尾沿最近两列的间距外推。
    private float ColumnBoundary(int column)
    {
        int first = Mathf.Clamp(column, 0, columns.Count - 2); // 参与插值的较左列。
        float left = columns[first]; // 较左列的格心 X。
        float spacing = columns[first + 1] - left; // 两列之间的世界距离。
        return left + (column - first + 0.5f) * spacing;
    }

    // y 为碰撞框中心的世界坐标，返回是否属于奶康自己的草坪行。
    private bool InLane(float y) => y >= laneBottom && y < laneTop;

    // 先找草坪内同路前方最近的目标，否则选择最近的同路身后或异路目标。
    // target 是选中的碰撞框；返回值是该目标所在距离对应的武器。
    private Weapon ChooseWeapon(out Collider2D target)
    {
        Physics2D.OverlapBox(lawnBounds.center, lawnBounds.size, 0f, enemyFilter, enemies);
        Collider2D inFront = null; // 同路前方最近的目标。
        Collider2D fallback = null; // 同路身后或异路最近的飞镖目标。
        Vector2 origin = transform.position; // 奶康格心的世界坐标。
        float bestX = float.PositiveInfinity; // 同路前方最近目标的中心 X，用来换算格距。
        float frontDistance = float.PositiveInfinity; // 同路前方最佳目标的水平距离。
        float fallbackDistance = float.PositiveInfinity; // 飞镖最佳目标到奶康格心的平方距离。
        foreach (Collider2D enemy in enemies) // 此次物理查询返回的敌人碰撞框。
        {
            if (!NaikangShot.IsTarget(enemy)) continue;
            Vector2 center = enemy.bounds.center; // 主碰撞框中心，比根节点更贴近角色实际草坪行。
            if (!lawnBounds.Contains(center)) continue;
            bool sameLane = InLane(center.y); // 是否是奶康所在草坪行。
            if (sameLane && (center.x < laneLeft || center.x >= laneRight)) continue;
            if (sameLane && CanBeBittenFrom(center.x))
            {
                float distance = Mathf.Abs(center.x - origin.x); // 允许格心附近贴脸时比较实际横向间隔。
                if (distance >= frontDistance) continue;
                inFront = enemy;
                bestX = center.x;
                frontDistance = distance;
            }
            else
            {
                float distance = (center - origin).sqrMagnitude; // 飞镖候选到奶康的平方距离。
                if (distance >= fallbackDistance) continue;
                fallback = enemy;
                fallbackDistance = distance;
            }
        }

        target = inFront != null ? inFront : fallback;
        if (inFront == null) return fallback != null ? Weapon.Dart : Weapon.Idle;
        for (int distance = 0; distance <= 8 && plantedColumn + distance < columns.Count; distance++) // 数到实际存在的第八格。
        {
            if (bestX >= ColumnBoundary(plantedColumn + distance)) continue;
            if (distance <= 1) return Weapon.Staff;
            if (distance <= 3) return Weapon.Scatter;
            if (distance <= 6) return Weapon.Rifle;
            return Weapon.Laser;
        }
        return Weapon.Idle;
    }

    // 种下后驱动动作、切换武器，并在判定仍有效的出手帧执行攻击。
    protected override void EnableUpdate()
    {
        if (plantedColumn < 0) ReadLawn();
        float delta = Time.deltaTime; // 本帧经过的游戏秒数。
        idleTime = (idleTime + delta) % BreathPeriod;
        Weapon desired = ChooseWeapon(out Collider2D target); // 此帧需要的攻击方式及其最近有效目标。
        var move = Moves[(int)drawnWeapon]; // 当前武器的状态哈希、准备时间与发射间隔。

        if (attackTime >= 0f)
        {
            float before = attackTime; // 上次取样后的动作秒数，用于判定是否跨过出手帧。
            if (drawnWeapon != desired && before < move.Release)
            {
                // 出手前目标不再适合当前武器，快速倒回蓄力并换武器。
                attackTime = Mathf.MoveTowards(before, 0f, delta * 2.8f);
                if (attackTime == 0f) attackTime = -1f;
            }
            else
            {
                attackTime = Mathf.Min(before + delta, move.Duration);
                if (before < move.Release && attackTime >= move.Release)
                {
                    if (Time.time < nextAttackTime[(int)drawnWeapon])
                    {
                        attackTime = move.Release - 0.0001f;
                    }
                    else
                    {
                        // 精确取出手帧的锚点，帧时间较长也不会把起点挪到后坐姿势。
                        attackTime = move.Release;
                        ShowPose();
                        Release(target);
                        nextAttackTime[(int)drawnWeapon] = Time.time + move.Interval;
                        return;
                    }
                }
                if (attackTime >= move.Duration) attackTime = -1f;
            }
            ShowPose();
            return;
        }

        if (drawnWeapon != desired)
        {
            float lowerTime = drawnWeapon == Weapon.Rifle ? RifleLowerTime : OtherLowerTime; // 收回当前武器所需的完整秒数。
            drawProgress = Mathf.MoveTowards(drawProgress, 0f, delta / lowerTime);
            if (drawProgress == 0f) drawnWeapon = desired;
        }

        if (drawnWeapon == desired && drawnWeapon != Weapon.Idle)
        {
            move = Moves[(int)drawnWeapon];
            drawProgress = Mathf.MoveTowards(drawProgress, 1f, delta / move.Raise);
            if (drawProgress == 1f && Time.time + move.Release >= nextAttackTime[(int)drawnWeapon])
            {
                if (drawnWeapon == Weapon.Rifle)
                {
                    ShowPose();
                    Release(target);
                    nextAttackTime[(int)drawnWeapon] = Time.time + move.Interval;
                    return;
                }
                attackTime = 0f;
            }
        }
        ShowPose();
    }

    // 按当前进度取样原动画或新增武器动画，再把蓄力特效定位到这一帧。
    private void ShowPose()
    {
        var move = Moves[(int)drawnWeapon]; // 当前武器两段动画的状态与时间数据。
        float breathPhase = idleTime / BreathPeriod; // 原呼吸循环的归一化相位。
        art.localPosition = artRestPosition;
        art.localRotation = Quaternion.identity;
        if (drawProgress <= 0f)
        {
            animator.Play(IdleState, 0, breathPhase);
        }
        else if (drawnWeapon == Weapon.Rifle)
        {
            animator.SetFloat(Breath, (1f - Mathf.Cos(breathPhase * 2f * Mathf.PI)) * 0.5f);
            animator.Play(move.Equip, 0, drawProgress);
        }
        else if (attackTime >= 0f)
        {
            animator.Play(move.Attack, 0, attackTime / move.Duration);
        }
        else
        {
            animator.Play(move.Equip, 0, drawProgress);
        }
        animator.Update(0f);

        if (drawProgress >= 1f && attackTime < 0f && drawnWeapon != Weapon.Rifle)
        {
            Vector3 scale = art.localScale; // 新武器举稳后的身体缩放，脚底支点保持不动。
            scale.y *= 1f + Mathf.Sin(breathPhase * Mathf.PI * 2f) * 0.009f;
            art.localScale = scale;
        }
        bool windingUp = attackTime >= 0f && attackTime < move.Release; // 当前是否处于出手前的蓄力阶段。
        float windup = windingUp ? Mathf.SmoothStep(0f, 1f, attackTime / move.Release) : 0f; // 蓄力动作的缓动相位。
        heldDart.enabled = drawnWeapon == Weapon.Dart && drawProgress >= 0.72f && (attackTime < 0f || windingUp);
        if (heldDart.enabled)
        {
            Vector2 pullback = dartHoverOffset + new Vector2(-0.065f, 0.046f); // 甩腕前飞镖抬高并向脸侧退半步。
            Vector2 offset = windup < 0.76f // 镖从手背先后引，再随甩腕加速到脱手点。
                ? Vector2.Lerp(dartHoverOffset, pullback, windup / 0.76f)
                : Vector2.Lerp(pullback, dartReleaseOffset, (windup - 0.76f) / 0.24f);
            offset.y += Mathf.Sin(Time.time * 9f) * 0.012f * (1f - windup);
            heldDart.transform.localPosition = offset;
            heldDart.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(windup * Mathf.PI) * -13f);
        }
        chargingFlash.enabled = drawnWeapon == Weapon.Laser && windingUp;
        if (chargingFlash.enabled)
        {
            chargingFlash.transform.localPosition = laserMuzzle;
            chargingFlash.color = new Color(1f, 1f, 1f, windup * 0.83f);
            chargingFlash.transform.localScale = Vector3.one * ((0.08f + windup * 0.14f) / goldFlash.bounds.size.x);
        }
    }

    // 仅在目标此时仍然有效时出手。target 为本帧武器匹配的目标碰撞框。
    private void Release(Collider2D target)
    {
        if (!NaikangShot.IsTarget(target)) return;
        int layer = spriteRenderer.sortingLayerID; // 与草坪角色共用的 Game 排序层。
        switch (drawnWeapon)
        {
            case Weapon.Rifle:
                GameObject bullet = Instantiate(bulletPrefab, art.TransformPoint(muzzleOffset), transform.rotation); // 原步枪子弹实例。
                bullet.GetComponent<GlassesRifleBullet>().LimitToLane(laneBottom, laneTop);
                break;
            case Weapon.Laser:
                PlayLaserVoice();
                ReleaseLaser(art.TransformPoint(laserMuzzle), layer);
                break;
            case Weapon.Scatter:
                Vector3 muzzle = art.TransformPoint(scatterMuzzle); // 短管枪两管之间的世界坐标。
                NaikangShot.Flash(scatterFlash, muzzle, layer, 0.45f, 0.12f);
                NaikangShot.FireScatter(pelletSprite, scatterFlash, muzzle, layer, target.bounds, enemyFilter,
                    laneBottom, laneTop, ColumnBoundary(Mathf.Min(plantedColumn + 3, columns.Count - 1)));
                break;
            case Weapon.Staff:
                Vector3 strike = target.ClosestPoint(art.TransformPoint(staffTip)); // 棍尖处最近的敌人碰撞点。
                strike.z = transform.position.z;
                NaikangShot.Flash(staffArc, art.TransformPoint(staffTip + new Vector2(-0.12f, 0.05f)), layer, 0.82f, 0.15f);
                NaikangShot.Flash(scatterFlash, strike, layer, 0.36f, 0.14f);
                NaikangShot.Damage(target, StaffDamage);
                break;
            case Weapon.Dart:
                Vector3 hand = art.TransformPoint(dartReleaseOffset); // 甩镖帧中，飞镖离开手指的世界坐标。
                NaikangShot.Flash(dartFlash, hand, layer, 0.27f, 0.10f);
                NaikangShot.ThrowDart(dartSprite, dartFlash, hand, layer, target);
                break;
        }
    }

    // 激光出手时按四分之一概率播放语音，掷骰用 0 到 1 的随机数。
    private void PlayLaserVoice()
    {
        if (AudioManager.Instance != null && Random.value < 0.25f)
            AudioManager.Instance.PlaySFX(Config.NaikangLaserVoiceSound);
    }

    // muzzle 是金白长枪的枪口世界坐标，layer 是排序层。光束瞬时结算一次并穿透整条线路。
    private void ReleaseLaser(Vector3 muzzle, int layer)
    {
        float edge = ColumnBoundary(columns.Count - 1); // 草坪最右侧的格边世界 X。
        float length = edge - muzzle.x; // 从枪口至最右格边的光束世界长度。
        NaikangShot.Beam(laserSprite, muzzle, layer, length);
        NaikangShot.Flash(goldFlash, muzzle, layer, 0.66f, 0.19f);
        var damaged = new HashSet<GameObject>(); // 同一束激光已经结算的敌人，以免多个碰撞框重复受伤。
        foreach (Collider2D enemy in enemies) // 检查与本次光束同路且相交的每个敌人。
        {
            if (!NaikangShot.IsTarget(enemy)) continue;
            Bounds bounds = enemy.bounds; // 当前敌人用于判断行和光束横向覆盖的碰撞范围。
            if (!InLane(bounds.center.y) || bounds.center.x < transform.position.x ||
                bounds.center.x >= edge || bounds.max.x < muzzle.x || !damaged.Add(enemy.gameObject)) continue;
            Vector3 impact = enemy.ClosestPoint(new Vector2(bounds.center.x, muzzle.y)); // 光束在当前敌人上的世界接触点。
            impact.z = muzzle.z;
            NaikangShot.Flash(goldFlash, impact, layer, 0.51f, 0.17f);
            NaikangShot.Damage(enemy, LaserDamage);
        }
    }
}
