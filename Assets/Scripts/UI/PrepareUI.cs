using System;
using UnityEngine;

// 播放开场的准备提示，通过动画末尾事件通知游戏管理器。
public class PrepareUI : MonoBehaviour
{
    private Animator anim; // 播放三段开场提示的同对象 Animator。
    private Action onComplete; // 当前准备提示播放结束后要调用的回调。

    // 缓存 Animator 并暂停，等待开场镜头结束。
    private void Awake()
    {
        anim = GetComponent<Animator>();
        anim.enabled = false;
    }

    // 启用 Animator 播放准备提示，onComplete 是动画结束后调用的回调。
    public void Show(Action onComplete)
    {
        this.onComplete = onComplete;
        anim.enabled = true;
        PlayReadySound();
    }

    // 准备提示出现时播放一次“好，准备，开始”的语音。
    private void PlayReadySound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(Config.ReadySound);
    }

    // 由 PrepareUI_show 的末尾动画事件调用，取走回调以避免重复开启一局。
    private void OnShowComplete()
    {
        Action callback = onComplete; // 本次动画完成时执行的一次性回调。
        onComplete = null;
        callback?.Invoke();
    }
}
