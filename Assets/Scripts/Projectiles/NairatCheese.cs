using UnityEngine;

// 奶酪沿抛物线落到投掷时的目标位置，落地时对落点附近的僵尸造成范围伤害。
public class NairatCheese : MonoBehaviour
{
    // 落点周围这个半径内的僵尸都会受到伤害，单位为世界单位。
    private const float HitRadius = 0.55f;
    // 每次落地对范围内每只僵尸造成的伤害。
    private const int Damage = 40;

    private Vector3 start;       // 奶酪离手时的世界坐标。
    private Vector3 destination; // 投出时确定的世界落点，沿用起点的 Z 值。
    private float duration;     // 从离手到落地的飞行秒数。
    private float height;       // 轨迹相对起落点连线的最大抬升距离。
    private float elapsed;      // 离手后累计的飞行秒数。
    private bool hasLanded;     // 已结算落点伤害的标记，防止同一颗奶酪重复结算。

    // 由 Nairat 在生成后调用。target 是投出时敌人碰撞体中心的世界坐标。
    // 记录固定落点，并按水平距离计算飞行时长和抛物线高度。
    public void Launch(Vector3 target)
    {
        start = transform.position;
        destination = new Vector3(target.x, target.y, start.z);
        float distance = Mathf.Abs(destination.x - start.x); // 起点与目标之间的水平距离。
        duration = Mathf.Clamp(distance / 5f, 0.55f, 1.45f);
        height = Mathf.Clamp(distance * 0.22f, 0.65f, 1.7f);
    }

    // 每帧推进抛物线轨迹并旋转奶酪，到达落点后结算伤害并销毁。
    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration); // 归一化飞行进度，0 为起点，1 为落点。
        // 先算从起点到落点的直线位置，再叠加高度：起落时为零，飞到一半时最高。
        transform.position = Vector3.Lerp(start, destination, t) + Vector3.up * (4f * height * t * (1f - t));
        transform.Rotate(0, 0, -420f * Time.deltaTime);
        if (t >= 1f)
            Land();
    }

    // 在落点结算范围伤害。落点固定于投出时刻，所以附近还在移动的僵尸也能被覆盖。
    private void Land()
    {
        if (hasLanded)
            return;
        hasLanded = true;

        // 落点半径内的所有碰撞体，用来找出被溅射到的僵尸。
        Collider2D[] hits = Physics2D.OverlapCircleAll(destination, HitRadius);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Zombie"))
                continue;

            // zombie 是碰撞体上接收伤害的僵尸组件。
            if (hit.TryGetComponent(out IZombieDamageable zombie))
                zombie.TakeDamage(Damage);
        }

        Destroy(gameObject);
    }
}
