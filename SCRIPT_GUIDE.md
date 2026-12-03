# 游戏脚本说明

主场景是 [GameScene](Assets/Scenes/GameScene.unity)。项目自有的 C# 脚本位于
[`Assets/Scripts`](Assets/Scripts)，按职责放在以下目录。

| 目录 | 内容 |
| --- | --- |
| [Plants](Assets/Scripts/Plants) | 植物基类与各植物的生产、攻击逻辑 |
| [Zombies](Assets/Scripts/Zombies) | 僵尸行为及头盔护甲 |
| [Projectiles](Assets/Scripts/Projectiles) | 豌豆、步枪弹、奶酪、汉堡与奶康武器的飞行、伤害及命中特效 |
| [Planting](Assets/Scripts/Planting) | 卡牌与种植格 |
| [Pickups](Assets/Scripts/Pickups) | 阳光的移动、收集和回收 |
| [Effects](Assets/Scripts/Effects) | 植物与僵尸共用的受击高亮 |
| [Manager](Assets/Scripts/Manager) | 开场、手持种植、全局阳光与僵尸波次管理器 |
| [UI](Assets/Scripts/UI) | 战前选卡、开场准备提示、卡槽面板、暂停菜单和胜负结算 |

## 脚本职责

- [SceneNavigationButton.cs](Assets/Scripts/UI/SceneNavigationButton.cs) 绑定开始按钮和冒险按钮，点击时禁用当前按钮并加载 Inspector 中配置的目标场景。勾选 `playMusicBeforeLoad` 的冒险按钮会单次播放 `Config.StartAdventureMusic`，按音源采样进度驱动出土、停顿和捧腹大笑，音轨结束后切换场景。构建场景按 `StartScene → MenuScene → GameScene` 排列。

- [PlayerNameUI.cs](Assets/Scripts/UI/PlayerNameUI.cs) 挂在 `MenuScene` 的欢迎木牌上，读取 `PlayerPrefs` 中的玩家名字，控制更改用户弹窗，拒绝空白输入，确认后同步更新欢迎牌并保存，取消时不写入存档。更改用户按钮通过 Sprite Swap 切换普通及悬停素材。

| 脚本 | 职责与依赖 |
| --- | --- |
| [Config.cs](Assets/Scripts/Manager/Config.cs) | 集中登记音乐和音效的 `Resources` 路径，常量使用相对 `Assets/Resources/` 且不带扩展名的写法（`Audio/Music/bgm4` 对应 `Assets/Resources/Audio/Music/bgm4.mp3`）。`MusicForScene()` 指定各场景的默认音乐：`StartScene` 与 `MenuScene` 共用 `MenuMusic`，`GameScene` 用 `ChosenMusic` 播选卡音乐，其余场景返回空串。`NaikangVoiceSounds` 登记种下 Naikang 时随机播放的三句语音，`NaieggVoiceSound` 登记种下 naiegg 时播放的语音，`NairatVoiceSounds` 登记种下 nairat 时随机播放的两段语音，`NaiSquashVoiceSound` 登记种下 naiSquash 时播放的语音，`BlindBoxPlantVoiceSounds` 登记植物盲盒的两段随机种植语音，`ChewingVoiceSound` 登记奶僵开始啃食时播放的语音，`NaikangLaserVoiceSound` 登记奶康发射激光时按概率播放的语音。 |
| [AudioManager.cs](Assets/Scripts/Manager/AudioManager.cs) | 常驻单例。运行时自建背景音乐和一次性音效两个 2D `AudioSource`，按 `Config` 的路径从 `Resources` 加载并缓存音频。`CreateSfxLoop()` 为啃食中的奶僵创建独立的循环音源，由奶僵控制播放和停止。`sceneLoaded` 与 `Start` 都调用 `PlaySceneMusic()`：场景登记了音乐就循环播放（同一首不重播），未登记则停止。`PlayBGM()` 返回曲目时长，可指定是否循环。`TryGetBgmPlaybackTime()` 提供实际播放进度，供菜单动画同步。`BgmVolume`、`SfxVolume` 属性即时生效并写入 `PlayerPrefs`（`Audio.BgmVolume`、`Audio.SfxVolume`），启动时读回。独立对象才 `DontDestroyOnLoad`，重复实例自动销毁。`PlaySFX(AudioClip)` 保留给 Inspector 中直接引用片段的调用方。`PauseBGM()`、`ResumeBGM()` 供暂停界面停住音乐并从暂停位置接着播，只有被暂停界面停过的音乐才会被恢复。 |
| [GameManager.cs](Assets/Scripts/Manager/GameManager.cs) | 进入场景先停留 2 秒，打开马路上的 `SeedChooserZombies` 并错开五只僵尸的待机循环起点，再把主相机右移并打开 `SeedChooserUI`。确认阵容时平移卡栏并让镜头回草坪，随后收起展示并播放准备提示。准备结束时把背景音乐切到 `Config.BattleMusic`，解锁入选卡并启动产光与僵尸波次。房屋进敌时结算失败，十波出完、已种盲盒开完且所有已生成僵尸清除后结算胜利。`FinishGame` 锁定首次结果、冻结时间和草坪输入，显示结算按钮。胜利播放胜利音乐，失败通过 `AudioManager` 同时播放原失败音乐和两段捧腹大笑语音。 |
| [HouseEntry.cs](Assets/Scripts/Manager/HouseEntry.cs) | 挂在房屋触发器上。检测到带 `Zombie` 标签的启用碰撞体进入后调用 `GameManager.GameEndFail()`。 |
| [LaneGuardDog.cs](Assets/Scripts/Manager/LaneGuardDog.cs) | 主场景在房屋前按行放置五个黄狗预制体。首次接触 Enemy 层可承伤的僵尸时，通过 `IZombieDamageable.TakeDamage()` 使其倒地，包含 Sigma。随后循环播放五帧奔跑图，扫过本行并在越过右侧出生点后销毁。 |
| [FailUI.cs](Assets/Scripts/UI/FailUI.cs) | 首次激活时关闭失败标语和 Animator。收到 `Show()` 后从头播放 `FailUI_show`，动画使用非缩放时间，在战斗冻结时激活并放大标语。 |
| [PauseMenu.cs](Assets/Scripts/UI/PauseMenu.cs) | 战斗场景的暂停菜单。ESC 或右上角“菜单”按钮把 `Time.timeScale` 置零、暂停背景音乐并显示墓板面板，再按 ESC 或点“回到游戏”恢复时间并从原进度继续播放音乐。两个音量滑条直接改 `AudioManager` 的 `BgmVolume`、`SfxVolume`；全屏开关改写 `Screen.fullScreenMode` 并记住选择。“重新开始”和“主菜单”先弹确认框，确认后分别重载当前场景、加载 `MenuScene`，退出前都会把时间缩放复位，重提前还会让选卡音乐从头播放。有确认框时 ESC 只关确认框。结算后禁止打开暂停菜单。结算按钮直接复用重开和返回主菜单的方法。`IsPaused` 供 `HandManager` 判断是否忽略草坪输入。 |
| [PrepareUI.cs](Assets/Scripts/UI/PrepareUI.cs) | 由同对象 Animator 播放准备提示，`Show()` 开始播放时会同时播放一次 `Config.ReadySound`，并使用 `PrepareUI_show` 末尾的 `OnShowComplete` 动画事件通知 `GameManager`。 |
| [SeedChooserUI.cs](Assets/Scripts/UI/SeedChooserUI.cs) | 绑定八个候选按钮及对应的战斗卡槽，最多选七种。按选入顺序排顶部，用临时彩卡播放飞入及退回，取消后补位。有入选卡且飞行动画结束时允许确认。 |
| [CardListUI.cs](Assets/Scripts/UI/CardListUI.cs) | 注册并锁定八种植物卡，顶部最多显示七张。确认阵容时水平滑至战斗位置，准备提示结束后只对入选且显示的卡槽调用 `EnableCard()`。 |
| [Card.cs](Assets/Scripts/Planting/Card.cs) | 管理卡槽费用、亮灰图和冷却遮罩。战前预览的按钮调用退卡回调；开战后点击交给 `HandManager`，用 `PlantType` 查找植物，种植成功后由 `SunManager` 扣费。 |
| [HandManager.cs](Assets/Scripts/Manager/HandManager.cs) | 管理当前卡槽和植物预览，通过主相机换算鼠标坐标。点击优先交给 `Sun`，再处理种植或奶象瞄准。左键选择已装填的奶象并指定草坪落点，右键退出瞄准并保留汉堡。种下 Naikang 时会从 `Config.NaikangVoiceSounds` 里随机播放一句语音，种下 naiegg 时播放 `Config.NaieggVoiceSound`，种下 nairat 时从 `Config.NairatVoiceSounds` 里等概率播放一句语音，种下 naiSquash 时播放 `Config.NaiSquashVoiceSound`。 |
| [Cell.cs](Assets/Scripts/Planting/Cell.cs) | 记录格内的植物。单格植物居中。奶象要求当前格和右邻格都空闲，两格一起登记同一实例，落在两格中间。 |
| [Plant.cs](Assets/Scripts/Plants/Plant.cs) | 植物基类。统一控制手持与已种植状态，记录种下时的 `Cell`，切换碰撞体和已有的 Animator。种下后调用子类的 `EnableUpdate()`，移动型植物离开时可调用 `ReleaseCell()` 归还占用格。`FindLawnLaneEnemies()` 读取本行最右种植格的实际外缘，供豌豆射手和奶鼠筛选已入场的同路敌人。`TakeDamage()` 结算生命值，非致命伤害触发 `HitFlash`，首次致命伤害先调用 `OnLethalDamage()`，再释放占用格并销毁。 |
| [Naiegg.cs](Assets/Scripts/Plants/Naiegg.cs) | 种下后的 `EnableUpdate()` 根据剩余生命更新 [奶蛋 Animator](Assets/Animations/naiegg.controller) 的 `DamageStage`，播放完整、轻度或重度破损待机。死亡时 `OnLethalDamage()` 在原格生成 [奶鸡预制体](Assets/Prefabs/naiji.prefab)。奶蛋预制体由战斗卡槽和盲盒共用，铲除只释放原格。 |
| [Naiji.cs](Assets/Scripts/Plants/Naiji.cs) | 沿奶蛋所在行向右移动，直接使用 `Plant` 的受击高亮和生命逻辑，启用碰撞后供僵尸识别。通过二维碰撞框查找接触的前方活僵尸，由啄击动画的 `Peck()` 事件调用 `IZombieDamageable` 扣血。没有目标时继续走，立绘完全越过主相机右边缘时回收。 |
| [HitFlash.cs](Assets/Scripts/Effects/HitFlash.cs) | 由 `Plant`、`Naijiang`、`Naifen` 和 `NaijiangSigma` 在受伤时调用，并随角色逐帧更新。通过 `MaterialPropertyBlock` 设置每层精灵的高亮强度，依赖预制体上的 [SpriteHitFlash 材质](Assets/Materials/SpriteHitFlash.mat)。 |
| [SunManager.cs](Assets/Scripts/Manager/SunManager.cs) | 保存全局阳光余额、更新 TextMeshPro 数字，并在收集阳光时换算数字当前所在的世界坐标。由 `GameManager` 启动定时下落产光。 |
| [ZombieManager.cs](Assets/Scripts/Manager/ZombieManager.cs) | 由 `GameManager` 调用 `StartSpawn()`。开战时按固定名额和护甲点数预排 10 波共 70 只，再用倒计时和最近一波的剩余总生命推进。第 5、10 波预警，最终波额外显示标语，进度条随波次更新。按随机顺序轮用有效路线，给同波敌人设置随机横向偏移。普通奶僵和 Naifen 按脚底支点微调出生 Y，Sigma 根节点对齐格心。盲盒通过 `SpawnBoxZombie()` 共用脚底对齐和清场登记。最后等待已种盲盒和敌人回收，再通知 `GameManager` 胜利。各波名额见 [数值记录](GAME_BALANCE.md#正式波次)。 |
| [PlantBlindBox.cs](Assets/Scripts/Plants/PlantBlindBox.cs) | 继承 `Plant`。落地时从 `Config.BlindBoxPlantVoiceSounds` 随机播放一段语音。晃动 1 秒后释放原格并抽取一种结果。单格植物通过 `Cell.AddPlant()` 启用，僵尸由 `ZombieManager` 对齐到本行。盒盖和盒身弹开淡出后回收。开箱前受致命伤或被铲除时直接回收。 |
| [Sun.cs](Assets/Scripts/Pickups/Sun.cs) | 控制单个阳光的跳跃、直线下落、收集动画和超时销毁。动画使用 DOTween，收集动画结束后由 `SunManager` 入账。阳光销毁时停止自身的位移动画，以便结算后安全切换场景。 |
| [Sunflower.cs](Assets/Scripts/Plants/Sunflower.cs) | 继承 `Plant`。按随机间隔触发发光，动画事件调用 `Produce()` 生成跳跃的 `Sun`。 |
| [Peashooter.cs](Assets/Scripts/Plants/Peashooter.cs) | 继承 `Plant`。种下后持续累计 `shootTimer`，累计达到本轮间隔时沿本行前方查询 `enemyLayers` 中已进草坪的敌人。有目标时在发射点生成 `PeaBullet` 并清零计时。每次发射后用 `shootDuration` 减去本轮随机缩短量，无目标时继续累计。 |
| [PeaBullet.cs](Assets/Scripts/Projectiles/PeaBullet.cs) | 每帧让豌豆沿局部右方移动。首次碰到带 `Zombie` 标签的目标时，从接触点生成 [PeaHitBurst](Assets/Prefabs/PeaHitBurst.prefab)，通过 `IZombieDamageable` 调用目标的 `TakeDamage()` 扣 20 点，随后销毁豌豆。未命中的豌豆在 10 秒后回收。 |
| [Naikang.cs](Assets/Scripts/Plants/Naikang.cs) | 继承 `Plant`。从 `CellList` 读取草坪边界和格心，按最近同路前方敌人的格距选择长棍、霰弹、步枪或激光。前方空出时向草坪内最近的敌人甩镖，目标可在同路身后或异路。按武器冷却与动作时间为 Animator 取帧，出手时调用 `GlassesRifleBullet` 或 `NaikangShot`。激光出手时按四分之一概率播放一次 `Config.NaikangLaserVoiceSound`。 |
| [GlassesRifleBullet.cs](Assets/Scripts/Projectiles/GlassesRifleBullet.cs) | 沿生成时的枪口朝向直线前进，首次命中发射行内带 `Zombie` 标签的目标时生成 [GlassesRifleImpact](Assets/Prefabs/GlassesRifleImpact.prefab)，通过 `IZombieDamageable` 结算伤害并销毁。伤害、速度和寿命取自 `Naikang.cs`。 |
| [NaikangShot.cs](Assets/Scripts/Projectiles/NaikangShot.cs) | 管理 11 颗霰弹弹丸的独立扫掠、单轮伤害去重和射程回收，驱动银灰飞镖转向唯一锁定目标。两种投射物的伤害与速度取自 `Naikang.cs`。也为激光、长棍、枪口和命中生成短暂精灵特效，并通过 `IZombieDamageable` 检查目标和结算伤害。 |
| [Naielephant.cs](Assets/Scripts/Plants/Naielephant.cs) | 双格奶象。用 8 帧摇尾、8 帧踩踏和 14 帧甩鼻播放动作，压扁的汉堡随鼻钩移动。落地和每枚汉堡装好时各通过 `AudioManager` 播放一次 `Config.NaielephantVoiceSound`。受 `HandManager` 指挥显示准星、锁定落点；首枚汉堡在落地后 6.25 秒就绪。甩鼻第 9 帧释放独立飞行物并开始 34.75 秒装填。 |
| [BurgerShot.cs](Assets/Scripts/Projectiles/BurgerShot.cs) | 沿抛物线飞到点击位置，按真实草坪格心计算三行三列边界，通过 `IZombieDamageable` 对范围内的可承伤僵尸各结算 1800 点伤害。面包屑冲击圈扩至九格，十二块食材向外翻滚、淡出并回收。 |
| [Nairat.cs](Assets/Scripts/Plants/Nairat.cs) | 继承 `Plant`。按同路前方已进草坪的目标距离切换待机、投掷和蹲下。跨过蓄力结束时刻时生成 `NairatCheese`。`Naifen` 进入同路前方的草坪时，优先结束攻击并关闭植物碰撞，按缩身、转身、蹬地和循环跑步的顺序向左逃跑。离格后调用 `ReleaseCell()`，整张立绘越过游戏相机左边缘后销毁。 |
| [NairatCheese.cs](Assets/Scripts/Projectiles/NairatCheese.cs) | 记录投出时敌人的位置，沿抛物线飞向固定落点。落地时对落点周围 0.55 个世界单位内带 `Zombie` 标签且实现 `IZombieDamageable` 的目标各扣 40 点生命，然后销毁。 |
| [NaiSquash.cs](Assets/Scripts/Plants/NaiSquash.cs) | 继承 `Plant`。同路前 1.5 格或后 0.5 格出现敌人时发怒、关闭自身碰撞并蓄力，跟踪到起跳时固定落点；跳砸后通过 `IZombieDamageable` 对落点一格宽同路区域中的可承伤僵尸各造成 1800 点伤害，释放种植格并压扁淡出。 |
| [Zombie.cs](Assets/Scripts/Zombies/Zombie.cs) | 用二维刚体向左移动。接触植物时调用 `Plant.CanBeBittenFrom()` 按横向位置判断是否停下啃食，离开当前目标后恢复行走。 |
| [Naijiang.cs](Assets/Scripts/Zombies/Naijiang.cs) | 挂在普通、路障和铁桶共用的 [naijiang 预制体](Assets/Prefabs/naijiang.prefab) 上，用 `Move`、`Eat`、`Die` 三个枚举状态控制行走、啃食和倒地。`FixedUpdate()` 只在行走状态推进刚体，`Update()` 更新受击高亮和啃食计时。接触植物时调用 `Plant.CanBeBittenFrom()`，持续啃食时通过独立音源循环播放 `Config.ChewingVoiceSound`，随游戏暂停和恢复并同步音效音量，离开目标、目标销毁、倒地或停用时停止。每次定期调用 `Plant.TakeDamage()` 时播放短促的 `Config.ZombieBiteSound`。自身受伤时启动 `HitFlash`，若有头盔则先调用 `NaijiangHeadwear.AbsorbDamage()`，溢出伤害由本体承受。`SetHealthPercent()` 用本体的生命比例更新动画。血量首次低于三分之二时使用 DOTween 将手部精灵掉到当前草坪行，落地两秒后移除。低于倒地阈值后停在原地，2 秒游戏时间后销毁整个奶僵。断手和倒地动作都保留头部。 |
| [NaijiangHeadwear.cs](Assets/Scripts/Zombies/NaijiangHeadwear.cs) | 挂在两个变体的 `Headwear` 子对象上。`LateUpdate()` 按当前身体精灵找到头部支点，配合原有行走与啃食动画。`AbsorbDamage()` 在剩余护甲低于最大值的三分之二和三分之一时分别切换轻损、重损图。护甲归零时隐藏子对象的头盔图，用 DOTween 播放独立的翻落特效，落地两秒后移除。 |
| [Naifen.cs](Assets/Scripts/Zombies/Naifen.cs) | 控制 `naifen` 沿本行向左疾走。重叠时用 `Plant.CanBeBittenFrom()` 判断植物是否在身前。目标挡路时停下并播放抬拳下砸，由动画事件 `PunchImpact()` 调用 `Plant.TakeDamage()`。自身受伤时调用 `HitFlash`。生命首次低于一半时把后侧拳头掉到草坪上，前侧拳头仍能攻击。生命归零时停下碰撞、播放倒地并销毁。所有状态使用同一张脸。 |
| [NaijiangSigma.cs](Assets/Scripts/Zombies/NaijiangSigma.cs) | 按本次出场的移速设置 Animator 的 `WalkRate`，让走路步频跟上实际位移。以格心高度检测同路身前的植物，停步后进入下砸。`SmashImpact()` 重新查找目标，一拳扣掉其剩余生命；`FinishSmash()` 恢复行走。用 `HitFlash` 淡出受击高亮，在低于 2000、1000 生命时分别切换底色，血量归零则关闭身体触发框、进入倒地并回收。不投掷小奶僵。 |
| [IZombieDamageable.cs](Assets/Scripts/Zombies/IZombieDamageable.cs) | 草坪敌人的统一受伤入口，由 `Naijiang`、`Naifen` 和 `NaijiangSigma` 实现。投射物、范围攻击和守线黄狗从所命中的碰撞体取得接口，各僵尸仍处理自己的护甲和死亡。`RemainingHealth` 给出实际剩余本体与头盔点数，供正式波次催波使用。 |

`GameScene` 的 `Canvas/WaveHUD` 由 `ZombieManager` 控制开关、两次旗帜预警和右下角进度，`GameManager` 结算时收起。音效路径集中在 `Config`，由 `AudioManager` 按音效音量播放。选卡接受、拿起种子或铲子、成功种植、成功铲除、首次收光、豌豆发射和命中、奶僵啃食、奶粉捶击、守线黄狗首次启动及各类波次提示各自触发相应的音效。

## 选卡和种植

镜头右移时，马路上的普通、路障、铁桶奶僵、Naifen 和 Sigma 原地展示，脚底固定，上身或手臂循环活动。镜头停下后，候选面板与空卡栏出现。点击候选卡会飞到顶部的下一个空位，点击顶部彩卡会将它退回，后面的卡补位。可带一至七种植物，飞行结束后才可确认。确认后卡栏沿 X 轴移动至战斗位置，镜头回草坪，收起僵尸展示并播放准备提示，随后解锁入选卡。

以下是准备提示结束后的种植流程。

```mermaid
flowchart LR
    A["卡牌按钮"] --> B["Card.OnClick"]
    B --> C["HandManager.SelectPlant"]
    C --> D["Plant 预览跟随鼠标"]
    D --> E["HandManager 检查世界左键点击"]
    E -->|"命中可收集阳光"| F["Sun.Collect"]
    E -->|"点击种植格"| G["Cell.AddPlant"]
    G -->|"接收植物"| H["Plant.TransitionToEnable"]
    H --> I["Card.OnPlanted"]
    I --> J["SunManager 扣费，卡槽开始冷却"]
```

1. `Card.OnClick()` 将该卡槽传给 `HandManager`。再次点击原卡槽取消预览。只有新卡
   可用且找到对应预制体时，才会替换手持植物。
2. 预览跟随鼠标在世界坐标 `z = 0` 的草坪平面移动。左键点击时，
   `HandManager` 检查该点的所有二维碰撞体。有可收集的阳光时，本次点击先处理阳光。
3. 点击格子时再次检查卡槽可用性。`Cell.AddPlant()` 调用 `Plant.TransitionToEnable(this, right)`
   记录归属并启用植物的碰撞和动画，
   随后由 `Card.OnPlanted()` 扣费并开始冷却。余额不足、卡槽冷却或格子已占用时，
   已有的手持选择会保留。
4. 冷却结束后，卡槽根据此时的余额显示为可用或等待阳光。

## 阳光、发射和僵尸

- **阳光生产**　`SunManager` 定时生成下落阳光并调用 `Sun.LinearTo()`。
  向日葵种下后开始计时，触发 Animator 的 `isGlowing`，由
  `Sunflower_Glowing.anim` 的 `Produce` 事件生成阳光并调用 `Sun.JumpTo()`。
- **阳光收集**　`Sun.Collect()` 接受点击后立即设置收集标记，停止已有移动并关闭
  点击碰撞体。飞到计分文本的位置后，回调调用 `SunManager.AddSun()` 并销毁阳光。
- **植物发射**　豌豆射手和奶鼠从格心沿本行向右检测 `enemyLayers`，射线止于本行最右种植格
  的外缘，敌人碰撞框的中心进入草坪后才参与索敌。豌豆射手逐帧累计 `shootTimer`，达到
  `shootDuration` 且有目标时发射并清零。奶鼠遇到近身敌人会蹲下，拉开距离后再投掷。
  奶酪在落点对周围一小圈僵尸各造成 40 点伤害。
- **奶康换武器**　以僵尸主碰撞框中心判断行和列，相邻格心中点是分界，种植格为距离 0。
  敌人中心进入草坪后才参与索敌。同路优先选最近的前方目标，第 0–1 格挥棍、第 2–3 格发霰弹、
  第 4–6 格使用步枪、第 7–8 格发激光。贴脸时沿用啃食判定的 0.05 世界单位容差。
  同路前方空出时，飞镖锁定草坪内距离最近的敌人，可回转命中同路身后目标。
  各武器独立计时，出手前重新检查目标。换武器时沿原动作收回，再举起新的武器。用立绘的本地枪口、
  棍尖或脱手点确定发射与特效位置。
- **奶康攻击参数**　直接修改 [Naikang.cs](Assets/Scripts/Plants/Naikang.cs) 顶部的常量。
  `Damage` 后缀以点计，`Interval` 为两次出手的最短秒数，实际间隔也受动画时序约束。
  `Speed` 以世界单位/秒计，`Lifetime` 以秒计。激光和长棍在出手帧结算。
- **僵尸啃食**　僵尸的二维触发器与植物重叠时，`Plant.CanBeBittenFrom()` 比较僵尸
  碰撞框中心与植物种植位置的世界 X 坐标。向左越过格心超过 0.05 个世界单位后，
  僵尸会继续走。开始啃食后通过 `isAtakking` 切换动画，离开当前目标或目标被销毁时恢复行走。
  奶僵定期扣除目标植物的生命值，植物生命值耗尽时销毁。
- **奶鼠逃跑**　`Nairat` 检查草坪内 `Enemy` 层同路前方的全部命中，普通僵尸遮挡时也能发现
  更远处的 `Naifen`。碰撞框盖住射线起点时，按 `Naifen` 根节点的位置确认它仍在奶鼠前方。
  发现后即开始逃跑，中途目标离开仍会跑完。前后两层渲染器在转身时短暂混合，
  奔跑时配合循环帧调整起伏。出界以游戏主相机和最右侧精灵边缘为准。
- **受击高亮**　奶僵、奶粉和植物受伤时，当前动画帧的精灵按原色加亮，再用 0.25 秒游戏时间
  线性淡出。淡出期间再次受击会回到峰值，奶僵与奶粉使用相同的峰值。

## 场景和预制体配置

| 位置 | 需要关联的对象或设置 |
| --- | --- |
| `StartScene`、`MenuScene`、`GameScene` 的 `AudioManager` | 三个场景各有一个独立的 `AudioManager` 对象，只挂该组件，不需要手动添加 `AudioSource`，从任一场景进入 Play Mode 都能从本场景对象开始播放。跨场景时首个实例常驻，后加载场景中的副本自行销毁。音频资源统一放在 `Assets/Resources/Audio`（`Music` 与 `Sound` 两个子目录），改名或移动后要同步 `Config` 里的路径。`MenuScene` 的冒险按钮勾选 `playMusicBeforeLoad`，引用 `AdventureBellyLaugh` 的 Animation，按开场音轨进度显示出土及大笑，播完后进入 `GameScene`。 |
| `GameScene` 的 `Manager` | `GameManager` 引用 `SeedChoosenPanel`、`SeedChooserZombies`、`PrepareUI`、`CardListUI`、`ResultPanel`、`VictoryBanner` 和 `FailUI`，`HandManager` 注册八种植物预制体，`SunManager` 引用 `Sun.prefab` 和 `SunPointText`，`ZombieManager` 引用五个出生点及普通、路障、铁桶奶僵、Naifen 和 Sigma 五种预制体。 |
| `GameScene` 的 `SeedChooserZombies` | 默认关闭的马路展示组。三种奶僵共用 `NaijiangPreviewIdle`，两种头盔跟随上身。Naifen 和 Sigma 分别使用 `NaifenPreviewIdle`、`SigmaPreviewIdle`。三套动画只控制上半身。展示对象只挂渲染和动画组件。 |
| `HouseCollider` 和 `Canvas/ResultPanel` | 房屋的 `BoxCollider2D` 使用触发器，并在自身的层覆盖中包含 `Enemy`。触发框右缘位于世界 X = −6.85，按草坪最左点和现有僵尸行走帧的最宽轮廓留出距离，等僵尸整只走出草坪才派发给 `HouseEntry`。结算遮罩包含黄色角色胜利贴图、失败标语、重开和主菜单按钮。`FailUI` 的 Animator 绑定 `FailUI.controller`，引用的 `FailImage` 默认停用。 |
| `GameScene` 的 `Canvas` | `SeedChoosenPanel` 上的 `SeedChooserUI` 把每个候选按钮与对应战斗卡绑定，`StartButton` 调用 `GameManager.ConfirmSeedSelection()`。临时彩卡在覆盖画布上飞行，通过屏幕坐标对齐候选区和顶部卡栏。`PrepareUI` 使用准备动画控制三段提示。 |
| `GameScene` 的 `CardListCanvas` | 主相机按 `Background` 排序层、顺序 1 绘制卡栏，位于草坪背景和 `Game` 层角色之间。顶部与候选区的卡面同为 90 × 126 画布单位，顶部木框由 `CardListBg` 与 `CardListBgRight` 拼成。`CardListUI` 从 X = 480 滑至 X = 813.72，木框、阳光数字和铲子底座随栏移动。`SunManager` 按数字的屏幕位置计算收光动画终点。 |
| `GameScene` 的暂停界面 | `Canvas/PauseButton` 是常驻的右上角“菜单”按钮；`Canvas/PauseController` 只挂 `PauseMenu`，界面隐藏时仍能响应 ESC；`Canvas/PausePanel` 默认关闭，内含 `Dim` 遮罩、`Board` 墓板（`option_dialog`，音乐和音效滑条、全屏勾选框、重新开始和主菜单按钮、底部的回到游戏石板）、`DialogDim` 以及 `RestartDialog`、`LeaveDialog` 两个由 `dialog_*` 八块边框拼成的确认框。文字使用 `NotoSerifSC-Bold SDF` 与 `SeedChooser Start Label` 材质。 |
| `CardTemplate.prefab` 与场景卡槽 | 按钮的点击事件绑定 `Card.OnClick()`。卡槽与对应植物预制体的 `plantType` 要一致，并分别配置花费和冷却。亮图、灰图和进度遮罩都拉伸至卡槽边缘。`GameScene` 的八张候选卡为向日葵、豌豆射手、奶蛋、Naikang、奶鼠、奶象、奶窝瓜和植物盲盒，顶部最多选七张。向日葵继承模板的 `card_sunflower_painted.png` 与 `card_sunflower_painted_gray.png`，其余卡槽覆盖亮图和灰图。 |
| `CellList` | 场景配置 5 行 9 列种植格，通过各格的二维碰撞轮廓处理世界点击，格子 Transform 用作种植落点。 |
| `SpawnPointList` | 五个子节点放在草坪右侧，每个节点的世界 Y 对齐对应行的格心，世界 X 为 10。`ZombieManager` 用这些节点决定出怪路线。 |
| 植物预制体 | 根对象挂载 `Plant` 或相应子类与 `Collider2D`，使用 `Plant` 标签供僵尸识别。向日葵和 Naikang 的动画依赖各自的 Animator Controller。 |
| [naiji.prefab](Assets/Prefabs/naiji.prefab) | 由奶蛋预制体引用，出生后不登记格子。根对象使用 `Plant` 标签和物理层、二维运动学刚体及 `Game` 排序组。身体、蛋壳和碎片共用 `SpriteHitFlash`，由 [奶鸡 Animator](Assets/Animations/naiji/naiji.controller) 播放破壳、行走和啄击。破壳片段的 `FinishHatching()` 事件在落地时启用碰撞。 |
| [naikang.prefab](Assets/Prefabs/naikang.prefab) | `Body` 的手持预览、待机和五种武器动作使用同一个 [姿势图集](Assets/Images/Plants/naikang/Weapons/naikang_unified_poses.png)，待机采用原来的双手姿势。`Naikang` 仍用种植格所在的 `CellList`、`Enemy` 层、步枪弹预制体及武器和手部的本地坐标来索敌和生成特效。 |
| [nairat.prefab](Assets/Prefabs/nairat.prefab) | `Body/Front` 和 `Body/Previous` 混合显示姿势。`escapePoses` 按顺序引用 [八帧逃跑图集](Assets/Images/Plants/nairat/nairat_escape.png)，每帧按脚下支点对齐。 |
| 僵尸和目标检测 | `Zombie2_1`、`naijiang`、`naifen` 与 `naijiangSigma` 的碰撞体为 `Enemy` 层触发器。豌豆射手和 Nairat 使用前向射线。Naikang 查询带 `Zombie` 标签并实现 `IZombieDamageable` 的草坪目标，用碰撞框中心区分路线。 |
| `GlassesRifleBullet.prefab` | 根对象挂载 `GlassesRifleBullet`、精灵渲染器和非触发器 `BoxCollider2D`（0.34×0.30），`hitEffectPrefab` 引用 [GlassesRifleImpact](Assets/Prefabs/GlassesRifleImpact.prefab)。 |
| `GlassesRifleImpact.prefab` | 步枪弹命中特效，素材全部自绘：`RifleImpactFlash/Spark/Shard/Smoke.png` 四张贴图与对应的 `Sprites/Default` 材质。根系统 Flash 播放星形枪口焰，子物体 `Sparks` 用拉伸渲染画出火星、`Shards` 让黄铜弹壳受重力翻滚、`Smoke` 补一小团烟雾；`Game` 排序层顺序 83–86，整体 0.16–0.55 秒后由 `Stop Action = Destroy` 自动清理。 |
| `naijiang.prefab` | 根对象挂载 `Naijiang`、精灵渲染器、Animator、二维刚体和触发器，并为 `Naijiang` 引用独立的手部精灵。控制器用 `isAtakking` 切换行走与啃食。`HPPercent` 默认值为 1，由 `Naijiang.SetHealthPercent()` 更新，低于 0.5 后切至断手动作，低于 0.00001 时播放倒地。 |
| [植物盲盒](Assets/Prefabs/PlantBlindBox.prefab) | 使用植物层、种植碰撞体及两层 `SpriteHitFlash` 精灵。预制体分别保存 6 种单格植物和 5 种敌人的奖池引用。`BlindBoxCard` 连接战前候选区，`Card_BlindBox` 以 25 阳光和 15 秒冷却加入战斗卡栏。 |
| [路障变体](Assets/Prefabs/naijiang_cone.prefab) 和 [铁桶变体](Assets/Prefabs/naijiang_bucket.prefab) | 由 `ZombieManager` 随机生成。两者继承普通奶僵的 Animator、碰撞体和 100 点本体生命。路障护甲 370 点，铁桶护甲 1100 点。`Headwear` 引用 [头盔图集](Assets/Images/Zombies/naijiang/naijiang_headwear.png) 与 12 个身体帧的佩戴支点。`Sorting Group` 将头盔和本体一起排序，组内头盔绘在本体前。 |
| [naifen.prefab](Assets/Prefabs/naifen.prefab) | 使用 `Zombie` 标签、`Enemy` 碰撞层和 `Game` 排序组。九层精灵均使用 `SpriteHitFlash` 材质。`Naifen` 引用可掉落的后侧拳头和同一根对象上的二维刚体、触发框与 Animator。`Assets/Animations/naifen` 中的控制器使用 `Attacking` 和 `Dead` 参数，疾走、捶击与倒地只改变身体部件的 Transform。 |
| [naijiangSigma.prefab](Assets/Prefabs/naijiangSigma.prefab) | 使用 `Zombie` 标签、`Enemy` 层、冻结 Y 与旋转的二维刚体及 `Game` 排序组。身体触发框以行心为中心，立绘可以越过上方草坪，命中仍按所在行结算。躯干、双腿及两张下砸帧共用 `SpriteHitFlash`，`Assets/Animations/naijiangSigma` 中的 `Walk` 以髋部为支点交替抬腿和承重，靠 `WalkRate` 调整步频。`Smash`、`Fall` 进入时恢复双腿的基础比例，再播放下砸或倒地。 |

### 草坪排序和碰撞层

- `Background` 绘制草坪背景。植物和僵尸同在 `Game` 排序层，外部顺序均为 0，由 Graphics 设置中的 Y 轴透明排序决定前后。包含多张精灵的植物使用 `Sorting Group`，组内顺序由各自的 Sprite Renderer 控制。
- 发射物和命中特效绘制在草坪角色前，奶康腕上的飞镖随 `Body` 渲染。阳光使用 `Foreground`，卡牌和计数使用屏幕叠加 Canvas。
- 草坪格、阳光、植物、僵尸和发射物分别使用 `LawnCell`、`Pickup`、`Plant`、`Enemy` 和 `Projectile` Layer。Physics 2D 碰撞矩阵允许 `Enemy` 与 `Plant`、`Projectile` 产生接触。点击仍由独立的 2D 位置查询处理。
