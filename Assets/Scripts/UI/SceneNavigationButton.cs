using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 响应界面按钮点击，进入指定场景；冒险模式会先同步播放开场音轨和动画。
public class SceneNavigationButton : MonoBehaviour
{
    // 点击后加载的场景名称。
    [SerializeField, Tooltip("点击后加载的场景名称")]
    private string targetScene;

    // 是否在加载场景前先播放 Config.StartAdventureMusic 并等待它结束。
    [SerializeField, Tooltip("加载前先播完开场音乐")]
    private bool playMusicBeforeLoad;

    // 基于音轨播放进度采样的菜单出土动画，开始按钮不需要此引用。
    [SerializeField, Tooltip("随开场音轨播放的出土动画")]
    private Animation adventureAnimation;

    // 加载目标场景，避免连续点击重复触发。
    public void LoadTargetScene()
    {
        Button button = GetComponent<Button>(); // 触发跳转的按钮。
        if (!button.interactable) return;
        button.interactable = false;
        if (playMusicBeforeLoad)
            StartCoroutine(PlayMusicThenLoad());
        else
            SceneManager.LoadScene(targetScene);
    }

    // 开场音乐只播一次。用音源的实际进度驱动动画，播完后加载目标场景。
    private IEnumerator PlayMusicThenLoad()
    {
        AudioManager audio = AudioManager.Instance; // 当前背景音乐播放器。
        AnimationClip clip = adventureAnimation != null ? adventureAnimation.clip : null; // 出土动画的片段。
        if (clip != null)
            adventureAnimation.gameObject.SetActive(true);

        float duration = audio != null ? audio.PlayBGM(Config.StartAdventureMusic, restart: true, loop: false) : 0f; // 音轨总秒数，加载失败时为零。
        if (duration > 0f)
        {
            while (audio != null && audio.TryGetBgmPlaybackTime(out float seconds)) // seconds 是当前音轨的实际播放位置。
            {
                if (clip != null)
                    clip.SampleAnimation(adventureAnimation.gameObject, Mathf.Min(seconds, clip.length));
                yield return null;
            }

            if (audio != null) audio.StopBGM();
        }
        else if (clip != null)
        {
            // 音轨不可用时仍播放出土动画，并在播完后进入关卡。
            adventureAnimation.Play();
            yield return new WaitForSeconds(clip.length);
        }

        SceneManager.LoadScene(targetScene);
    }
}
