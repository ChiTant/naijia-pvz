using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// 管理奶康的飞镖、霰弹飞行与命中，生成可自动清理的攻击特效。
public sealed class NaikangShot : MonoBehaviour
{
    private const int PelletCount = 11; // 每次霰弹视觉中飞出的灰色弹丸数。
    private const int ShotOrder = 74; // 飞行精灵在 Game 排序层中的顺序。
    private const int FlashOrder = 81; // 枪口和命中闪光在 Game 排序层中的顺序。

    // 一颗弹丸的运动与显示数据。渲染器为空时表示已经命中或飞出范围。
    private struct Pellet
    {
        public SpriteRenderer Renderer; // 弹丸的独立精灵。
        public Vector2 Velocity; // 弹丸世界速度，单位为世界单位每秒。
    }

    private Pellet[] pellets; // 齐射时生成的弹丸，飞镖实例不分配。
    private HashSet<GameObject> damaged; // 本次霰弹已经扣过血的敌人，禁止重复伤害。
    private List<RaycastHit2D> castHits; // 重用的弹丸扫掠命中列表。
    private ContactFilter2D filter; // 霰弹使用的敌人层和触发器过滤器。
    private float laneBottom; // 齐射所在路的下边界世界 Y。
    private float laneTop; // 齐射所在路的上边界世界 Y。
    private float rangeEnd; // 弹丸到达后销毁的最右侧世界 X。
    private Collider2D dartTarget; // 飞镖唯一锁定的目标触发框。
    private Vector3 dartDirection; // 飞镖当前世界飞行方向。
    private TrailRenderer dartTrail; // 飞镖身后可独立淡出的银紫尾迹。
    private Sprite impactSprite; // 命中或停飞使用的对应样式闪光。
    private int sortingLayer; // 此次攻击在草坪画面中的排序层 ID。

    // enemy 为候选碰撞框，返回是否为活着且具有场景伤害接口的僵尸。
    internal static bool IsTarget(Collider2D enemy) =>
        enemy != null && enemy.isActiveAndEnabled && enemy.CompareTag("Zombie") &&
        enemy.TryGetComponent<IZombieDamageable>(out _);

    // 让 enemy 通过既有接口承受 damage 点伤害，保留护甲、倒地和受击逻辑。
    internal static void Damage(Collider2D enemy, int damage)
    {
        // zombie 是碰撞体上接收伤害的僵尸组件。
        if (enemy.TryGetComponent(out IZombieDamageable zombie))
            zombie.TakeDamage(damage);
    }

    // 创建绘图用的独立精灵。name 为层级名称，sprite 为图片，layer 和 order 为排序层及顺序。
    internal static SpriteRenderer AddSprite(string name, Sprite sprite, int layer, int order)
    {
        SpriteRenderer renderer = new GameObject(name).AddComponent<SpriteRenderer>(); // 新对象上的渲染器。
        renderer.sprite = sprite;
        renderer.sortingLayerID = layer;
        renderer.sortingOrder = order;
        return renderer;
    }

    // sprite 是闪光帧，point 是世界位置，layer 是排序层，width 是世界宽度，duration 是存在秒数。
    internal static void Flash(Sprite sprite, Vector3 point, int layer, float width, float duration)
    {
        SpriteRenderer effect = AddSprite(sprite.name, sprite, layer, FlashOrder); // 只渲染、随后淡出的闪光。
        float scale = width / sprite.bounds.size.x; // 按图片宽度折算的世界缩放。
        effect.transform.position = point;
        effect.transform.localScale = Vector3.one * (scale * 0.72f);
        effect.transform.DOScale(scale, duration * 0.60f).SetEase(Ease.OutCubic).SetLink(effect.gameObject);
        effect.DOFade(0f, duration).SetEase(Ease.InQuad).SetLink(effect.gameObject);
        Destroy(effect.gameObject, duration);
    }

    // sprite 为金白光束，start 为枪口，layer 为排序层，length 为沿正 X 方向的世界长度。
    internal static void Beam(Sprite sprite, Vector3 start, int layer, float length)
    {
        if (length <= 0f) return;
        const float duration = 0.24f; // 亮起后再缩细、淡出的总时长，单位秒。
        SpriteRenderer beam = AddSprite("Naikang Laser Beam", sprite, layer, ShotOrder); // 完整贯穿一行的光束精灵。
        beam.transform.position = start + Vector3.right * (length * 0.5f);
        Vector3 bounds = sprite.bounds.size; // 导入光束精灵的原始世界尺寸。
        float thickness = 0.29f / bounds.y; // 初始可见光芯及外沿的纵向缩放。
        beam.transform.localScale = new Vector3(length / bounds.x, thickness, 1f);
        beam.transform.DOScaleY(thickness * 0.15f, duration).SetEase(Ease.InQuad).SetLink(beam.gameObject);
        beam.DOFade(0f, duration).SetEase(Ease.InOutSine).SetLink(beam.gameObject);
        Destroy(beam.gameObject, duration);
    }

    // 从 muzzle 发出 pelletSprite 的扇形弹丸，impact 是命中火花，layer 是排序层。
    // targetBounds 提供齐射中央的瞄点，filter 仅检查敌人层；bottom、top 和 end 是该行的 Y 边界和射程 X。
    internal static void FireScatter(Sprite pelletSprite, Sprite impact, Vector3 muzzle, int layer, Bounds targetBounds,
        ContactFilter2D filter, float bottom, float top, float end)
    {
        NaikangShot shot = new GameObject("Naikang Scatter Volley").AddComponent<NaikangShot>(); // 一次齐射及其共享结算记录。
        shot.transform.position = muzzle;
        shot.impactSprite = impact;
        shot.sortingLayer = layer;
        shot.filter = filter;
        shot.laneBottom = bottom;
        shot.laneTop = top;
        shot.rangeEnd = end;
        shot.damaged = new HashSet<GameObject>();
        shot.castHits = new List<RaycastHit2D>();
        shot.pellets = new Pellet[PelletCount];
        float aimY = Mathf.Clamp(muzzle.y, targetBounds.min.y + 0.08f, targetBounds.max.y - 0.08f); // 尽量保持正前方水平开火。
        float slope = (aimY - muzzle.y) / Mathf.Max(0.2f, targetBounds.center.x - muzzle.x); // 扇形弹幕中轴的斜率。
        for (int index = 0; index < shot.pellets.Length; index++) // 逐颗配置由中间至扇形边缘的弹丸。
        {
            float fan = index / (float)(PelletCount - 1) * 2f - 1f; // 弹丸在扇形内的相对位置，从 -1 至 1。
            SpriteRenderer renderer = AddSprite("Pellet", pelletSprite, layer, ShotOrder); // 当前弹丸的显示精灵。
            renderer.transform.SetParent(shot.transform, false);
            renderer.transform.localPosition = new Vector3(-Mathf.Abs(Mathf.Sin(index * 2.8f)) * 0.10f, fan * 0.047f);
            float diameter = 0.095f + 0.024f * Mathf.Abs(Mathf.Sin(index * 4.1f)); // 当前弹丸略有差异的直径，单位为世界单位。
            renderer.transform.localScale = Vector3.one * (diameter / pelletSprite.bounds.size.x);
            float speed = Naikang.ScatterSpeed * (0.97f - Mathf.Abs(fan) * 0.12f + Mathf.Sin(index * 2.37f) * 0.18f); // 速度错开，避免弹丸挤成一条线。
            shot.pellets[index] = new Pellet { Renderer = renderer, Velocity = new Vector2(speed, speed * (slope + fan * 0.145f)) };
        }
    }

    // 用 sprite 从 start 甩出追踪飞镖，impact 是闪光，layer 是绘图层，target 是唯一锁定的目标。
    internal static void ThrowDart(Sprite sprite, Sprite impact, Vector3 start, int layer, Collider2D target)
    {
        SpriteRenderer renderer = AddSprite("Naikang Homing Dart", sprite, layer, ShotOrder); // 镖身与淡紫尾迹共用此节点。
        NaikangShot dart = renderer.gameObject.AddComponent<NaikangShot>(); // 飞行行为和目标引用。
        float turn = Mathf.Clamp(target.bounds.center.y - start.y, -1f, 1f); // 出手上挑或下压的方向。
        dart.dartDirection = new Vector3(1f, turn * 0.52f).normalized;
        dart.dartTarget = target;
        dart.impactSprite = impact;
        dart.sortingLayer = layer;
        dart.transform.position = start;
        dart.transform.right = dart.dartDirection;
        dart.transform.localScale = Vector3.one * (0.51f / sprite.bounds.size.x);
        TrailRenderer trail = new GameObject("Dart Trail").AddComponent<TrailRenderer>(); // 随镖身拐弯的银紫色尾迹。
        trail.transform.SetParent(dart.transform, false);
        dart.dartTrail = trail;
        trail.sharedMaterial = renderer.sharedMaterial;
        trail.time = 0.115f;
        trail.minVertexDistance = 0.025f;
        trail.widthCurve = AnimationCurve.Linear(0f, 0.095f, 1f, 0f);
        trail.startColor = new Color(0.91f, 0.82f, 1f, 0.8f);
        trail.endColor = new Color(0.61f, 0.45f, 0.87f, 0f);
        trail.sortingLayerID = layer;
        trail.sortingOrder = ShotOrder - 1;
        Destroy(dart.gameObject, Naikang.DartLifetime);
    }

    // 每帧推进一组弹丸或一把追踪镖。
    private void Update()
    {
        if (pellets != null) MovePellets();
        else MoveDart();
    }

    // 逐颗扫掠本帧的运动线段，跨帧飞跃时仍能命中，并截在第三格右侧。
    private void MovePellets()
    {
        bool hasPellets = false; // 帧末是否仍有弹丸飞行。
        foreach (Pellet pellet in pellets) // 当前需要更新的弹丸。
        {
            if (pellet.Renderer == null) continue;
            Transform item = pellet.Renderer.transform; // 保存当前弹丸位置的节点。
            Vector3 origin = item.position; // 该弹丸本帧起点。
            float time = Mathf.Min(Time.deltaTime, (rangeEnd - origin.x) / pellet.Velocity.x); // 到射程终点以前可移动的秒数。
            if (time <= 0f)
            {
                Destroy(item.gameObject);
                continue;
            }
            Vector2 shift = pellet.Velocity * time; // 到本帧终点的世界位移。
            Physics2D.CircleCast(origin, 0.033f, shift.normalized, filter, castHits, shift.magnitude);
            Collider2D closest = null; // 这颗弹丸最先接触的同路敌人。
            Vector2 contact = origin; // 命中时用于显示火花的位置。
            float nearest = float.PositiveInfinity; // 最先接触点的扫掠距离。
            foreach (RaycastHit2D hit in castHits) // 本颗弹丸运动线段上重叠的触发器。
            {
                if (!IsTarget(hit.collider) || hit.distance >= nearest) continue;
                float y = hit.collider.bounds.center.y; // 当前敌人碰撞框中心所在行的世界 Y。
                if (y < laneBottom || y >= laneTop) continue;
                closest = hit.collider;
                nearest = hit.distance;
                contact = hit.point;
            }
            if (closest != null)
            {
                if (damaged.Add(closest.gameObject))
                {
                    Flash(impactSprite, new Vector3(contact.x, contact.y, origin.z), sortingLayer, 0.31f, 0.12f);
                    Damage(closest, Naikang.ScatterDamage);
                }
                Destroy(item.gameObject);
                continue;
            }
            item.position = origin + (Vector3)shift;
            if (item.position.x >= rangeEnd - 0.001f) Destroy(item.gameObject);
            else hasPellets = true;
        }
        if (!hasPellets) Destroy(gameObject);
    }

    // 镖先沿甩手方向飞出，再平滑转向锁定目标；目标失效时回收。
    private void MoveDart()
    {
        if (!IsTarget(dartTarget))
        {
            EndDart();
            return;
        }
        Vector3 destination = dartTarget.bounds.center; // 目标此刻的身体中心，而非出手时的落点。
        destination.z = transform.position.z;
        Vector3 offset = destination - transform.position; // 飞镖到目标当前中心的向量。
        float distance = offset.magnitude; // 镖与目标的世界距离。
        float step = Naikang.DartSpeed * Time.deltaTime; // 本帧前进的世界距离。
        if (distance <= step + 0.13f)
        {
            Flash(impactSprite, destination, sortingLayer, 0.46f, 0.17f);
            Damage(dartTarget, Naikang.DartDamage);
            EndDart();
            return;
        }
        float turnRate = Mathf.Lerp(40f, 13f, Mathf.Clamp01(distance / 2f)); // 近处加快转向，避免绕过移动目标。
        float maxTurn = turnRate * Time.deltaTime * Mathf.Rad2Deg; // 这一帧允许的最大转向角度，单位度。
        float angle = Vector2.SignedAngle(dartDirection, offset); // 镖身与目标方向在草坪平面内的夹角。
        dartDirection = Quaternion.AngleAxis(Mathf.Clamp(angle, -maxTurn, maxTurn), Vector3.forward) * dartDirection;
        transform.right = dartDirection;
        transform.position += dartDirection * step;
    }

    // 镖身消失时保留已画出的尾迹，让它按原时长淡出后销毁。
    private void EndDart()
    {
        dartTrail.transform.SetParent(null);
        dartTrail.emitting = false;
        Destroy(dartTrail.gameObject, dartTrail.time);
        Destroy(gameObject);
    }
}
