using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 种下后定时生产阳光。计时结束先播放发光动画，到指定画面时才生成阳光。
public class Sunflower : Plant
{
    // 首轮触发发光的秒数范围，另外等待动画事件的 2/3 秒后实际产出。
    [Tooltip("首轮发光的随机等待范围，x 为最小值，y 为最大值，单位秒")]
    public Vector2 firstProduceRange = new Vector2(3f - 2f / 3f, 12.5f - 2f / 3f);
    // 首轮之后每次产阳光的等待范围，X 为最短秒数，Y 为最长秒数。
    [Tooltip("之后每次生产阳光的随机间隔范围，x 为最小值，y 为最大值，单位秒")]
    public Vector2 produceRange = new Vector2(23.5f, 25f);
    private float produceTimer = 0f;    // 本轮等候产阳光已累计的秒数。
    private float nextProduceTime;     // 本轮需要等待的随机秒数。
    private bool hasScheduledProduce;  // 是否已安排首次产阳光的间隔。
    private bool canProduce;           // 发光已触发且本轮动画事件仍可生成一颗阳光。
    private Animator anim;            // 用于触发发光动作的 Animator。
    // 发光动画事件生成的阳光模板。
    [Tooltip("生产出的阳光预制体")]
    public GameObject sunPrefab;
    // 阳光落点与植株之间最小的水平距离。
    [Tooltip("阳光跳出的最小水平距离")]
    public float jumpMinDistance = 0.3f;
    // 阳光落点与植株之间最大的水平距离。
    [Tooltip("阳光跳出的最大水平距离")]
    public float jumpMaxDistance = 0.8f;
    // 缓存向日葵预制体上的 Animator。
    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    // 种下后首次安排产阳光间隔，之后每次计时结束都启动发光并安排下一轮。
    override protected void EnableUpdate()
    {
        if (!hasScheduledProduce)
        {
            nextProduceTime = Random.Range(firstProduceRange.x, firstProduceRange.y);
            hasScheduledProduce = true;
        }

        produceTimer += Time.deltaTime;
        if (produceTimer >= nextProduceTime)
        {
            produceTimer = 0f;
            nextProduceTime = Random.Range(produceRange.x, produceRange.y);
            canProduce = true;
            anim.SetTrigger("isGlowing");
        }
    }
    // 发光动画中的事件调用 Produce。每轮只允许生成一次，再从左右两侧随机选一个落点。
    public void Produce()
    {
        if (!canProduce) return;
        canProduce = false;

        GameObject go= GameObject.Instantiate(sunPrefab, transform.position , Quaternion.identity); // 从向日葵位置生成的阳光实例。
        float Distance = Random.Range(jumpMinDistance, jumpMaxDistance); // 跳跃的水平偏移量，随后随机赋予左右方向。
        Distance = Random.Range(0, 2) == 0 ? -Distance : Distance;
        Vector3 position=transform.position ; // 根据偏移计算出的阳光世界落点。
        position.x += Distance;
        go.GetComponent<Sun>().JumpTo(position);
    }
}
