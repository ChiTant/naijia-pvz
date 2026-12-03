using DG.Tweening;
using UnityEngine;

// 草坪上的一次性植物。落地后计时开箱，等概率放出一株植物或一只敌人。
public sealed class PlantBlindBox : Plant
{
    private const float OpenDelay = 1f; // 落地到开奖的游戏秒数。
    private const float BreakDuration = 0.32f; // 盒盖和盒身弹开、淡出的游戏秒数。

    [SerializeField, Tooltip("盒子晃动时使用的画面根节点")]
    private Transform art; // 只动立绘，种植位置和碰撞体保持在格心。
    [SerializeField, Tooltip("开箱时向上弹出的盒盖")]
    private SpriteRenderer lid; // 上半层精灵。
    [SerializeField, Tooltip("开箱时向左弹出的盒身")]
    private SpriteRenderer box; // 下半层精灵。
    [SerializeField, Tooltip("盲盒可生成的六种单格植物")]
    private Plant[] plantRewards; // 每项对应一份等概率奖池结果。
    [SerializeField, Tooltip("盲盒可生成的五种敌方僵尸")]
    private GameObject[] zombieRewards; // 每项与任意一种植物的概率相同。

    private float openTime; // 绝对开奖时间，使用暂停时停止的 Time.time。
    internal bool IsPending => PlantedCell != null; // 已落地且尚未打开，胜利判定需等待。

    // cell 是种下的格子，right 是基类可选的第二格，盲盒只占一格。
    public override void TransitionToEnable(Cell cell, Cell right = null)
    {
        base.TransitionToEnable(cell, right);
        openTime = Time.time + OpenDelay;
        if (AudioManager.Instance != null)
        {
            string[] voices = Config.BlindBoxPlantVoiceSounds; // 每次落地从两段语音抽取一段。
            AudioManager.Instance.PlaySFX(voices[Random.Range(0, voices.Length)]);
        }
    }

    // 已种植时让盒身逐渐晃动，到一秒时释放格子并开奖。
    protected override void EnableUpdate()
    {
        if (!IsPending) return;

        float remaining = openTime - Time.time; // 距离开奖的游戏秒数。
        if (remaining > 0f)
        {
            float shake = Mathf.InverseLerp(0.55f, 0f, remaining); // 越接近开奖，摇晃幅度越大。
            art.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(remaining * 37f) * 10f * shake);
            return;
        }

        Cell cell = PlantedCell; // 释放前记住开奖所在的种植格。
        ReleaseCell();
        GetComponent<Collider2D>().enabled = false;

        int rewardIndex = Random.Range(0, plantRewards.Length + zombieRewards.Length); // 两类结果取同一个均匀下标。
        if (rewardIndex < plantRewards.Length)
            cell.AddPlant(Instantiate(plantRewards[rewardIndex]));
        else
            ZombieManager.Instance.SpawnBoxZombie(zombieRewards[rewardIndex - plantRewards.Length], cell);

        PlayBreak();
    }

    // 开奖后仅保留碰撞已关闭的两片盒子，弹开淡出后销毁。
    private void PlayBreak()
    {
        art.localRotation = Quaternion.identity;
        Sequence burst = DOTween.Sequence().SetLink(gameObject); // 只使用游戏时间，切场时随盒子回收。
        burst.Join(lid.transform.DOLocalMove(new Vector3(0.52f, 0.90f, 0f), BreakDuration).SetRelative().SetEase(Ease.OutCubic));
        burst.Join(lid.transform.DOLocalRotate(new Vector3(0f, 0f, -55f), BreakDuration));
        burst.Join(box.transform.DOLocalMove(new Vector3(-0.37f, -0.17f, 0f), BreakDuration).SetRelative().SetEase(Ease.OutCubic));
        burst.Join(box.transform.DOLocalRotate(new Vector3(0f, 0f, 28f), BreakDuration));
        burst.Join(lid.DOFade(0f, BreakDuration).SetEase(Ease.InQuad));
        burst.Join(box.DOFade(0f, BreakDuration).SetEase(Ease.InQuad));
        burst.OnComplete(() => Destroy(gameObject));
    }
}
