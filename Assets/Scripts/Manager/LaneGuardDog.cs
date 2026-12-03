using System.Collections.Generic;
using UnityEngine;

// 每只黄狗守住一行，首次碰到僵尸就向右奔跑，沿途清场后离开本局。
[RequireComponent(typeof(SpriteRenderer))]
public sealed class LaneGuardDog : MonoBehaviour
{
    private const float Speed = 5.62f; // 原版小推车每秒 333 像素按草坪格距折算的世界单位数。
    private const float BodyWidth = 0.9f; // 接触判定的水平宽度，单位为世界单位。
    private const float ExitX = 11.75f; // 越过右侧出生点和画面后的回收坐标。
    private const float FramesPerSecond = 12f; // 奔跑动画每秒播放的帧数。

    [SerializeField, Tooltip("按步态顺序排列的奔跑帧")]
    private Sprite[] runFrames; // 待机图由 SpriteRenderer 提供，只在起跑后更换。
    private SpriteRenderer body; // 绘制黄狗的精灵组件。
    private ContactFilter2D enemies; // 仅命中 Enemy 层上的碰撞体，包括触发器。
    private readonly List<Collider2D> contacts = new List<Collider2D>(); // 重用当前物理步扫过的目标列表。
    private bool running; // 首次接敌后保持奔跑，途中不会停下或返回。
    private float elapsed; // 起跑后的累计游戏秒数，用于选择步态帧。

    // 缓存精灵和敌人过滤条件，等待首个物理步。
    private void Awake()
    {
        body = GetComponent<SpriteRenderer>();
        enemies.SetLayerMask(LayerMask.GetMask("Enemy"));
        enemies.useTriggers = true;
        Debug.Assert(runFrames != null && runFrames.Length > 0, "黄狗缺少奔跑帧。", this);
    }

    // 沿格心扫过本步移动的整段距离，紧贴的多个僵尸也会在同一步各自受击。
    private void FixedUpdate()
    {
        float step = running ? Speed * Time.fixedDeltaTime : 0f; // 待机时仅检测脚下，奔跑时向右扩展。
        Vector2 center = (Vector2)transform.position + Vector2.right * (step * 0.5f); // 扫描区的世界中心。
        Physics2D.OverlapBox(center, new Vector2(BodyWidth + step, 0.12f), 0f, enemies, contacts);
        foreach (Collider2D target in contacts) // target 是扫描区内一个仍可受击的僵尸碰撞体。
        {
            if (!target.TryGetComponent(out IZombieDamageable zombie)) // zombie 是黄狗扫到的可清除僵尸。
                continue;
            zombie.TakeDamage(int.MaxValue);
            if (!running) AudioManager.Instance?.PlaySFX(Config.LaneGuardSound);
            running = true;
        }

        if (!running) return;
        transform.position += Vector3.right * step;
        body.sprite = runFrames[(int)(elapsed * FramesPerSecond) % runFrames.Length];
        elapsed += Time.fixedDeltaTime;
        if (transform.position.x >= ExitX)
            Destroy(gameObject);
    }
}
