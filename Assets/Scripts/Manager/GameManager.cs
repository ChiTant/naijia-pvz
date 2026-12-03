using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// 串联开场镜头、战前选卡、准备提示、正式开局与胜负结算。
public class GameManager : MonoBehaviour
{
    // 本场景的游戏流程管理器实例，由 Awake 注册。
    public static GameManager Instance { get; private set; }

    // 选卡确认且镜头返回草坪后播放的准备提示组件。
    [Tooltip("镜头回到草坪后播放的准备提示")]
    public PrepareUI prepareUI;

    // 战前显示阵容，确认后平移到战斗位置的卡栏。
    [Tooltip("选卡和战斗共用的卡槽面板")]
    public CardListUI cardListUI;

    [Tooltip("僵尸进屋后播放的失败提示")]
    public FailUI failUI; // 本场景的失败界面组件。
    [SerializeField, Tooltip("胜负共用的结算遮罩和按钮")] private GameObject resultPanel;
    [SerializeField, Tooltip("胜利时显示的向日葵和标题")] private GameObject victoryBanner;
    public bool IsGameEnd { get; private set; } // 本局是否已结算，阻止重复结算或打开暂停菜单。

    // 镜头到达右侧后显示的选卡面板。
    [SerializeField, Tooltip("战前选卡面板")] private GameObject seedChooserPanel;

    // 右侧马路上只播放展示待机的僵尸组。
    [SerializeField, Tooltip("选卡镜头中的僵尸展示组")] private GameObject seedChooserZombies;

    private SeedChooserUI seedChooser; // 面板上的阵容控制组件。
    private Transform openingCamera; // 开场时移动的主相机。
    private float lawnCameraX; // 草坪视角的相机世界 X 坐标，供回程使用。

    // 注册场景实例。
    private void Awake()
    {
        Instance = this;
    }

    // 开局收起选卡界面和卡栏，停留片刻后镜头移到右侧开始选卡。
    private void Start()
    {
        seedChooser = seedChooserPanel.GetComponent<SeedChooserUI>();
        seedChooserPanel.SetActive(false);
        seedChooserZombies.SetActive(false);
        cardListUI.gameObject.SetActive(false);
        openingCamera = Camera.main.transform;
        lawnCameraX = openingCamera.position.x;

        StartCoroutine(PlayOpening());
    }

    // 进入场景先停留两秒，再让镜头右移到选卡位置。
    private IEnumerator PlayOpening()
    {
        // 停留时长，单位秒，按游戏内时间计时。
        yield return new WaitForSeconds(2f);

        seedChooserZombies.SetActive(true);
        Animator[] previewAnimators = seedChooserZombies.GetComponentsInChildren<Animator>(); // 展示组内各僵尸的动画组件。
        for (int i = 0; i < previewAnimators.Length; i++) // i 是展示顺序，用于错开动作起点。
        {
            Animator animator = previewAnimators[i]; // 当前正在设置的展示动画。
            animator.Update(0f);
            animator.Play(0, 0, i * 0.19f); // 哈希 0 保留当前状态，从循环中的不同位置开始。
        }

        openingCamera.DOMoveX(5f, 1f)
            .SetLink(gameObject)
            .OnComplete(ShowSeedChooser);
    }

    // 镜头在右侧停下时打开面板，再显示已经清空卡片的顶部卡栏。
    private void ShowSeedChooser()
    {
        seedChooser.Open(cardListUI);
        cardListUI.gameObject.SetActive(true);
    }

    // 由「一起捧腹吧」调用。确认阵容后平移卡栏，镜头返回后播放准备提示。
    public void ConfirmSeedSelection()
    {
        if (!seedChooser.TryConfirm()) return;

        cardListUI.ShowCardListUI();
        openingCamera.DOMoveX(lawnCameraX, 1f)
            .SetLink(gameObject)
            .OnComplete(ShowPrepareUI);
    }

    // 房屋触发器发现僵尸进屋时，以失败结束本局。
    public void GameEndFail()
    {
        FinishGame(false);
    }

    // won 表示本局是否守住全部波次。锁定首次结果，冻结草坪并显示对应结算界面。
    internal void FinishGame(bool won)
    {
        if (IsGameEnd) return;
        IsGameEnd = true;
        ZombieManager.Instance.HideWaveUI();
        HandManager.Instance.SetShovelAvailable(false);
        HandManager.Instance.enabled = false;
        Time.timeScale = 0f;
        resultPanel.SetActive(true);
        victoryBanner.SetActive(won);
        if (!won) failUI.Show();
        resultPanel.GetComponentInChildren<Button>().Select();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBGM();
            AudioManager.Instance.PlaySFX(won ? Config.WinMusic : Config.LoseMusic);
            if (!won)
            {
                // 两段笑声同时叠在原失败音乐上，各按一半音效音量混入。
                AudioManager.Instance.PlaySFX(Config.LoseLaughSound, 0.5f);
                AudioManager.Instance.PlaySFX(Config.ChewingVoiceSound, 0.5f);
            }
        }
    }

    // 镜头复位后播放准备提示。
    private void ShowPrepareUI()
    {
        seedChooserZombies.SetActive(false);
        prepareUI.Show(OnPrepareUIComplete);
    }

    // 准备提示播放完后，切到战斗音乐并开启种植、全局产光和僵尸波次。
    private void OnPrepareUIComplete()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBGM(Config.BattleMusic);

        cardListUI.EnableCardList();
        HandManager.Instance.SetShovelAvailable(!IsGameEnd);
        SunManager.Instance.StartProduce();
        ZombieManager.Instance.StartSpawn();
    }
}
