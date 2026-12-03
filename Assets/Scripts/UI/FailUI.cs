using UnityEngine;

// 开局隐藏失败图，失败时从第一帧播放现有的放大动画。
public class FailUI : MonoBehaviour
{
    private const string ShowState = "Base Layer.FailUI_show"; // 失败 Animator 的完整状态路径。

    [SerializeField, Tooltip("播放失败动画的图片子物体")]
    private GameObject failImage; // 由动画激活并放大的失败标语。
    private Animator animator; // 挂在失败界面父物体上的 Animator。

    // 场景加载时关闭 Animator 和失败图，准备动画结束时无需再次隐藏。
    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false;
        failImage.SetActive(false);
    }

    // 由 GameManager 在首次失败时调用，从失败动画开头播放。
    public void Show()
    {
        animator.enabled = true;
        animator.Play(ShowState, 0, 0f);
    }
}
