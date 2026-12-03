using UnityEngine;

// 控制 Naikang 的步枪子弹沿枪口方向直飞，命中僵尸后扣血并播放击中特效。
public class GlassesRifleBullet : MonoBehaviour
{
    // 命中时播放的粒子预制体，播放结束后由粒子系统自行销毁。
    [SerializeField]
    [Tooltip("命中时播放的击中特效")]
    private ParticleSystem hitEffectPrefab;

    // 销毁在帧末生效，用此标记防止一颗子弹 Trigger 触发多次命中。
    private bool hasHit;
    private float laneBottom = float.NegativeInfinity; // 奶康传入的本行下边界世界 Y。
    private float laneTop = float.PositiveInfinity; // 奶康传入的本行上边界世界 Y。

    // 发射时传入 bottom 和 top 两个世界 Y 边界，让步枪弹只结算射出时所在行的目标。
    internal void LimitToLane(float bottom, float top)
    {
        laneBottom = bottom;
        laneTop = top;
    }

    // 生成后安排超时回收，避免未命中的子弹一直留在场景里。
    private void Start()
    {
        Destroy(gameObject, Naikang.RifleLifetime);
    }

    // 每帧沿生成时的局部右方前进，与当地枪口的朝向一致。
    private void Update()
    {
        transform.Translate(Vector3.right * (Naikang.RifleSpeed * Time.deltaTime));
    }

    // collision 是刚与子弹重叠的碰撞体。只在第一次碰到带 Zombie 标签的目标时结算。
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || !collision.CompareTag("Zombie"))
            return;

        float y = collision.bounds.center.y; // 与奶康索敌使用相同的僵尸碰撞框中心。
        if (y < laneBottom || y >= laneTop)
            return;

        hasHit = true;
        // 取目标碰撞体上离子弹最近的世界坐标，并保留子弹所在的渲染深度。
        Vector3 hitPosition = collision.ClosestPoint(transform.position);
        hitPosition.z = transform.position.z;
        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, hitPosition, Quaternion.identity);

        // zombie 是碰撞体上接收伤害的僵尸组件。
        if (collision.TryGetComponent(out IZombieDamageable zombie))
            zombie.TakeDamage(Naikang.RifleDamage);

        Destroy(gameObject);
    }
}
