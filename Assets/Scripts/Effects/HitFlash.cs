using UnityEngine;

// 在受伤时加亮角色的精灵，并在游戏时间内逐渐恢复原色。
internal sealed class HitFlash
{
    private const float Duration = 0.25f; // 单次闪光持续的游戏秒数。
    private static readonly int IntensityProperty = Shader.PropertyToID("_HitFlash"); // 材质的高亮参数编号。

    private readonly SpriteRenderer[] renderers; // 角色根对象及子对象的精灵渲染器。
    private readonly MaterialPropertyBlock properties = new MaterialPropertyBlock(); // 复用的单渲染器材质参数容器。
    private readonly float peakIntensity; // 刚受伤时的加亮比例，范围为 0 到 1。
    private float endTime; // 闪光结束时的游戏时间，0 表示当前没有闪光。
    private bool highlighted; // 被铲子指向时维持基础亮度，仍允许显示受击变化。

    // selected 表示当前是否被铲子指向，保留仍在淡出的受击亮度。
    internal void SetHighlighted(bool selected)
    {
        highlighted = selected;
        SetIntensity(peakIntensity * Mathf.Clamp01((endTime - Time.time) / Duration));
    }

    // 缓存 owner 的所有精灵，peakIntensity 为这个角色的最大加亮比例。
    internal HitFlash(Component owner, float peakIntensity)
    {
        renderers = owner.GetComponentsInChildren<SpriteRenderer>(true);
        this.peakIntensity = peakIntensity;
    }

    // 受伤时立即亮到峰值。淡出期间再次受伤会重新计时。
    internal void Play()
    {
        endTime = Time.time + Duration;
        SetIntensity(peakIntensity);
    }

    // 由角色每帧调用，按剩余时间线性淡出，到期后写回 0。
    internal void Update()
    {
        if (endTime == 0f)
            return;

        float remaining = endTime - Time.time; // 距离闪光结束的游戏秒数。
        SetIntensity(peakIntensity * Mathf.Clamp01(remaining / Duration));
        if (remaining <= 0f)
            endTime = 0f;
    }

    // 将 intensity 写入角色每层精灵，保留该渲染器的其他材质参数。
    private void SetIntensity(float intensity)
    {
        foreach (SpriteRenderer spriteRenderer in renderers) // 当前要更新的精灵层。
        {
            spriteRenderer.GetPropertyBlock(properties);
            properties.SetFloat(IntensityProperty, intensity + (highlighted ? 0.35f : 0f));
            spriteRenderer.SetPropertyBlock(properties);
        }
    }
}
