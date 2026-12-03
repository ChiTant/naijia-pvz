using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 常驻的背景音乐与音效播放器：从 Resources 按 Config 登记的路径加载音频，并跨场景持续播放。
public class AudioManager : MonoBehaviour
{
    // 全局唯一的播放器实例；场景里没有播放器时为 null。
    public static AudioManager Instance { get; private set; }

    // 保存背景音乐音量的 PlayerPrefs 键。
    private const string BgmVolumeKey = "Audio.BgmVolume";

    // 保存音效音量的 PlayerPrefs 键。
    private const string SfxVolumeKey = "Audio.SfxVolume";

    // 背景音乐音量，范围 0~1。
    [SerializeField, Range(0f, 1f), Tooltip("背景音乐音量")]
    private float bgmVolume = 0.6f;

    // 音效音量，范围 0~1。
    [SerializeField, Range(0f, 1f), Tooltip("音效音量")]
    private float sfxVolume = 0.8f;

    // 播放背景音乐的音源，运行时创建。
    private AudioSource bgmSource;

    // 叠加播放一次性音效的音源，运行时创建。
    private AudioSource sfxSource;

    // 已加载的音频缓存，键为 Resources 路径，避免重复加载同一首音乐。
    private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

    // 当前背景音乐的 Resources 路径，用于判断同一首音乐是否需要重新播放。
    private string currentBgmPath = string.Empty;

    // 背景音乐是否由暂停界面暂停，恢复时只还原这种暂停，避免误放其他情况下停止的音乐。
    private bool pausedByPause;

    // 只挂本组件时返回 true，表示这个对象可整对象常驻；挂在其他管理器上时为 false。
    private bool IsDedicatedObject => GetComponents<Component>().Length <= 2;

    // 背景音乐音量，范围 0~1；修改时立即生效并写入 PlayerPrefs。
    public float BgmVolume
    {
        get => bgmVolume;
        set
        {
            bgmVolume = Mathf.Clamp01(value);
            if (bgmSource != null)
                bgmSource.volume = bgmVolume;
            PlayerPrefs.SetFloat(BgmVolumeKey, bgmVolume);
        }
    }

    // 音效音量，范围 0~1；修改时立即生效并写入 PlayerPrefs。
    public float SfxVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            if (sfxSource != null)
                sfxSource.volume = sfxVolume;
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        }
    }

    // 初始化单例、音源和场景切换回调；重复的播放器会自行销毁。
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 独立对象直接销毁；挂在其他管理器上的组件只移除自身，避免误删整组对象。
            if (IsDedicatedObject)
                Destroy(gameObject);
            else
                Destroy(this);
            return;
        }

        Instance = this;
        // 只有独立对象才整对象常驻，挂在多组件对象上时不搬运该对象。
        if (IsDedicatedObject)
            DontDestroyOnLoad(gameObject);

        // 读取玩家上次调节的音量，没有记录时沿用 Inspector 里的默认值。
        bgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, bgmVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume);

        bgmSource = CreateSource(gameObject, true, bgmVolume);
        sfxSource = CreateSource(gameObject, false, sfxVolume);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 首个场景激活后补齐音乐，覆盖 sceneLoaded 早于 Awake 订阅的情况。
    private void Start()
    {
        PlaySceneMusic(SceneManager.GetActiveScene().name);
    }

    // 单例销毁时取消场景回调，允许后续场景重新创建播放器。
    private void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    // 播放场景登记的默认音乐；场景没有登记时停止当前音乐，避免音乐跨场景延续。
    public void PlaySceneMusic(string sceneName)
    {
        string clipPath = Config.MusicForScene(sceneName);
        if (string.IsNullOrEmpty(clipPath))
            StopBGM();
        else
            PlayBGM(clipPath);
    }

    // clipPath 是 Resources 音频路径，loop 决定是否循环。返回曲目时长（秒），加载失败返回 0。
    // 同一首正在播放且 restart 为 false 时不重播，但仍返回时长，便于调用方按需等待。
    public float PlayBGM(string clipPath, bool restart = false, bool loop = true)
    {
        AudioClip clip = LoadClip(clipPath);
        if (clip == null)
            return 0f;

        if (!restart && currentBgmPath == clipPath && bgmSource.loop == loop && bgmSource.isPlaying)
            return clip.length;

        bgmSource.loop = loop;
        bgmSource.clip = clip;
        bgmSource.Play();
        currentBgmPath = clipPath;
        pausedByPause = false;
        return clip.length;
    }

    // 返回背景音乐是否仍在播放。seconds 是按样本位置换算的实际播放秒数，供开场动画同步。
    internal bool TryGetBgmPlaybackTime(out float seconds)
    {
        seconds = 0f;
        AudioClip clip = bgmSource.clip; // 当前音源上的音频片段，提供采样率。
        if (clip == null || !bgmSource.isPlaying)
            return false;

        seconds = bgmSource.timeSamples / (float)clip.frequency;
        return true;
    }

    // 停止背景音乐并清空当前曲目记录。
    public void StopBGM()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
        currentBgmPath = string.Empty;
        pausedByPause = false;
    }

    // 暂停背景音乐并保留播放进度，供暂停界面调用。
    public void PauseBGM()
    {
        if (bgmSource == null || bgmSource.clip == null || !bgmSource.isPlaying)
            return;

        bgmSource.Pause();
        pausedByPause = true;
    }

    // 恢复由暂停界面暂停的背景音乐，从暂停的位置接着播。
    public void ResumeBGM()
    {
        if (bgmSource == null || !pausedByPause)
            return;

        pausedByPause = false;
        bgmSource.UnPause();
    }

    // 按 Resources 路径播放一次性音效；volumeScale 为 0~1 的额外音量比例。
    public void PlaySFX(string clipPath, float volumeScale = 1f)
    {
        AudioClip clip = LoadClip(clipPath);
        if (clip != null)
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
    }

    // 播放 Inspector 里直接引用的音效片段，保留给已有音源字段的调用方。
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
    }

    // 在 owner 上创建循环音源，clipPath 是 Resources 路径；资源缺失时返回 null，由调用方控制播放。
    internal AudioSource CreateSfxLoop(GameObject owner, string clipPath)
    {
        AudioClip clip = LoadClip(clipPath); // 从缓存或 Resources 取得的待循环片段。
        if (clip == null)
            return null;

        AudioSource source = CreateSource(owner, true, sfxVolume); // 随 owner 销毁的独立循环音源。
        source.clip = clip;
        return source;
    }

    // 切换场景完成后播放目标场景的音乐；只有单场景加载才切换，避免叠加场景打断当前音乐。
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        PlaySceneMusic(scene.name);
    }

    // 在 owner 上创建 2D 音源，loop 决定是否循环，volume 为 0~1 的初始音量。
    private static AudioSource CreateSource(GameObject owner, bool loop, float volume)
    {
        AudioSource source = owner.AddComponent<AudioSource>(); // 新建的播放器，由 owner 管理其生命周期。
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f; // 音频资源默认按 3D 导入，这里强制 2D 播放
        source.volume = volume;
        return source;
    }

    // 从 Resources 加载音频并缓存；路径为空或找不到资源时返回 null 并打印警告。
    private AudioClip LoadClip(string clipPath)
    {
        if (string.IsNullOrEmpty(clipPath))
            return null;

        if (clipCache.TryGetValue(clipPath, out AudioClip cached))
            return cached;

        AudioClip clip = Resources.Load<AudioClip>(clipPath);
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] 找不到音频 Resources/{clipPath}，请检查 Config 中的路径。", this);
            return null;
        }

        clipCache.Add(clipPath, clip);
        return clip;
    }
}
