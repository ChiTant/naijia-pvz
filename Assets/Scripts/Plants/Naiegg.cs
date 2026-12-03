using UnityEngine;

// 奶蛋阻挡僵尸，按生命切换破损待机，受到致命伤害时在原格孵化奶鸡。
public sealed class Naiegg : Plant
{
    private static readonly int DamageStageParameter = Animator.StringToHash("DamageStage"); // 完整为 0，轻度为 1，重度为 2。
    [SerializeField, Tooltip("奶蛋被打破时孵出的奶鸡")]
    private Naiji hatchlingPrefab; // 自带破壳动画和战斗配置的奶鸡预制体。
    private Animator animator; // 播放蛋壳待机循环的根节点动画组件。
    private int startingHP; // 从预制体读取的初始生命点数，用于计算两个破损阈值。
    private int damageStage; // 上次发送给 Animator 的破损档位。

    // 创建手持预览前缓存 Animator 和初始生命。
    protected override void Awake()
    {
        animator = GetComponent<Animator>();
        startingHP = HP;
        base.Awake();
    }

    // 种下后按原版坚果的整数阈值分档，只有跨档时才更新 Animator。
    protected override void EnableUpdate()
    {
        int stage = HP < startingHP / 3 ? 2 : HP < startingHP * 2 / 3 ? 1 : 0; // 当前生命对应的破损档位。
        if (stage == damageStage) return;

        damageStage = stage;
        animator.SetInteger(DamageStageParameter, stage);
    }

    // 奶蛋种下后受到致命伤害时，在同一行的格心孵出一只奶鸡。
    protected override void OnLethalDamage()
    {
        if (PlantedCell != null && hatchlingPrefab != null)
            Instantiate(hatchlingPrefab, transform.position, Quaternion.identity);
    }
}
