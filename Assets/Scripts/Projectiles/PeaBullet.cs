using UnityEngine;

// 控制单颗豌豆向右飞行，命中僵尸后扣血并播放一次爆裂特效。
public class PeaBullet : MonoBehaviour
{
    private float speed = 5.62f; // 原版每秒 333 像素按草坪格距折算的世界单位数。
    private int damage = 20; // 命中僵尸时扣除的生命值。
    private bool hasHit; // 销毁在帧末生效，用此标记防止一颗子弹触发多次命中。

    // 在触发点单次播放并自动清理的粒子预制体。
    [SerializeField]
    [Tooltip("豌豆命中时播放的爆裂粒子")]
    private ParticleSystem hitEffectPrefab;

    // 生成后安排 10 秒超时回收，避免未命中的子弹无限存在。
    private void Start()
    {
        Destroy(gameObject, 10f);
    }

    // 每帧沿自身的局部右方移动。
    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    // collision 是刚与豌豆重叠的碰撞体。只在第一次碰到带 Zombie 标签的目标时结算。
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || !collision.CompareTag("Zombie"))
            return;

        hasHit = true;
        // 取目标碰撞体上离子弹最近的世界坐标，保留子弹所在的渲染深度。
        Vector3 hitPosition = collision.ClosestPoint(transform.position);
        hitPosition.z = transform.position.z;
        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, hitPosition, Quaternion.identity);

        // zombie 是碰撞体上接收伤害的僵尸组件。
        if (collision.TryGetComponent(out IZombieDamageable zombie))
        {
            NaijiangHeadwear headwear = collision.GetComponentInChildren<NaijiangHeadwear>(); // 命中对象若戴着头盔，需要播放不同的音效。
            string hitSound = headwear != null && headwear.Armor > 0 ? Config.PeaArmorSound : Config.PeaHitSound; // 按扣血前的命中部位选择音效。
            zombie.TakeDamage(damage);
            AudioManager.Instance?.PlaySFX(hitSound, 0.45f);
        }

        Destroy(gameObject);
    }
}
