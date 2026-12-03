using System;
using UnityEngine;
using UnityEngine.UI;

// 决定卡牌显示方式和当前由哪个状态处理方法更新。
enum CardState
{
    Disabled,   // 卡槽尚未解锁，战前预览时也保持此状态。
    Cooling,    // 种植后正在倒计时。
    WaitingSun, // 冷却已结束，等待阳光余额达到售价。
    Ready       // 冷却已结束，当前阳光足够。
}

// 卡牌和植物预制体使用同一个类型，选卡时据此找到对应的植物。
public enum PlantType
{
    Sunflower,   // 向日葵。
    PeaShooter,  // 豌豆射手。
    naiegg,      // 奶蛋。
    GlassesRifle, // 眼镜持枪角色 Naikang。
    nairat,      // 奶鼠。
    naielephant, // 双格汉堡象。
    naiSquash,   // 奶窝瓜。
    BlindBox,    // 植物盲盒。

}
// 管理卡槽售价、冷却和亮暗显示。点击时根据阶段退卡或交给 HandManager。
public class Card : MonoBehaviour
{
    // 卡槽当前状态，等准备提示结束后才能解锁。
    private CardState cardState = CardState.Disabled;
    private Action onChooserClick; // 战前点击亮卡时执行的退卡回调。
    // 选卡时用于查找同类型的植物预制体。
    [Tooltip("该卡牌对应的植物类型")]
    public PlantType plantType = PlantType.Sunflower;

    // 可用状态显示的亮色卡面。
    [Tooltip("卡牌可用（可种植）时显示的对象，冷却/阳光不足时隐藏")]
    public GameObject cardLight;
    // 冷却或余额不足时显示的灰色卡面。
    [Tooltip("卡牌不可用时显示的灰色遮罩对象，可用时隐藏")]
    public GameObject cardGray;
    // 冷却期间启用的遮罩，从全满逐渐缩减。
    [Tooltip("冷却进度显示 Image，通过 fillAmount 表示冷却剩余进度")]
    public Image cardMask;
    // 每次种植后该卡槽需要等待的秒数。
    [SerializeField]
    [Tooltip("卡牌冷却时间，单位为秒")]
    private float cdTime = 7.5f;
    // 本轮冷却已经累计的秒数。
    [Tooltip("冷却计时器，运行时累加，达到 cdTime 后结束冷却")]
    private float cdTimer = 0;
    // 判断可用性和种植成功后扣费所用的阳光价格。
    [SerializeField]
    [Tooltip("种植该卡牌所需的阳光数量")]
    private int needSunPoint=50;

    // 选卡和落地时的实时判定，要求卡槽已解锁、冷却已结束且阳光足够。
    public bool CanPlant => cardState != CardState.Disabled && cardState != CardState.Cooling
                            && needSunPoint <= SunManager.Instance.SunPoint;

    // 每帧按卡槽状态更新倒计时或检查阳光余额。
    private void Update()
    {
        switch(cardState)
        {
            case CardState.Cooling:
                CoolingUpdate();
                break;
            case CardState.Ready:
                ReadyUpdate();
                break;
            case CardState.WaitingSun:
                WaitingSunUpdate();
                break;
            default:
                break;

        }
    }


    // 累计冷却时间并缩减遮罩，时间到后重新判断阳光余额。
    void CoolingUpdate()
    {
        cdTimer += Time.deltaTime;

        if(cdTimer>=cdTime)
        {
            RefreshAvailability();
            return;
        }

        cardMask.fillAmount = (cdTime - cdTimer) / cdTime;
    }
    // 根据实时阳光余额切换为可用或等待阳光。
    private void RefreshAvailability()
    {
        if (needSunPoint <= SunManager.Instance.SunPoint)
            TransitionToReady();
        else
            TransitionToUnavailable(CardState.WaitingSun);
    }
    // 等待阳光期间，余额达到售价时点亮卡槽。
    void WaitingSunUpdate()
    {
        if(needSunPoint<=SunManager.Instance.SunPoint)
        {
            TransitionToReady();
        }
    }
    // 可用期间，若其他种植操作使余额低于售价则将卡槽置灰。
    void ReadyUpdate()
    {
        if (needSunPoint > SunManager.Instance.SunPoint)
        {
            TransitionToUnavailable(CardState.WaitingSun);
        }
    }
    // 显示灰图并隐藏冷却遮罩，state 是未解锁或阳光不足时对应的状态。
    private void TransitionToUnavailable(CardState state)
    {
        cardState = state;
        cardLight.SetActive(false);
        cardGray.SetActive(true);
        cardMask.gameObject.SetActive(false);
    }

    // 记录可用状态，显示亮图并隐藏灰图和冷却遮罩。
    void TransitionToReady()
    {
        cardState = CardState.Ready;
        cardLight.SetActive(true);
        cardGray.SetActive(false);
        cardMask.gameObject.SetActive(false);
    }

    // 由卡牌按钮调用。战前点亮卡会退回候选区，战斗中交给 HandManager。
    public void OnClick()
    {
        if (onChooserClick != null) onChooserClick();
        else HandManager.Instance.SelectPlant(this);
    }

    // 以彩色显示入选卡但保持种植锁定，onReturn 是点击此卡时的退回回调。
    public void ShowChooserPreview(Action onReturn)
    {
        cardState = CardState.Disabled;
        onChooserClick = onReturn;
        cardLight.SetActive(true);
        cardGray.SetActive(false);
        cardMask.gameObject.SetActive(false);
    }

    // 格子接受植物后才扣阳光并开始冷却，所以取消选卡不会消耗阳光。
    public void OnPlanted()
    {
        SunManager.Instance.SubSun(needSunPoint);
        cardState = CardState.Cooling;
        cardLight.SetActive(false); 
        cardGray.SetActive(true);
        cardMask.fillAmount = 1f;
        cardMask.gameObject.SetActive(true);
        cdTimer = 0;
    }

    // 清理退卡回调，以灰图锁定卡槽，等待准备提示结束。
    public void DisableCard()
    {
        onChooserClick = null;
        TransitionToUnavailable(CardState.Disabled);
    }

    // 由 CardListUI 在准备提示结束时解锁，按当前阳光余额更新亮灰状态。
    public void EnableCard()
    {
        RefreshAvailability();
    }
}
