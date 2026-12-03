using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 战斗场景的暂停菜单：处理 ESC 和右上角菜单按钮、音量滑条、全屏开关、重新开始与返回主菜单。
public class PauseMenu : MonoBehaviour
{
    // 保存全屏选择的 PlayerPrefs 键。
    private const string FullScreenKey = "Menu.FullScreen";

    // 当前是否处于暂停状态；输入脚本据此忽略草坪鼠标操作。
    public static bool IsPaused { get; private set; }

    // 整个暂停界面，包含遮罩、菜单石板和两个确认框。
    [SerializeField, Tooltip("整个暂停界面")]
    private GameObject pausePanel;

    // 重新开始的确认框。
    [SerializeField, Tooltip("重新开始确认框")]
    private GameObject restartDialog;

    // 返回主菜单的确认框。
    [SerializeField, Tooltip("返回主菜单确认框")]
    private GameObject leaveDialog;

    // 确认框后面的遮罩，用来压暗菜单石板。
    [SerializeField, Tooltip("确认框遮罩")]
    private GameObject dialogDim;

    // 背景音乐音量滑条，数值 0~1。
    [SerializeField, Tooltip("音乐音量滑条")]
    private Slider musicSlider;

    // 音效音量滑条，数值 0~1。
    [SerializeField, Tooltip("音效音量滑条")]
    private Slider sfxSlider;

    // 全屏开关。
    [SerializeField, Tooltip("全屏开关")]
    private Toggle fullScreenToggle;

    // 屏幕右上角的菜单按钮。
    [SerializeField, Tooltip("右上角菜单按钮")]
    private Button menuButton;

    // 菜单石板上的重新开始按钮，点击后先弹出确认框。
    [SerializeField, Tooltip("重新开始按钮")]
    private Button restartButton;

    // 菜单石板上的主菜单按钮，点击后先弹出确认框。
    [SerializeField, Tooltip("主菜单按钮")]
    private Button mainMenuButton;

    // 石板下方的回到游戏按钮。
    [SerializeField, Tooltip("回到游戏按钮")]
    private Button resumeButton;

    // 重新开始确认框里的确认按钮。
    [SerializeField, Tooltip("重新开始的确认按钮")]
    private Button restartConfirmButton;

    // 重新开始确认框里的取消按钮。
    [SerializeField, Tooltip("重新开始的取消按钮")]
    private Button restartCancelButton;

    // 离开确认框里的确认按钮。
    [SerializeField, Tooltip("离开的确认按钮")]
    private Button leaveConfirmButton;

    // 离开确认框里的取消按钮。
    [SerializeField, Tooltip("离开的取消按钮")]
    private Button leaveCancelButton;

    // 绑定按钮与滑条回调，并隐藏暂停界面，保证进入战斗时处于运行状态。
    private void Awake()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        restartDialog.SetActive(false);
        leaveDialog.SetActive(false);
        dialogDim.SetActive(false);

        menuButton.onClick.AddListener(OpenPause);
        restartButton.onClick.AddListener(ShowRestartDialog);
        mainMenuButton.onClick.AddListener(ShowLeaveDialog);
        resumeButton.onClick.AddListener(ClosePause);
        restartConfirmButton.onClick.AddListener(RestartLevel);
        restartCancelButton.onClick.AddListener(CloseDialog);
        leaveConfirmButton.onClick.AddListener(BackToMainMenu);
        leaveCancelButton.onClick.AddListener(CloseDialog);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        fullScreenToggle.onValueChanged.AddListener(SetFullScreen);
    }

    // 用播放器里保存的音量刷新滑条，并恢复上次选择的全屏状态。
    private void Start()
    {
        float bgm = AudioManager.Instance != null ? AudioManager.Instance.BgmVolume : 0.6f; // 当前背景音乐音量。
        float sfx = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : 0.8f; // 当前音效音量。
        musicSlider.SetValueWithoutNotify(bgm);
        sfxSlider.SetValueWithoutNotify(sfx);

        // 存储过全屏选择就按它恢复；编辑器里只同步开关，避免反复切换 Game 视图。
        bool fullScreen = PlayerPrefs.GetInt(FullScreenKey, Screen.fullScreen ? 1 : 0) == 1;
        if (!Application.isEditor)
            Screen.fullScreen = fullScreen;
        fullScreenToggle.SetIsOnWithoutNotify(fullScreen);
    }

    // 退出时恢复时间缩放，避免暂停状态被带进其他场景。
    private void OnDestroy()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }

    // 监听 ESC：有确认框时先关确认框，否则在暂停与继续之间切换。
    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (restartDialog.activeSelf || leaveDialog.activeSelf)
            CloseDialog();
        else if (IsPaused)
            ClosePause();
        else
            OpenPause();
    }

    // 打开暂停界面并冻结游戏时间。
    public void OpenPause()
    {
        if (IsPaused || GameManager.Instance.IsGameEnd)
            return;

        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);

        // 暂停时把背景音乐也停住，回到游戏再从原进度接着播。
        if (AudioManager.Instance != null)
            AudioManager.Instance.PauseBGM();

        PlaySound(Config.PauseSound);
    }

    // 关闭暂停界面并恢复游戏时间。
    public void ClosePause()
    {
        if (!IsPaused)
            return;

        CloseDialog();
        pausePanel.SetActive(false);
        IsPaused = false;
        Time.timeScale = 1f;

        // 恢复暂停时停下的背景音乐。
        if (AudioManager.Instance != null)
            AudioManager.Instance.ResumeBGM();

        PlaySound(Config.ButtonClickSound);
    }

    // 显示重新开始的确认框。
    private void ShowRestartDialog()
    {
        dialogDim.SetActive(true);
        restartDialog.SetActive(true);
        PlaySound(Config.ButtonClickSound);
    }

    // 显示返回主菜单的确认框。
    private void ShowLeaveDialog()
    {
        dialogDim.SetActive(true);
        leaveDialog.SetActive(true);
        PlaySound(Config.ButtonClickSound);
    }

    // 关掉所有确认框，回到菜单石板。
    private void CloseDialog()
    {
        restartDialog.SetActive(false);
        leaveDialog.SetActive(false);
        dialogDim.SetActive(false);
    }

    // 确认重新开始：恢复时间后重载当前战斗场景，并让选卡音乐从头再播一遍。
    public void RestartLevel()
    {
        PlaySound(Config.ButtonClickSound);
        Time.timeScale = 1f;
        IsPaused = false;

        // 重载后场景音乐与当前一致会被跳过，所以先强制从头播放选卡音乐。
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBGM(Config.ChosenMusic, true);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 确认离开：恢复时间后回到主菜单场景。
    public void BackToMainMenu()
    {
        PlaySound(Config.ButtonClickSound);
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene("MenuScene");
    }

    // 拖动音乐滑条时立即更新背景音乐音量。
    private void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.BgmVolume = value;
    }

    // 拖动音效滑条时立即更新音效音量。
    private void SetSfxVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SfxVolume = value;
    }

    // 切换全屏开关时改写屏幕模式并记住选择。
    private void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreenMode = isFullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.fullScreen = isFullScreen;
        PlayerPrefs.SetInt(FullScreenKey, isFullScreen ? 1 : 0);
        PlaySound(Config.ButtonClickSound);
    }

    // 播放一次界面音效；没有播放器时直接跳过。
    private void PlaySound(string clipPath)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(clipPath);
    }
}
