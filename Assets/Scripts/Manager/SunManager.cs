using TMPro;
using UnityEngine;

// 管理阳光总数和界面上的数字，同时定时从草坪上方生成阳光。
public class SunManager : MonoBehaviour
{
    // 本场景的阳光管理器实例，由 Awake 注册。
    public static SunManager Instance { get; private set; }

    // 当前阳光余额，初值来自场景配置。
    [SerializeField]
    [Tooltip("阳光点数")]
    private int sunPoint;
    // 卡牌可读取的当前阳光余额。
    public int SunPoint
    {
        get { return sunPoint; }
    }
    // 随余额更新的界面文本，也是收集动画终点的参考对象。
    [Tooltip("显示阳光点数的文本")]
    public TextMeshProUGUI sunPointText;
    public float produceTime = 10f;       // 全局下落阳光的生成间隔，单位为秒。
    public float produceTimer = 0;       // 这一轮生成计时已累计的秒数。
    public GameObject sunPrefab;         // 全局下落阳光使用的预制体。
    public bool isStartProduce;          // 是否开始推进全局阳光生成计时。

    // 注册场景实例，供卡牌和阳光访问。
    private void Awake()
    {
        Instance = this;
    }
    // 用场景余额初始化界面，产光计时由 GameManager 启动。
    private void Start()
    {
        UpdateSunPointText();
    }

    // 开启生成后，每帧推进全局阳光计时。
    private void Update()
    {
        if(isStartProduce)
        produceSun();
    }
    // 开启全局生成开关，计时在 Update 中推进。
    public void StartProduce()
    {
        isStartProduce=true;
    }

    // 将当前阳光余额写入界面文本。
    private void UpdateSunPointText()
    { 
    sunPointText.text = SunPoint.ToString();
    }

    // 计时达到生成间隔时重置计时，并随机选取一条竖直下落路径。
    void produceSun()
    {
        produceTimer+= Time.deltaTime;
        if(produceTimer>=produceTime)
        {
            produceTimer=0;
           GameObject go= GameObject.Instantiate(sunPrefab); // 本轮生成的下落阳光实例。
           Vector3 position = new Vector3(Random.Range(-4.5f, 6.5f), 6.2f, -1); // 先作世界起点，调整 Y 后用作落点。
              go.transform.position=position;
              position.y = Random.Range(-3.8f, 3.2f);
              go.GetComponent<Sun>().LinearTo(position);
           
        }
    }
    // 种植成功后扣除 point 点阳光，并刷新界面。
    public void SubSun(int point)
    {
        sunPoint -= point;
        UpdateSunPointText();
    }
    // 收集动画抵达终点后增加 point 点阳光，并刷新界面。
    public void AddSun(int point)
    {
        sunPoint += point;
        UpdateSunPointText();
    }
    // 把卡栏上的阳光数字位置换算到草坪，返回收集动画的世界终点。
    // 卡槽进场会移动数字，因此在点击收集时读取实际位置。
    public Vector3 GetSunPointTextPosition()
    {
        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(sunPointText.canvas.worldCamera, sunPointText.transform.position); // 阳光数字的屏幕像素位置。
        Vector3 position = Camera.main.ScreenToWorldPoint(screenPosition); // 屏幕点对应的草坪横纵坐标。
        position.z = 0; // 世界坐标 z = 0 是草坪平面。
        return position;
    }
}
