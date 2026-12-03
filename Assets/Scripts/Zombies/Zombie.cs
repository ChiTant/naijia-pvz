using UnityEngine;

// 控制僵尸沿草坪向左走，碰到植物后停下并播放啃食动画。
public class Zombie : MonoBehaviour
{
    // 决定僵尸每帧执行哪种行为。
    enum ZombieState
    {
        Move, // 沿草坪向左行走。
        Eat,  // 遇到植物后停止移动并播放啃食动画。
        Die   // 预留的死亡状态。
    }
    ZombieState zombieState = ZombieState.Move; // 当前状态，生成后从移动开始。
    private Rigidbody2D rgd; // 驱动二维移动的刚体。
    private Collider2D bodyCollider; // 用于触发接触和读取僵尸身体中心的碰撞框。
    private Collider2D biteTarget; // 当前正在啃食的植物碰撞体。
    public float speed = 0.25f; // 向左位移的速度系数，与固定时间步相乘得到单次移动距离。

    private Animator anim; // 根据是否啃食切换动作的动画组件。
    // 缓存移动、接触判定和切换动画需要的组件。
    void Start()
    {
        rgd = GetComponent<Rigidbody2D>();  
        anim = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
    }

    // 每帧按移动、啃食或死亡状态调用对应的更新方法。
    void Update()
    {
        switch (zombieState)
        {
            case ZombieState.Move:
                MoveUpdate();
                break;
            case ZombieState.Eat:
                EatUpdate();
                break;
            case ZombieState.Die:
                DieUpdate();
                break;
            default:
                break;
        }
    }

    // 给二维刚体设置向左的下一位置，纵坐标保持当前行。
    void MoveUpdate()
    {
        rgd.MovePosition(rgd.position + new Vector2(-speed * Time.fixedDeltaTime, 0));
    }

    // 播放啃食动画期间检查目标是否已销毁。
    void EatUpdate()
    {
        if (biteTarget == null)
            StopBiting();
    }

    // 预留死亡状态的每帧更新入口。
    void DieUpdate()
    {
       
    }

    // collision 是刚重叠的碰撞体。走过种植格中心后，忽略身后新种下的植物。
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // plant 是候选的啃食目标，负责按种植位置判断能否开始啃食。
        if (zombieState == ZombieState.Move && collision.CompareTag("Plant") &&
            collision.TryGetComponent(out Plant plant) && plant.CanBeBittenFrom(bodyCollider.bounds.center.x))
        {
            biteTarget = collision;
            anim.SetBool("isAtakking", true);
            zombieState = ZombieState.Eat;
        }
    }

    // 离开当前啃食的植物时恢复行走。
    // collision 是刚结束重叠的碰撞体。
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == biteTarget)
            StopBiting();
    }

    // 清除啃食目标，恢复向左行走。
    private void StopBiting()
    {
        biteTarget = null;
        anim.SetBool("isAtakking", false);
        zombieState = ZombieState.Move;
    }
}
