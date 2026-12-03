using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

// 控制单个阳光的移动、收集和超时消失。点数在收集动画抵达界面后到账。
public class Sun : MonoBehaviour
{
    // 跳跃动画的秒数，下落动画使用它的六倍。
    [Tooltip("阳光跳跃到目标位置的动画时长，单位为秒")]
    public float moveDuration = 1f;
    // 收集动画抵达后入账的阳光点数。
    [Tooltip("收集该阳光获得的阳光点数")]
    public int point=25;

    private bool collected; // 已接受收集点击时立即置为 true，防止重复入账。

    // 供 HandManager 跳过正在收集的阳光。
    public bool Collected { get { return collected; } }
    // 从生成起可存在的秒数。
    public float aliveTime=10f;
    // 从生成起累计的秒数。
    public float aliveTimer=0;

    // 每帧累计存活时间并检查是否超时。
    void Update()
    {
        JudgeAlive();
    }

    // 重开或离开关卡时取消仍在运行的位移动画，避免再访问已回收的阳光。
    private void OnDestroy()
    {
        transform.DOKill();
    }
    // 存活时间达到上限时销毁该阳光。
    public void JudgeAlive()
    {
    aliveTimer+=Time.deltaTime;
    if(aliveTimer>=aliveTime)
    Destroy(gameObject);
    
    
    }

    // 向日葵调用这个方法：把路径中点抬高，阳光就会先向上跳，再落到旁边。
    // targetPos 是跳跃结束时的世界坐标。
    public void JumpTo(Vector3 targetPos) 
    {
        Vector3 centerpos=(transform.position+targetPos)/2; // 路径的控制点，随后向上抬高。
        float distance=Vector3.Distance(transform.position, targetPos); // 起点到落点的直线距离，用来确定抬高量。
        centerpos.y += distance/2;

       transform.DOPath(new Vector3[] { transform.position, centerpos, targetPos },
        moveDuration, PathType.CatmullRom).SetEase(Ease.OutQuad);
    }
    // 由 SunManager 调用，让下落阳光沿直线路径移到世界坐标 targetPos。
    public void LinearTo(Vector3 targetPos)
    {
        transform.DOMove(targetPos, 6*moveDuration);
    }

    // 接受第一次收集点击，启动飞向计分文本的动画，抵达时加分。
    public void Collect()
    {
        if (collected) return;
        collected = true;
        AudioManager.Instance?.PlaySFX(Config.SunCollectSound);

        // 先停止原来的跳跃或下落，让阳光从当前位置飞向计分处。
        transform.DOKill();
        // col 是阳光自身的点击碰撞体。收集途中关闭它，让后续点击可落到下方格子。
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        transform.DOMove(SunManager.Instance.GetSunPointTextPosition(), 0.6f)
        // 飞行动画完成回调负责入账并销毁阳光实例。
        .OnComplete(() => { SunManager.Instance.AddSun(point); Destroy(gameObject); });
    }

}
