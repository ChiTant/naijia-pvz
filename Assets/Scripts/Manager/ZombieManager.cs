using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 预排正式波次，按倒计时与本波血量出怪，并等待所有敌人与盲盒结算。
public class ZombieManager : MonoBehaviour
{
    private const float FirstWaveDelay = 18f; // 准备提示结束后留给玩家种植的秒数。
    private const float MinWaveTime = 4f; // 出场超过该秒数才允许血量判定催波。
    private const float QuickWaveDelay = 2f; // 满足血量条件时，下一波剩余的秒数。
    private const int WavesPerFlag = 5; // 每五波出现一次旗帜波。
    private const float FlagWarningTime = 7.5f; // 每个旗帜波入场前的额外预警秒数。
    private const float LastBannerTime = 2f; // 最终波标语出现的秒数。

    private static readonly int[] WaveSizes = { 1, 2, 3, 5, 10, 5, 6, 9, 12, 17 }; // 各波正式出场数量，共 70 只。
    private static readonly int[] ArmorBudgets = { 0, 0, 0, 2, 6, 3, 7, 11, 16, 26 }; // 每波在保留普通僵尸名额后，给路障与铁桶的额外点数。
    private static readonly int[] NaifenCounts = { 0, 0, 0, 0, 1, 1, 1, 1, 2, 3 }; // 每波预留的奶粉名额，共 9 只。
    private const int FirstSigmaWave = 8; // 第 8 波起每波一只 Sigma，共 3 只，波次从 1 起算。

    public static ZombieManager Instance { get; private set; } // 本局的出怪管理器，由 Awake 注册。

    [Tooltip("每个出生点的 Y 对齐本行格心")]
    public Transform[] spawnPointList; // 正式波次可选的各路世界出生点。
    [Tooltip("普通、路障、铁桶奶僵及两种后期僵尸")]
    public GameObject[] zombiePrefabList; // 场景登记的僵尸模板，列表顺序不限。

    [SerializeField, Tooltip("战斗波次界面的根节点")] private GameObject waveUI;
    [SerializeField, Tooltip("大波来袭的预警图")] private GameObject flagWarning;
    [SerializeField, Tooltip("最后一波的提示图")] private GameObject finalBanner;
    [SerializeField, Tooltip("关卡进度的已走部分")] private Image progressFill;
    [SerializeField, Tooltip("标记当前波次的进度头像")] private RectTransform progressMarker;

    private bool started; // 已开启正式波次，避免重复启动协程。
    private readonly List<GameObject> activeZombies = new List<GameObject>(); // 正式与开箱敌人，供清场判胜使用。
    private readonly List<Transform> availableLanes = new List<Transform>(); // 每轮抽完有效路线后重新装入，避免连续堆在同一路。
    private Transform previousLane; // 上一次使用的路线，避免抽完重填时立即重复。

    // 注册场景实例，准备结束后由 GameManager 开波。
    private void Awake()
    {
        Instance = this;
        HideWaveUI();
    }

    // 每局只启动一次出怪协程，开战时显示进度条。
    public void StartSpawn()
    {
        if (started) return;
        started = true;

        SetProgress(0);
        if (waveUI != null) waveUI.SetActive(true);
        StartCoroutine(SpawnWaves());
    }

    // 胜负结算时将进度和正在显示的预警一起收起。
    internal void HideWaveUI()
    {
        if (flagWarning != null) flagWarning.SetActive(false);
        if (finalBanner != null) finalBanner.SetActive(false);
        if (waveUI != null) waveUI.SetActive(false);
    }

    // 开局生成名单，按波放出敌人，最后等待场上敌人以及已种下的盲盒回收。
    private IEnumerator SpawnWaves()
    {
        GameObject[][] waves = PickWaves(); // 本局每一波的模板名单。
        yield return new WaitForSeconds(FirstWaveDelay);

        List<IZombieDamageable> latestWave = new List<IZombieDamageable>(); // 本波正式敌人，开箱敌人及旧波均不计入催波。
        for (int wave = 0; wave < waves.Length; wave++) // wave 是从 0 起算的波次下标。
        {
            bool isFinal = wave == waves.Length - 1; // 只有本关最后一波需要显示最终提示。
            bool isFlag = (wave + 1) % WavesPerFlag == 0; // 第 5 波与第 10 波为旗帜波。
            if (isFlag)
            {
                if (flagWarning != null) flagWarning.SetActive(true);
                AudioManager.Instance?.PlaySFX(Config.HugeWaveSound);
                yield return new WaitForSeconds(FlagWarningTime);
                if (flagWarning != null) flagWarning.SetActive(false);
                if (isFinal && finalBanner != null) finalBanner.SetActive(true);
                AudioManager.Instance?.PlaySFX(Config.FlagWaveSound);
            }
            else if (wave == 0)
                AudioManager.Instance?.PlaySFX(Config.FirstWaveSound);

            latestWave.Clear();
            foreach (GameObject prefab in waves[wave]) // prefab 是本波要生成的一只僵尸的模板。
            {
                Transform lane = PickLane(); // 本次抽到的有效出生点。
                if (prefab == null || lane == null) continue;

                Vector3 position = lane.position; // 出生点以本行格心为 Y 基准。
                position.x += Random.Range(0f, 0.9f); // 右侧横向偏移，让同波敌人错开走入画面。
                if (prefab.TryGetComponent<NaijiangSigma>(out _))
                    position.x += 0.9f; // 让每波压轴的 Sigma 从队伍后方入场。
                GameObject zombie = SpawnZombieAt(prefab, position); // 正式波次的敌人实例。
                if (zombie.TryGetComponent(out IZombieDamageable damageable)) // damageable 提供当前剩余生命。
                    latestWave.Add(damageable);
            }
            SetProgress(wave + 1);

            if (!isFinal)
                yield return WaitForNextWave(latestWave);
            else
            {
                yield return new WaitForSeconds(0.6f);
                AudioManager.Instance?.PlaySFX(Config.FinalWaveSound);
                yield return new WaitForSeconds(LastBannerTime - 0.6f);
                if (finalBanner != null) finalBanner.SetActive(false);
            }
        }

        // zombie 是已生成的敌人，box 是场景中的盲盒（含手持预览）。
        while (activeZombies.Exists(zombie => zombie != null) ||
               System.Array.Exists(FindObjectsByType<PlantBlindBox>(), box => box.IsPending))
            yield return null;
        GameManager.Instance.FinishGame(true);
    }

    // 每波预留普通僵尸名额，以额外点数加重护甲阵容。返回从首波到最终波的模板名单。
    private GameObject[][] PickWaves()
    {
        if (zombiePrefabList == null) zombiePrefabList = System.Array.Empty<GameObject>();
        GameObject basic = System.Array.Find(zombiePrefabList, prefab => prefab != null && prefab.name == "naijiang"); // 普通奶僵。
        GameObject cone = System.Array.Find(zombiePrefabList, prefab => prefab != null && prefab.name == "naijiang_cone"); // 路障奶僵。
        GameObject bucket = System.Array.Find(zombiePrefabList, prefab => prefab != null && prefab.name == "naijiang_bucket"); // 铁桶奶僵。
        GameObject naifen = System.Array.Find(zombiePrefabList, prefab => prefab != null && prefab.TryGetComponent<Naifen>(out _)); // 第 5 波起登场的奶粉。
        GameObject sigma = System.Array.Find(zombiePrefabList, prefab => prefab != null && prefab.TryGetComponent<NaijiangSigma>(out _)); // 第 8 波起登场的 Sigma。
        Debug.Assert(basic != null && cone != null && bucket != null && naifen != null && sigma != null,
            "波次缺少普通、路障、铁桶、Naifen 或 Sigma 的预制体。", this);

        GameObject[][] waves = new GameObject[WaveSizes.Length][]; // 后续协程按此顺序生成。
        for (int wave = 0; wave < waves.Length; wave++) // wave 是从 0 起算的波次下标。
        {
            GameObject[] lineup = new GameObject[WaveSizes[wave]]; // 这一波的固定名额。
            int points = ArmorBudgets[wave]; // 当前剩余的额外预算，路障扣 1，铁桶扣 3。
            int regularSlots = lineup.Length; // 留给三种奶僵的名额。
            if (wave + 1 >= FirstSigmaWave && sigma != null)
                lineup[--regularSlots] = sigma;
            if (naifen != null)
            {
                for (int i = 0; i < NaifenCounts[wave]; i++) // i 是本波已排入的奶粉数量。
                    lineup[--regularSlots] = naifen;
            }

            // slot 是当前要填的普通阵容位置。每波保留一只普通奶僵。
            lineup[0] = basic;
            for (int slot = 1; slot < regularSlots; slot++)
            {
                // 随波次和预算开放候选后，按普通 4、路障 4、铁桶 3 的相对权重抽选。
                int coneWeight = points >= 1 && cone != null ? 4 : 0; // 路障可选时使用的权重。
                int bucketWeight = wave >= 6 && points >= 3 && bucket != null ? 3 : 0; // 第 7 波起开放铁桶。
                int pick = Random.Range(0, 4 + coneWeight + bucketWeight); // 本次抽中的权重位置。
                if (pick < 4)
                    lineup[slot] = basic;
                else if (pick < 4 + coneWeight)
                {
                    lineup[slot] = cone;
                    points--;
                }
                else
                {
                    lineup[slot] = bucket;
                    points -= 3;
                }
            }
            waves[wave] = lineup;
        }
        return waves;
    }

    // 用 latestWave 的出场生命抽取催波阈值，等待倒计时到零或提前进入两秒倒计时。
    private IEnumerator WaitForNextWave(List<IZombieDamageable> latestWave)
    {
        float healthThreshold = TotalHealth(latestWave) * Random.Range(0.5f, 0.65f); // 本波催波的剩余血量上限。
        float countdown = Random.Range(25f, 31f); // 这一波的基础间隔，单位秒。
        float elapsed = 0f; // 本波已过去的游戏秒数，暂停时不增长。
        while (countdown > 0f)
        {
            yield return null;
            elapsed += Time.deltaTime;
            countdown -= Time.deltaTime;
            if (elapsed > MinWaveTime && countdown > QuickWaveDelay && TotalHealth(latestWave) <= healthThreshold)
                countdown = QuickWaveDelay;
        }
    }

    // 返回 latestWave 的剩余本体生命及头盔点数，已回收敌人的贡献为零。
    private static int TotalHealth(List<IZombieDamageable> latestWave)
    {
        int total = 0; // 当前仍存活的正式敌人的累计生命。
        foreach (IZombieDamageable zombie in latestWave) // zombie 是本波的敌人承伤组件。
        {
            if (zombie is Object instance && instance != null) // instance 用于识别 Unity 已销毁的组件。
                total += zombie.RemainingHealth;
        }
        return total;
    }

    // 抽取一路并从本轮候选中移除。缺少有效出生点时返回空。
    private Transform PickLane()
    {
        if (spawnPointList == null) return null;
        if (availableLanes.Count == 0)
        {
            foreach (Transform lane in spawnPointList) // lane 是场景列表中的一个路口。
                if (lane != null) availableLanes.Add(lane);
            if (availableLanes.Count == 0) return null;
        }

        int index = Random.Range(0, availableLanes.Count); // 本次抽签的候选下标。
        if (availableLanes.Count > 1 && availableLanes[index] == previousLane)
            index = (index + 1) % availableLanes.Count;
        previousLane = availableLanes[index];
        availableLanes.RemoveAt(index);
        return previousLane;
    }

    // spawnedWaves 是已生成的正式波数，更新右下角进度和头像位置。
    private void SetProgress(int spawnedWaves)
    {
        float progress = (float)spawnedWaves / WaveSizes.Length; // 当前关卡完成的波次数比例。
        if (progressFill != null) progressFill.fillAmount = progress;
        if (progressMarker != null)
        {
            Vector2 anchor = new Vector2(progress, 0.5f); // 头像跟随填充区前沿。
            progressMarker.anchorMin = anchor;
            progressMarker.anchorMax = anchor;
        }
    }

    // 在盲盒所在 cell 的格心生成 prefab，加入最终清场判定。
    internal void SpawnBoxZombie(GameObject prefab, Cell cell)
    {
        SpawnZombieAt(prefab, cell.transform.position);
    }

    // prefab 是敌人模板，position 的 Y 是格心。对齐脚底、登记敌人并返回实例。
    private GameObject SpawnZombieAt(GameObject prefab, Vector3 position)
    {
        if (prefab.TryGetComponent<Naijiang>(out _))
            position.y += 0.567f; // 普通、路障和铁桶奶僵共用相同的脚底支点。
        else if (prefab.TryGetComponent<Naifen>(out _))
            position.y -= 0.053f; // Naifen 以疾走时的脚底高度为基准。Sigma 已按格心设置。

        GameObject zombie = Instantiate(prefab, position, Quaternion.identity); // 实际加入场上的敌人。
        activeZombies.Add(zombie);
        return zombie;
    }
}
