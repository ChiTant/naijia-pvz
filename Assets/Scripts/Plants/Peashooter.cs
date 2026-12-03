using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 种下后按 shootDuration 的间隔发射豌豆，每颗豌豆从发射点出现后自行飞行。
public class Peashooter : Plant
{
    // 首次发射前的等待和连续发射间隔的上限，均为秒。
    public float shootDuration=1.5f;
    private const float MaxShotJitter = 0.14f; // 连续发射间隔最多缩短的秒数。
    private float nextShotJitter; // 上次发射后为本轮抽取的时间缩短量，单位秒。
    // 自上次发射以来累计的秒数，发射后归零。
    public float shootTimer=0;
    // 保留的射击时间字段，当前发射判断使用 shootDuration。
    public float shootTime=2;
    // 子弹生成时使用的发射点 Transform。
    public Transform shootPointTransform;
    // 每次发射时实例化的豌豆预制体。
    public PeaBullet peaBulletPrefab;
    // 豌豆实际飞行速度由 PeaBullet 控制，这个字段目前没有参与计算。
    public float bulletSpeed=6f;
    // 本行前方射线允许命中的敌人碰撞层。
    [SerializeField, Tooltip("同路检测使用的敌人碰撞层")]
    private LayerMask enemyLayers;
    private readonly List<RaycastHit2D> laneHits = new List<RaycastHit2D>(); // 复用的本行命中列表。
    // 植物种下后逐帧计时，时间到且本行前方有僵尸进入草坪时才发射并重新计时。
    protected override void EnableUpdate()
    {
        shootTimer+=Time.deltaTime;
        if(shootTimer<shootDuration-nextShotJitter)
            return;
        // 按草坪右缘筛选同路敌人，无有效目标时继续累计计时。
        FindLawnLaneEnemies(enemyLayers, laneHits);
        if(laneHits.Count==0)
            return;
        Shoot();
        shootTimer=0;
        nextShotJitter = Random.Range(0f, MaxShotJitter);
    }
    // 在发射点的世界坐标生成一颗豌豆，由豌豆脚本接管移动。
    public void Shoot()
    {
        Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
        AudioManager.Instance?.PlaySFX(Config.PeaShotSound, 0.4f);
    }

}
    
