// 草坪上的可受伤僵尸。不同类型各自处理护甲、受击高亮和死亡。
internal interface IZombieDamageable
{
    // 当前剩余生命，包含有效护甲，用于判断本波能否提早结束。
    int RemainingHealth { get; }

    // 从这只僵尸扣除 damage 点伤害，伤害来源由调用方负责。
    void TakeDamage(int damage);
}
