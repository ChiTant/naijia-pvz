using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 管理草坪鼠标输入，包括手持植物、铲子、阳光收集和奶象瞄准。
public class HandManager : MonoBehaviour
{
    // 本场景的输入和种植管理器实例，由 Awake 注册。
    public static HandManager Instance { get; private set; }
    // 场景注册的植物模板，选卡时按 PlantType 查找。
    [Tooltip("所有可种植植物的预制体列表，按植物类型查找")]
    public List<Plant> plantPrefabList;

    private Plant currentPlant; // 当前跟随鼠标的预览实例。
    private Card selectedCard;  // 提供成本和冷却的原卡槽。

    private Naielephant aiming; // 当前由鼠标指挥发射的汉堡象。
    [SerializeField, Tooltip("战斗时显示的铲槽")] private GameObject shovelBank;
    [SerializeField, Tooltip("放在槽里的铲子图标")] private GameObject dockedShovel;
    [SerializeField, Tooltip("覆盖画布上跟随鼠标的铲子")] private RectTransform shovelCursor;
    [SerializeField, Tooltip("手持铲子时接收卡栏点击的透明区域")] private GameObject shovelReturnArea;
    private Plant shovelTarget; // 当前被铲子指向并高亮的已种植物。
    private readonly List<Collider2D> pointerHits = new List<Collider2D>(); // 复用鼠标下的碰撞体列表。

    // 注册场景实例，供卡牌处理点击时访问。
    private void Awake()
    {
        Instance = this;
    }

    // 等 EventSystem 更新完本帧指针，再移动预览并处理草坪输入。
    private void LateUpdate()
    {
        // 暂停时既不移动手持预览也不处理点击，避免在暂停界面上误操作草坪。
        if (PauseMenu.IsPaused)
            return;

        FollowCursor();
        bool holdingShovel = shovelCursor.gameObject.activeSelf; // 当前是否显示手持铲子。
        if (holdingShovel)
        {
            shovelCursor.position = Input.mousePosition;
            if (Input.GetMouseButtonDown(1))
            {
                SetShovelHeld(false);
                return;
            }
        }
        if (aiming != null)
        {
            if (Input.GetMouseButtonDown(1))
            {
                CancelAim();
                return;
            }
            aiming.MoveSight(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        }
        bool clicked = Input.GetMouseButtonDown(0); // 只在左键按下的这一帧执行操作。
        if (!clicked && !holdingShovel) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            SetShovelTarget(null);
            return;
        }
        Camera camera = Camera.main; // 用于屏幕坐标转世界坐标的主相机。
        if (camera != null)
            HandleWorldPointer(camera.ScreenToWorldPoint(Input.mousePosition), clicked);
    }

    // 检查世界坐标 position。clicked 为真时执行点击，否则只更新铲除目标的高亮。
    private void HandleWorldPointer(Vector2 position, bool clicked)
    {
        // 检查点下的所有碰撞体，阳光优先，僵尸等碰撞体不会挡住种植格。
        Naielephant elephant = null; // 鼠标直接命中的象身。
        Cell cell = null; // 记住找到的第一个格子，遍历完阳光后再处理。
        Physics2D.OverlapPoint(position, ContactFilter2D.noFilter, pointerHits);
        foreach (Collider2D hit in pointerHits) // hit 是当前位置下的一个碰撞体。
        {
            Sun sun = hit.GetComponentInParent<Sun>(); // 该碰撞体所属的阳光，可能挂在父对象上。
            if (sun != null && !sun.Collected)
            {
                SetShovelTarget(null);
                if (clicked) sun.Collect();
                return;
            }

            if (hit.TryGetComponent(out Naielephant body)) elephant = body; // body 是当前碰撞框上的象。

            // hitCell 是该碰撞体同一对象上的格子组件。
            if (cell == null && hit.TryGetComponent(out Cell hitCell))
                cell = hitCell;
        }

        if (shovelCursor.gameObject.activeSelf)
        {
            SetShovelTarget(cell != null ? cell.currentPlant : null);
            if (clicked)
            {
                if (shovelTarget != null)
                {
                    shovelTarget.RemoveFromLawn();
                    AudioManager.Instance?.PlaySFX(Config.ShovelRemoveSound);
                }
                SetShovelHeld(false);
            }
            return;
        }
        if (!clicked) return;
        if (currentPlant != null)
        {
            if (cell != null) OnCellClick(cell);
            return;
        }
        if (aiming != null)
        {
            if (cell == null) cell = aiming.FindTargetCell(position);
            if (cell != null)
            {
                aiming.ThrowAt(cell, position);
                CancelAim();
            }
            return;
        }
        if (elephant == null && cell != null) elephant = cell.currentPlant as Naielephant;
        if (elephant != null && elephant.BeginAim(position)) aiming = elephant;
    }

    // 战斗开始时显示铲槽，失败时由 GameManager 传入 false 收起铲子。
    internal void SetShovelAvailable(bool available)
    {
        SetShovelHeld(false);
        shovelBank.SetActive(available);
    }

    // 铲槽按钮与手持时的卡栏共用此入口，一次点击只拿起或放下一件东西。
    public void OnShovelClick()
    {
        if (currentPlant != null) CancelSelection();
        else if (aiming != null) CancelAim();
        else
        {
            bool pickingUp = !shovelCursor.gameObject.activeSelf; // 当前点击是否拿起铲子。
            SetShovelHeld(pickingUp);
            if (pickingUp) AudioManager.Instance?.PlaySFX(Config.ShovelClickSound);
        }
    }

    // held 表示拿起铲子，切换底座、光标和卡栏的归还热区。
    private void SetShovelHeld(bool held)
    {
        SetShovelTarget(null);
        dockedShovel.SetActive(!held);
        shovelReturnArea.SetActive(held);
        shovelCursor.position = Input.mousePosition;
        shovelCursor.gameObject.SetActive(held);
        Cursor.visible = !held;
    }

    // 将提示从上一株移交给 target，传入空值可清除提示。
    private void SetShovelTarget(Plant target)
    {
        if (shovelTarget == target) return;
        if (shovelTarget != null) shovelTarget.SetShovelHighlight(false);
        shovelTarget = target;
        if (target != null) target.SetShovelHighlight(true);
    }

    // 离开关卡或禁用输入时恢复系统鼠标。
    private void OnDisable()
    {
        if (shovelCursor != null && shovelCursor.gameObject.activeSelf) SetShovelHeld(false);
    }

    // 退出瞄准并隐藏准星，保留装填完毕的汉堡。
    private void CancelAim()
    {
        if (aiming != null) aiming.HideSight();
        aiming = null;
    }

    // 再点原卡槽会取消手持预览。切换卡槽时，先确认新卡可用且能找到植物，再替换预览。
    // card 是本次点击的卡槽实例。
    public void SelectPlant(Card card)
    {
        if (selectedCard == card)
        {
            CancelSelection();
            return;
        }
        if (!card.CanPlant) return;

        Plant plantPrefab = GetPlantPrefab(card.plantType); // 与新卡槽类型匹配的植物模板。
        if (plantPrefab == null)
        {
            print("要种植的植物不存在");
            return;
        }

        CancelAim();
        CancelSelection();
        currentPlant = GameObject.Instantiate(plantPrefab);
        selectedCard = card;
        AudioManager.Instance?.PlaySFX(Config.ShovelClickSound);
        FollowCursor();
    }

    // 销毁手持预览并清除所选卡槽。
    private void CancelSelection()
    {
        if (currentPlant != null)
            Destroy(currentPlant.gameObject);

        currentPlant = null;
        selectedCard = null;
    }

    // 用卡槽的 plantType 查找第一个同类型预制体，找不到时返回 null。
    private Plant GetPlantPrefab(PlantType plantType)
    {
        foreach (Plant plantPrefab in plantPrefabList) // plantPrefab 是本轮检查的预制体组件。
        {
            if (plantPrefab.plantType == plantType)
            {
                return plantPrefab;
            }
        }
        return null;
    }

    // 有手持植物时，将预览移动到鼠标对应的草坪平面位置。
    public void FollowCursor()
    {
        if (currentPlant == null) return;

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); // 鼠标换算后的世界坐标。
        mouseWorldPosition.z = 0; // 草坪位于世界坐标的 z = 0 平面
        currentPlant.transform.position = mouseWorldPosition;
    }

    // 落地前再次检查阳光和格子。种植失败时保留选择，玩家可以直接点另一格。
    // cell 是点击命中的目标格子。
    public void OnCellClick(Cell cell)
    {
        if (currentPlant == null || !selectedCard.CanPlant) return;
        if (!cell.AddPlant(currentPlant)) return;

        AudioManager.Instance?.PlaySFX(Config.PlantingSound, 0.65f);
        PlayPlantVoice(currentPlant.plantType);
        selectedCard.OnPlanted();
        currentPlant = null;
        selectedCard = null;
    }

    // 植物落地时播放语音：Naikang 和 nairat 从各自的语音里随机选一句，naiegg 播“安迪”，
    // naiSquash 播“嘎嘎滴”。
    // plantType 是刚种下的植物类型。
    private void PlayPlantVoice(PlantType plantType)
    {
        if (AudioManager.Instance == null) return;

        switch (plantType)
        {
            case PlantType.GlassesRifle:
                string[] voices = Config.NaikangVoiceSounds; // Naikang 可选的语音路径。
                AudioManager.Instance.PlaySFX(voices[Random.Range(0, voices.Length)]);
                break;
            case PlantType.naiegg:
                AudioManager.Instance.PlaySFX(Config.NaieggVoiceSound);
                break;
            case PlantType.nairat:
                string[] nairatVoices = Config.NairatVoiceSounds; // 奶鼠可选的种植语音路径。
                AudioManager.Instance.PlaySFX(nairatVoices[Random.Range(0, nairatVoices.Length)]);
                break;
            case PlantType.naiSquash:
                AudioManager.Instance.PlaySFX(Config.NaiSquashVoiceSound);
                break;
        }
    }
}
