# 项目变更日志

## 2026-12-03

- 新增 `README.md`，写清可游玩版本的下载与运行方式（Windows 64 位构建包作为 `v1.0` Release 附件提供，不打进仓库）、操作说明、已实现内容、Unity 工程打开步骤和素材版权声明。原先清空的 Gitee 模板内容不再保留。
  未涉及代码与场景改动，无需 Unity 编译或 Play Mode 验证；已确认 README 中的 Release 链接与构建包文件名和实际上传一致。

- 修复奶僵长时间啃食时语音只播一次的问题。`Naijiang.cs` 通过 `AudioManager.cs` 为每只奶僵创建独立循环音源，跟随音效音量和游戏暂停状态，离开目标、目标消失、倒地或停用时停播。同步更新 `SCRIPT_GUIDE.md`。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡种下奶蛋，实测普通、路障、铁桶奶僵的语音播放进度均跨过完整音轨并继续循环。检查了暂停续播、音量同步、原有扣血间隔、击杀单只奶僵和铲除目标后的停播，以及种植扣费、占格、冷却、阳光不足和重复收光。该轮验证期间 Console 无警告或错误，未运行 Windows 独立构建。

- `GameManager.cs` 在失败结算时同时播放原有 `losemusic.ogg` 和两段捧腹大笑语音。`Config.cs` 登记新增的 `捧腹大笑(1).mp3`，并复用已有的 `捧腹大笑大叔.mp3`。两段笑声各以一半音效音量混入。
  Unity 编译通过。在 `GameScene` Play Mode 经选卡开战后让奶僵碰到房屋触发器，确认原背景音乐停止、三段音频加载且音效源开始播放，重复触发不重播。另直接触发胜利结算，确认只启动胜利音乐，并回归种植、占格、取消手持、卡牌冷却、阳光不足和重复收光。最后两次结算验证中 Console 无警告或错误。未人工试听混音或运行 Windows 独立构建。

- `MenuScene` 的画布随分辨率缩放，背景拉伸铺满窗口，欢迎牌和菜单按钮随背景对齐。Unity Play Mode 从开场进入菜单，在 1920×1080、2560×1440 和 16:10 Game View 检查背景覆盖与按钮命中，验证更改用户弹窗打开和取消，以及冒险动画、音轨和关卡选卡跳转。最终 Console 无警告或错误。本次只验证编辑器，未重新打包。

- 按原版典型地面步速校准普通、路障和铁桶奶僵。`naijiang.prefab` 的移速从 0.287 降到 0.218 世界单位／秒，`naijiang.controller` 的走路和断手走路倍率调为 0.76。`Naijiang.cs` 将刚体移动放到固定物理步，并同步 `GAME_BALANCE.md` 和 `SCRIPT_GUIDE.md`。
  Unity 编译通过。`GameScene` Play Mode 中三种奶僵在模拟 30 和 120 帧下均实测 0.218 世界单位／秒，走过 1.35 世界单位约需 6.19 秒。复测碰到奶蛋时停步、每次啃食 100 点、移除植物后继续走、受击高亮、断手步态及倒地回收。截图时界面已切到菜单，未取得行走画面。Console 在菜单切换后记录了重复 EventSystem 警告。未运行 Windows 独立构建。

- 奶蛋受致命伤时释放原格并孵出奶鸡，蛋壳碎片散开淡出。新增 `Naiji.cs`、`naiji.prefab` 和破壳、行走、啄击动画。奶鸡沿本行向右走，标签为 `Plant`，接触僵尸时停下互相攻击，整张立绘从画面右边离开后回收。生命 640 点，移速 0.287 世界单位／秒，啄击每秒一次、每次 100 点。更新 `SCRIPT_GUIDE.md` 和 `GAME_BALANCE.md`。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡种下奶蛋，经路障奶僵啃食触发破壳，核对单次孵化、铲除释放原格、移动速度、啄击命中帧和间隔、反咬、受击高亮淡出、击杀后继续走、死亡及右缘回收。另测普通、铁桶、Naifen、Sigma 和空行，回归占格、换卡取消、冷却、阳光不足和重复收光。检查了游戏相机的破壳和啄击画面，最终 Play Mode Console 无警告或错误。未运行 Windows 独立构建。

- 将 `GameScene` 的顶部卡栏移入主相机渲染的 `CardListCanvas`，绘制顺序位于草坪背景和角色之间。`SeedChooserUI.cs` 和 `SunManager.cs` 通过屏幕坐标对齐飞卡与收光终点。
  Unity 编译通过。在 Play Mode 用游戏相机验证向日葵和 Sigma 与卡栏重叠时绘制在前，并检查选卡飞入和退回、卡槽点击与切换、成功种植和占格拦截、冷却、阳光不足、重复收光及铲子拿起和归还。Console 无警告或错误，未运行 Windows 独立构建。

- 将 `GameScene` 的初始阳光由 600 调为 100 点，同步 `GAME_BALANCE.md`。Play Mode 验证了选卡和实战开场的 100 点余额及界面显示、种下豌豆射手后扣到 0、余额不足时拒绝种植、同一颗阳光只到账 25 点。未运行 Windows 独立构建。

- 将 `ZombieManager` 和 `GameScene` 改为 10 波、70 只正式僵尸。第 5、10 波各有 7.5 秒的大波预警，分别出 10、17 只。奶粉自第 5 波起共 9 只，Sigma 在第 8～10 波各 1 只。波间按倒计时或本波剩余生命推进，加入关卡进度、两面旗和最终波提示。通过 `Config` 接上波次、选卡和种植、铲子、阳光、豌豆、啃食、奶粉捶击及守线黄狗音效，补入 `splat.ogg` 和 `gargantuar_thump.ogg`。分波名额见 `GAME_BALANCE.md`。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡开始，以加速和测试伤害跑完十波，核对 70／9／3、首波 18 秒、倒计时出怪、当前波血量催波、两次预警、最终波画面和胜利。另检查了空格种植、占用格、手持切换取消、冷却、阳光不足、重复收光、铲除、豌豆命中本体和头盔、啃食、奶粉捶击、黄狗触发、暂停及进屋失败。音效验证了触发和片段加载，未人工试听整局，未运行 Windows 独立构建。

- 将 `naifen.prefab` 的奶粉生命调为 640，单次捶击伤害调为 300。按现有半血规则，剩余生命低于 320 时掉落后侧拳头。同步 `GAME_BALANCE.md`。
  在 `GameScene` Play Mode 经出怪管理器生成奶粉，验证走路、连续三拳的伤害与间隔、植物死亡后释放格子及继续行走。用豌豆实测扣血和各层受击高亮，检查 320／319 断手边界、高亮淡出、倒地关闭碰撞和回收，并通过游戏相机查看捶击。Console 无警告或错误，未运行 Windows 独立构建。

- 将奶康设为 200 阳光、900 生命，更新 `GameScene` 卡槽、彩／灰卡面、`naikang.prefab` 和 `GAME_BALANCE.md`。`Naikang.cs` 中长棍改为 90 点，霰弹每轮对每个命中的目标结算 270 点，激光改为 135 点，步枪改为 50 点。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡进入战斗，验证 199 阳光时无法种植、200 阳光时成功种植并扣费、手持换卡与取消、占格、7.5 秒冷却、同一颗阳光只入账一次。实测四种武器命中扣血、两次啃食及受击高亮淡出，并查看游戏画面中的 200 阳光卡面。验证结束时 Console 无警告或错误，未运行 Windows 独立构建。

- 给奶鼠加入 `奶鼠奶鼠.mp3`，与原有的 `奶鼠歌.mp3` 一起登记在 `Config.cs`。`HandManager.cs` 在奶鼠种植成功后等概率播放其中一段。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡进入战斗，16 次成功种植均启动一段语音，原语音 7 次，新语音 9 次。检查了手持切换和取消、成功扣费、占格及阳光不足时无语音、冷却拦截和重复收光。Console 无警告或错误，未运行 Windows 独立构建。

- 按《植物大战僵尸》一代调整向日葵、豌豆射手、奶象、奶鼠、普通／路障／铁桶奶僵和守线黄狗的既有数值。更新 `GameScene` 的奶象和奶鼠卡价、奶象卡槽冷却及四张彩／灰卡面。相关植物和僵尸预制体、投射物、装填和移速配置见 `GAME_BALANCE.md`。
  Unity 编译通过。进入 `GameScene` Play Mode 查看选卡和实战画面，检查扣费、手持切换与取消、占格、余额不足、重复收光、奶象 50 秒冷却、两种投射物伤害和出手间隔、奶象两段装填计时与九格内外的伤害、奶僵啃食和断手阈值、黄狗移速和清除铁桶。Console 在截图时记录了 Unity MCP 截图工具的 PlayerLoop 异常，未发现项目脚本异常。未运行 Windows 独立构建。

- 将奶蛋设为 4000 生命、50 阳光和 25 秒冷却。新增 `Naiegg.cs`，让 `naiegg.controller` 在生命低于 2666、1333 时切到轻度、重度破损待机，分别播放慢摇和短颤循环。使用奶蛋破损示意图制作精灵，更新了 `naiegg.prefab` 和 `GameScene` 的奶蛋卡槽。
  在 `GameScene` Play Mode 验证了选卡、手持切换与取消、空格种植扣费、占格、阳光不足、重复收光及 25 秒冷却恢复。实测普通奶僵啃食、四个破损边界点、受击高亮和淡出、两档待机循环、致死和铲除后的格子释放，并检查了游戏相机画面。Console 无警告或错误，未运行 Windows 独立构建。

- 给奶象接入用户提供的 `大象叫.mp3`。`Naielephant.cs` 在双格种植成功和每枚汉堡装好时各通过 `AudioManager` 播放一次，路径登记在 `Config.cs`。
  Unity 编译通过。在 `GameScene` Play Mode 从选卡进入战斗，验证落地、首次装填和发射后再次装填均启动音效，等候瞄准期间不重复播放。检查了预览、切卡、取消、占格、最右列、阳光不足时的静音，以及双格占用、扣费、冷却和重复收光。Console 无警告或错误，未运行 Windows 独立构建。

- 将 `GameScene` 顶部木框调整为七个卡位，选卡和战斗共用的卡面与候选卡同为 90 × 126 画布单位，重新对齐阳光数字和铲子底座。`SeedChooserUI` 将八张候选卡的可选上限提高到七张。
  在 Play Mode 查看选卡和战斗画面，验证七张卡等宽、退卡补位、第八张受限、确认后卡槽解锁、第七张种植扣费及冷却恢复。检查了手持切换、占格、阳光不足、重复收光和铲子点击。复验时 Console 无警告或错误，未运行 Windows 独立构建。

- 在 `GameScene` 加入可选、可种植的植物盲盒（25 阳光、15 秒冷却）。使用提供的立绘和两段语音，种下随机播一句，1 秒后盒盖与盒身弹开。在原格等概率生成六种单格植物或五种敌人之一，排除奶象和盲盒自身，开出的僵尸参与清场判定。主要涉及 `PlantBlindBox.cs`、`PlantBlindBox.prefab`、`ZombieManager.cs`、卡面和种植语音资源。
  在 `GameScene` Play Mode 核查候选卡点击、飞入和退回、六张上限、扣费、冷却、占格、阳光不足、重复收光、手持切换、实际游戏画面的立绘与破盒、暂停、受击、铲除与回收。逐一实例化 11 种结果并检查两段语音。实测开出的僵尸能被豌豆射手命中、进屋可判负，三波仍为 35 只，最后一个盲盒与其僵尸回收前暂缓判胜。相关验证通过，未运行 Windows 独立构建。

- 在 `GameScene` 的选卡镜头右侧加入普通、路障、铁桶奶僵、Naifen 和 Sigma 的展示。`Assets/Animations/SeedChooserZombies` 内三套专用待机循环让脚底固定，只带动上身或手臂，路障和铁桶跟随身体。`GameManager` 在镜头开始右移时打开展示并错开动作起点，回到草坪后收起。
  在 `GameScene` 的 Play Mode 查看游戏相机画面，并采样完整循环，确认五只僵尸的上身在动、脚底变换保持固定。另检查了 4:3 相机边界、空阵容确认、正常选卡与回镜、正式波次出怪、种植、占用格、手持切换、卡牌冷却、阳光不足及重复收光。Console 无警告或错误，未运行 Windows 独立构建。

- 调整 `MenuScene` 的冒险出土动画。角色约在 0.72 秒出土站定，到音轨约 1.60 秒的重拍才张嘴大笑，后续笑姿按重拍换帧。冒险按钮通过 `SceneNavigationButton` 按 `AudioManager` 的实际采样进度驱动 `AdventureBellyLaugh.anim`，音轨单次播完再进入关卡。
  Play Mode 点击冒险按钮，检查了静止阶段和音轨重拍后的渲染帧、场景跳转、关卡音乐循环，以及播放器缺失时的动画回退。Console 无警告或错误，未运行 Windows 独立构建。

- 重做 `naijiangSigma` 行走动画。按髋部支点交替抬脚、落脚和移重心，支撑时把脚掌维持在地面。`NaijiangSigma.cs` 按出生移速设置 `WalkRate`，仅调节 `Walk` 的步频；下砸及倒地进入时恢复双腿比例。涉及 `Assets/Animations/naijiangSigma` 和 `SCRIPT_GUIDE.md`。
  以 Unity 采样 381 个姿势核对脚底、支撑脚滑动与循环衔接，并查看主场景游戏相机画面。同版本工程副本的 Play Mode 通过了五路出生、步频与位移、停步下砸、继续行走、受击高亮以及倒地回收。未运行 Windows 独立构建。

## 2026-12-02

- 新增巨型敌人 `naijiangSigma`。使用用户立绘分层制作步态，补充举拳、下砸和倒地动画，3000 点生命、无护甲，一拳砸毁同路植物，半血不投掷小奶僵。`GameScene` 由 `ZombieManager` 在第三波第 35 个位置生成 Sigma。现有植物攻击与守线黄狗共用受伤接口。主要文件为 `Assets/Prefabs/naijiangSigma.prefab`、`Assets/Animations/naijiangSigma`、`Assets/Images/Zombies/naijiangSigma`、`Assets/Scripts/Zombies/NaijiangSigma.cs` 与 `Assets/Scenes/GameScene.unity`。
  Play Mode 验证了选卡、种植、冷却、阳光不足和重复收光，从三波正常出怪确认 Sigma 的出场顺序。实测五路脚底、豌豆、步枪、奶酪、汉堡、奶窝瓜、双格植物释放、受击淡出与半血行为，并确认黄狗能清除 Sigma、Sigma 完全越过草坪后触发失败，且最后一只倒地回收后才判胜。检查了游戏相机中的走路与落拳画面。未运行 Windows 独立构建。

- 将 `GameScene` 的胜利角色换成用户提供的黄色角色。去除原图白底后导入 `Assets/Images/UI/VictoryCharacter.png`，按原比例显示。Play Mode 加速跑完三波并清除 35 只僵尸，确认胜利界面显示新贴图，Console 无警告或错误。未运行独立构建。

- 在 `GameScene` 接入胜负结算。胜利界面使用项目内双头向日葵、阳光和中文标题，失败界面沿用原有标语和放大动画，两者共用遮罩、石板按钮及各自的结算音效。`ZombieManager` 追踪正式三波生成的僵尸，`GameManager` 在清场或僵尸进屋时锁定首次结果，`PauseMenu` 提供重开和返回菜单，`Sun` 在销毁时清理移动动画。
  Play Mode 加速生成 35 只僵尸并通过伤害接口清场，确认最后一只存活时不判胜、回收后才判胜；另一次将波次僵尸送入房屋触发器，确认失败动画在时间冻结后正常播完。已检查两个结算画面、暂停拦截、重开与返回菜单、种植和重复收集阳光。修复切场景时的 DOTween 警告后，带三种进行中的阳光动画返回菜单，Console 无警告或错误。未运行独立构建。

- 在 `MenuScene` 的“冒险模式”按钮上绑定 `AdventureBellyLaugh.anim`，用同名六帧透明图集表现角色破土、探身、双手捧腹大笑。动画与原有约 4.65 秒的开场音乐同步播放。Play Mode 通过 UI 射线命中并点击按钮，确认点击前角色隐藏、点击后动画换帧、按钮禁用，并正常进入 `GameScene`。已检查游戏画面，Console 无警告或错误。未运行独立构建。

- 接上“好，准备，开始”的语音：`PrepareUI.Show()` 里新增 `PlayReadySound()`，播放
  `Config.ReadySound`（`Assets/Resources/Audio/Sound/readysetplant.ogg`，5.26 秒）。Play Mode 验证：
  调用 `Show()` 后音效源立即播放该片段，Console 无报错。

- 奶康激光语音的概率从 50% 调到 25%：`Naikang.PlayLaserVoice()` 的判定改为 `Random.value < 0.25f`，
  `SCRIPT_GUIDE.md` 同步改说法。Play Mode 抽样 24 次、发声 5 次（约 21%），与四分之一相符，Console 无报错。

- 新增奶康的激光语音：`手头端把狙.mp3`（2.48 秒）复制到 `Assets/Resources/Audio/Voice/手头端把狙.mp3`，
  `Config.cs` 新增 `NaikangLaserVoiceSound`，`Naikang.cs` 在 `Release()` 的 `Weapon.Laser` 分支调用
  `PlayLaserVoice()`，用 `Random.value < 0.5f` 控制一半概率播放。验证：14/16 次抽样里 8 次发声（50%），
  再用真实战斗流程把奶康与僵尸放在第 7–8 格距，`nextAttackTime[Laser]` 有记录证明激光确实出手并经过该分支，
  Console 无报错。

- 奶鼠（nairat）登场语音换成新素材 `奶鼠歌(1).mp3`（3.47 秒），直接覆盖
  `Assets/Resources/Audio/Voice/奶鼠歌.mp3`，`Config.NairatVoiceSound` 与 `HandManager` 的调用不变。
  Play Mode 验证：触发后音效开始播放，约 3.5 秒后结束，Console 无报错。

- 新增奶僵啃食语音：`捧腹大笑大叔.mp3`（10.21 秒）复制到 `Assets/Resources/Audio/Voice/捧腹大笑大叔.mp3`，
  `Config.cs` 新增 `ChewingVoiceSound`，`Naijiang.cs` 的 `OnTriggerEnter2D()` 开始啃食时调用
  `PlayChewingVoice()` 播一次。普通、路障、铁桶三种奶僵共用 `Naijiang.cs`，因此都会触发；naifen 走
  `Naifen.cs`，不播放。Play Mode 验证：把奶僵放到向日葵旁，进入 `Eat` 状态的同时音效源开始播放，
  Console 无报错。

- 新增 naiSquash 的种植语音：`嘎嘎滴.mp3`（2.40 秒）复制到 `Assets/Resources/Audio/Voice/嘎嘎滴.mp3`，
  `Config.cs` 新增 `NaiSquashVoiceSound`，`HandManager.PlayPlantVoice()` 增加 `PlantType.naiSquash`
  分支。Play Mode 验证：种下 naiSquash 时语音播放并播完，其余未登记植物不发声，Console 无报错。

- 草坪战斗背景音乐换成 `pvz苦行山`：源文件 `C:\Users\me\Desktop\pvz素材\voice\pvz苦行山.mp3`
  其实是带 H.264 画面的 MP4 容器，Unity 的音频导入器认不出来，先用 ffmpeg 抽出音轨转成真正的
  MP3（192 kbps、44.1 kHz、53.68 秒）再放进 `Assets/Resources/Audio/Music/pvz苦行山.mp3`；
  `Config.cs` 的 `BattleMusic` 改为 `Audio/Music/pvz苦行山`。Play Mode 验证：选卡确认、准备阶段
  结束后背景音乐切换为该曲并循环播放，Console 无报错。
- Naikang 的三句种植语音里，`nice` 换成新素材 `nice(1).mp3`（2.74 秒），直接覆盖
  `Assets/Resources/Audio/Voice/nice.mp3`，`Config.cs` 与 `HandManager` 的调用不变。验证：
  `Resources.Load("Audio/Voice/nice")` 返回 2.74 秒的片段，Play Mode 里 `PlaySFX` 能正常播放。
- 新增 naiegg 的种植语音：`安迪.mp3`（1.18 秒）复制到 `Assets/Resources/Audio/Voice/安迪.mp3`，
  `Config.cs` 新增 `NaieggVoiceSound`，`HandManager.PlayPlantVoice()` 改成按 `PlantType` 分支
  （`GlassesRifle` 随机三句、`naiegg` 播固定一句）。Play Mode 验证：naiegg 触发时音效正常播放，
  3 秒后播完；向日葵不发声；Console 无报错。
- 新增 nairat 的种植语音：`奶鼠歌.mp3`（5.30 秒）复制到 `Assets/Resources/Audio/Voice/奶鼠歌.mp3`，
  `Config.cs` 新增 `NairatVoiceSound`，`HandManager.PlayPlantVoice()` 增加 `PlantType.nairat` 分支。
  Play Mode 验证：触发后音效播放并在约 5.3 秒后结束，其他植物不发声，Console 无报错。
- 暂停时停止背景音乐：`AudioManager` 新增 `PauseBGM()` / `ResumeBGM()` 和 `pausedByPause` 标记，
  `PauseMenu.OpenPause()` 暂停音乐、`ClosePause()` 从原进度恢复。Play Mode 验证：暂停时
  `bgmSource.isPlaying=false`，暂停 3 秒后播放进度仍停在 20.91 秒，关闭暂停后从 20.91 秒继续，
  Console 无报错。
- 战斗背景音乐换成新版本 `pvz苦行山(1).mp3`（标准 MP3、50.91 秒），覆盖
  `Assets/Resources/Audio/Music/pvz苦行山.mp3`，`Config.BattleMusic` 与文件名不变。验证：
  `Resources.Load` 返回 50.91 秒的片段，Play Mode 里 `PlayBGM` 正常播放该曲。

- Naikang 种到草坪时随机播放一句语音：新增 `Assets/Resources/Audio/Voice/` 下的 `letgo.mp3`、
  `nice.mp3`、`面善.mp3`（来自桌面 `pvz素材/voice`），`Config.cs` 新增 `NaikangVoiceSounds` 数组，
  `HandManager.OnCellClick()` 种植成功后在 `PlayPlantVoice()` 里按 `PlantType.GlassesRifle` 判断并用
  `Random.Range` 取一条交给 `AudioManager.PlaySFX()`。Play Mode 验证：在 `GameScene` 选卡并种下
  Naikang（阳光 1100 → 1000），音效源开始播放；连续调用 12 次能覆盖到三句语音，选向日葵时不发声，
  Console 无报错。语音音量受暂停菜单的“音效”滑条控制。

- 进入 `GameScene` 后先停留 2 秒再右移镜头：`GameManager.Start()` 改为启动 `PlayOpening()` 协程，
  `WaitForSeconds(2f)` 之后才执行原来的 `DOMoveX(5f, 1f)` 与 `ShowSeedChooser()`。
- 重新开始后选卡音乐从头播放：`PauseMenu.RestartLevel()` 在 `SceneManager.LoadScene()` 之前调用
  `AudioManager.PlayBGM(Config.ChosenMusic, true)`，绕开“同一首不重播”的跳过逻辑。Play Mode 实测：
  重载前 `bgm3` 已播到 19.07 秒，重载后从 0 秒重新播放（加载 3.29 秒时读到的曲目进度也是 3.29 秒），
  镜头同样先停 2 秒再右移，选卡面板正常打开，Console 无报错。

- 回退“可携带植物上限提高到九张”的改动：`SeedChooserUI.cs` 的 `MaxSlots` 恢复为 `6`，`GameScene`
  的 `CardListBg` 恢复为 `ChooserBackgroundSixSlots`（414x87，位置 (254.58, -53.36)），七张卡恢复
  到原卡槽位置，删除上一版临时拼接的 `Assets/Images/UI/ChooserBackgroundNineSlots.png`，并撤回
  `SCRIPT_GUIDE.md` 中“九张”“卡栏按九个卡槽排布”的说明。该功能不再保留，未做 Play Mode 复验。

- 新增 `GameScene` 暂停菜单：按 ESC 或点右上角“菜单”按钮打开墓板面板并冻结时间，面板提供音乐 / 音效
  音量滑条（写入 `PlayerPrefs`，即时改 `AudioManager` 的 `BgmVolume`、`SfxVolume`）、全屏勾选框
   （改写 `Screen.fullScreenMode` 并记住选择）、重新开始与主菜单按钮（各自带确认框）、底部“回到游戏”
  石板。新增 `Assets/Scripts/UI/PauseMenu.cs`，`AudioManager` 增加音量属性与持久化，`HandManager`
  在暂停时跳过草坪输入，`GameScene` 的 `Canvas` 下配置 `PauseButton`、`PauseController`、`PausePanel`。
  界面素材取自 `Assets/Images/UI`（`option_dialog`、`button`、`btn_dialog_back`、`options_slider*`、
  `options_checkbox*`、`dialog_*`），字体沿用 `NotoSerifSC-Bold SDF` 与 `SeedChooser Start Label` 材质。
  Play Mode 验证：ESC 开/关面板、确认框内 ESC 只关确认框、音量滑条写入存档、重开确认重载 `GameScene`
  （对象实体 ID 变化）、离开确认加载 `MenuScene`、松开暂停后 `timeScale` 复位，Console 无报错。
  编辑器内 `Screen.fullScreenMode` 保持 `Windowed`，全屏切换未能在编辑器中实测，需在构建包中复验。

- 修正开场音乐重复播放：`SceneNavigationButton.PlayMusicThenLoad()` 在曲目播完、加载 `GameScene`
  之前调用 `AudioManager.StopBGM()`，避免循环的背景音源在场景加载窗口里从头再播一遍。Play Mode
  实测开场音乐 `菜单开始音乐` 只完整播放一次（时间进度连续，无回跳），随后 `GameScene` 直接从
  选卡音乐开始，Console 无报错。涉及 `Assets/Scripts/UI/SceneNavigationButton.cs`。

- 接通菜单到战斗的音乐流程：进入 `GameScene` 播放 `bgm3` 选卡音乐，准备提示结束、正式开局时
  由 `GameManager.OnPrepareUIComplete()` 切到 `bgm1` 战斗音乐；`MenuScene` 的冒险按钮勾选
  `playMusicBeforeLoad`，点击后先播放 4.65 秒的 `菜单开始音乐`，曲目结束后才加载 `GameScene`。
  Play Mode 实测菜单音乐 → 开场音乐 → 选卡音乐 → 战斗音乐依次切换，Console 无报错。

- 接通场景背景音乐：音频目录整体移至 `Assets/Resources/Audio`（GUID 不变），`Config.cs` 改为
  登记 `Resources` 相对路径并新增 `MusicForScene()`，`AudioManager.cs` 重写为常驻单例，运行时
  自建 2D 音源、按路径加载并缓存、随场景切换播放或停止音乐；`StartScene`、`MenuScene`、
  `GameScene` 各新增独立的 `AudioManager` 对象，并从 `GameScene` 的 `Manager` 上移除旧组件。
  Play Mode 验证：转场后音乐持续、全程只有一个实例，Console 无报错。其余音效尚未接入。

- 核对并整理 Git 忽略规则：`.gitignore` 确认 `Library/`、`Temp/`、`Logs/`、`obj/`、
  `UserSettings/` 和自动生成的 `*.csproj`/`*.sln` 均生效且未误伤 `.cs`/`.unity`/`.prefab`/`.meta`；
  补充 Rider 的 `.idea/`、系统杂项（`.DS_Store`、`Thumbs.db`、`desktop.ini`）和工具截图目录
  `/[Cc]aptures/`。DOTween（`Assets/Plugins/Demigiant`）与嵌入式包
  `Packages/com.coplaydev.unity-mcp` 按入库处理，并修正 `AGENTS.md` 中「Demigiant 被 `.gitignore`
  忽略」的过时描述。仅用 `git check-ignore` 和 `git status --ignored` 做静态核验，未改代码、未进 Play Mode。

- 为 `StartScene/StartButton` 增加原木牌轮廓的暖色高亮精灵 `Assets/Images/UI/StartButtonHighlight.png`，通过 Button 的 Color Tint 在鼠标悬停时淡入、移出时淡出。Play Mode 确认普通状态 Alpha 为 0、悬停状态 Alpha 为 1，已触发移出事件，但测试结束前未捕获移出后状态；未重新测试场景跳转。

- 将 `菜单开始音乐.mp3` 导入现有背景音乐目录 `Assets/Audio/Music`。已核对源文件与项目副本的 SHA-256 一致，Unity 已识别为 `AudioClip`。未进行场景播放测试。

- 连通 `StartScene → MenuScene → GameScene`，新增 `SceneNavigationButton.cs`，开始图上的透明按钮随画面布局对齐，冒险按钮使用现有双帧素材实现悬停切换，并调整构建场景顺序。Unity Play Mode 从 StartScene 实际执行 UI 射线检测和点击进入 MenuScene，验证冒险悬停、移出恢复及点击进入 GameScene，GameManager 存在且 Console 无错误。未重复测试 GameScene 种植战斗流程。

- 在 `MenuScene` 中使用项目木牌和石碑 UI 素材实现玩家名字显示、更改用户悬停切图与编辑弹窗，新增 `Assets/Scripts/UI/PlayerNameUI.cs` 通过 PlayerPrefs 持久保存。Unity 编译无误；MenuScene Play Mode 验证了初始读取、悬停及移出、打开弹窗、空白拒绝、保存、取消、再次打开八类行为，测试后恢复原存档。游戏画面截图未能捕获 UI，未测试 GameScene 玩法。

- 导入“读本”石碑按钮 `Assets/Images/UI/gunmu_plaque.png`，设置为单张透明 Sprite，禁用压缩和 Mip Map。Unity 已确认尺寸 313×131，存在 Alpha 通道；仅导入资源，未改动场景。

- 将 `Naiwu_TitleScreen.png` 导入 `Assets/Images/Background`，在 `StartScene` 的 `Canvas/Image` 等比显示。Unity 已确认单张 Sprite 为 800×600，场景保存成功；未运行 Play Mode 或验证菜单跳转。

- 导出独立开始界面成图 `Naiwu_TitleScreen.png` 到项目根目录，已核对文件哈希并解码为 800×600 PNG。未修改场景，未运行 Play Mode。

- 新增奶窝瓜 `naiSquash`：导入用户的待机及生气 PNG，使用脚底支点、双精灵淡入和压缩/拉伸实现待机、发怒蓄力、跳砸与压扁淡出；同路前 1.5 格、后 0.5 格触发，单次同路一格宽范围造成 1800 伤害，结算后释放格子。配置生命 300、费用 50、冷却 30 秒及原窝瓜提示音。涉及 `NaiSquash.cs`、`naiSquash.prefab`、`Assets/Images/Plants/naiSquash`、两张卡面及 `GameScene`；注册为第七种候选植物，顶部保持六槽上限，同步脚本说明与数值表。
- Unity 编译通过；在 `GameScene` Play Mode 实测候选按钮选入、六槽满后拒绝第七张、退卡补位后再次选入、确认、手持预览、扣除 50 阳光、冷却遮罩及冷却后重种。验证占用格拒绝、不重复扣费、重复选卡取消、阳光不足及冷却拒绝；同路前方铁桶、路障、Naifen 同时倒地，范围外和异路不受伤，身后普通奶僵亦触发并倒地，格子释放和角色销毁均通过。用游戏相机核对待机与生气立绘，随后将攻击渲染顺序提前至发怒时。最终编译未见游戏脚本错误；有一次 MCP 连接警告，单次阳光入账测试因同时发生余额变化未能独立确认（收集逻辑未改动），未执行独立构建。

- 修正 `CardListUI` 放大后的战斗终点，将水平锚点 X 调到 813.72，使木框左边缘回到原战斗位置。同步 `SCRIPT_GUIDE.md`。
- Unity 编译通过。`GameScene` Play Mode 通过实际向日葵候选按钮和开始按钮验证水平移动，终点为 (813.72, -81)，木框左边缘为 358.78，准备提示结束后入选卡正常解锁。Console 无错误，未执行独立构建。

- 接通 `GameScene` 的六张战前候选卡。镜头到草坪右侧后显示候选区和空卡栏，按点击顺序飞入顶部，点顶部彩卡退回并补位。一至六张均可开战，空阵容或飞行中无法确认。确认后卡栏沿 X 轴滑到战斗位置，镜头回草坪播放准备提示，结束时只解锁入选卡并启动产光与出怪。涉及 `SeedChooserUI`、`GameManager`、`CardListUI`、`Card` 和场景绑定，同步脚本说明。
- Unity 编译通过。`GameScene` 的三轮 Play Mode 共通过 193 项断言，覆盖单张、三张、六张、退回空阵容、重复输入、并行飞卡、退卡补位、镜头和卡栏时序、六种植物经战斗卡按钮与草坪点击种植、占用格、阳光不足、手持切换、冷却和阳光单次入账。中途一次编辑器热重载中断检查，重新进入后通过；最终 Console 无错误或警告。未执行独立构建。

- `CardListUI` 的开场动画改用 `DOAnchorPosX`，从场景配置位置水平滑至 X = 668.31，动画完成后解锁卡槽。同步 `SCRIPT_GUIDE.md`。
- Unity 编译通过，Console 无错误。`GameScene` Play Mode 的正常开场结束后，实测卡栏位于 (668.31, -81)，六张卡都已解锁。未执行独立构建。

- 调整 `GameScene` 选卡标题「请选择植物」，沿用 Noto Serif SC Bold 和按钮的深棕描边材质，设为 42 点、字距 5、暖金色并居中。Unity Game 视图确认标题完整显示在六张候选卡上方，Console 无错误。未执行 Play Mode 或独立构建。

- 在 `GameScene` 的候选网格第一排摆入向日葵、豌豆射手、奶蛋、Naikang、奶鼠和奶象，复用战斗栏的彩卡。六张卡均有独立 Button，点击事件暂未绑定。
- 在 Unity Game 视图核对六张卡和同排末尾两个空槽；核对各卡排序、尺寸、射线和 Button 的 Target Graphic，Console 无错误。未执行 Play Mode 或独立构建。

- 参照录像转为 SDR 后的暖色观感，在 `GameScene` 的选卡背板、空槽和开始按钮上使用 `SeedChooserPalette` UI 材质，统一为橙棕和琥珀色。开始按钮文字改为暖金色，沿用纹理透明度和亮暗边缘。
- Unity 导入并编译 UI 着色器，在 Game 视图核对背板、空槽和按钮的色彩层次。确认场景只在三张选卡 Image 上使用该材质，空槽不接收点击，Console 无错误。未执行 Play Mode 或独立构建。

- 在 `GameScene` 的候选选卡网格后添加一层 `CandidateSlotBackground`。一张透明 Sprite 显示八列五行暖棕空槽，左上暗边、右下亮边，与现有卡片格尺寸和间距对齐，关闭射线接收。
- 核对 PNG 的 40 个空槽、亮暗边和透明间距，并在 Unity Game 视图确认向日葵覆盖首格、其他空槽清晰可见。场景已保存，Console 无错误。未执行 Play Mode 或独立构建。

- 修复 `GameScene` 中选卡按钮「一起捧腹吧」显示成方框的问题。导入 Noto Serif SC Bold 与 OFL 授权文件，生成动态 TMP 字体及按钮专用描边材质，将按钮文字设为 38 点、暖金色、居中，并把按钮轴心调到下方，让按钮完整显示在面板内。
- 在 Unity Game 视图核对五个字均正常渲染，确认文字和按钮均无裁切，Console 无错误。未执行 Play Mode 或独立构建。

- 将七张 `SeedChooser_*.png` 选卡界面贴图导入 `Assets/Images/UI/SeedChooser`，包括背景、按钮各状态及附加面板。统一设为单张 Sprite，保留原始尺寸和透明通道。
- 逐张核对 PNG 哈希与源文件一致。Unity 成功加载全部七张 Sprite，确认资源各有独立 GUID，Console 无错误或警告。此次为资源导入，未执行 Play Mode 或独立构建。

## 2026-12-01

- 在 `GameScene` 第六个卡槽接入双格奶象 `naielephant.prefab`。奶象生命 300，种植费 100，卡槽冷却 7.5 秒。新增摇尾、踩扁汉堡、卷起和甩鼻出手共 30 帧。种下及出手后经过 20 秒装好一枚，左键点象瞄准、左键点草坪发射、右键退出并保留弹药。复用准星、影子、卡框、价格栏及冷却遮罩。彩卡和灰卡肖像区外与现有百阳光卡逐像素相同。
- `Cell` 和 `Plant` 协同登记、释放相邻两格；`HandManager` 调度种植和瞄准。`BurgerShot` 在精确落点爆开，覆盖中心格及相邻八格，对每只敌人结算 400 点。面包屑冲击圈扩展到三列三行，十二块面包、生菜、肉饼、番茄翻滚散开。同步脚本说明和数值表。
- Unity 编译通过。在主场景 Play Mode 用游戏视图与相机检查卡槽、待机、鼻尖弹药、准星与爆炸。实测游戏窗口右键退出瞄准且不重置装填时间；验证两格占用与重种、最右列和已占格拒绝、切卡取消、冷却、阳光不足、阳光优先及单次入账，僵尸啃食、伤害高亮与淡出。实测中部九格全部命中、范围外两只满血、路障破甲余 70 血、铁桶余 700 甲，冲击圈达到该处九格宽高 4.00 × 4.975 世界单位。角落命中四格，行列外和草坪外目标无伤，奶象发射后死亡不影响飞行物，碎片正常回收。最终 Play Mode Console 无错误或警告。未执行独立构建。

- 在 `GameScene` 五行屋前加入笑脸黄狗，使用透明图集 `LaneGuardDog.png` 的站姿和五帧四足跑姿。由 `LaneGuardDog.cs` 和同名预制体实现每行一次的接敌、奔跑清场和离场回收。
- Unity 编译通过。用游戏相机检查五只黄狗的朝向、位置和大小。在 Play Mode 验证四种现用僵尸倒地、五个奔跑帧切换、离场回收、邻路僵尸存活和其余四只黄狗留守，以及同路再次进屋时判负。复验种植、冷却、占用格、阳光不足与重复收集入账。测试结束时 Console 无错误或警告，未执行独立构建。

- 移除 `GameScene` 的关前选卡 Canvas、`SeedChooserUI` 脚本及其绑定。恢复 `GameManager` 在镜头复位后直接播放准备提示，随后启动产光、僵尸波次和战斗卡槽进场。移除 `CardListUI` 的阵容筛选及排序，恢复场景原有五个卡槽。同步 `SCRIPT_GUIDE.md`。
- Unity 编译通过。在 `GameScene` Play Mode 核对准备提示自动播放、产光和波次自动启动、五张卡槽滑入并解锁，以及卡槽切换和取消、种植扣费、占用格拒绝、冷却与恢复、阳光不足、阳光只入账一次且数字更新。Console 无错误或警告。未执行独立构建。

- 在 `AGENTS.md` 增加答复规则，要求在最终答复中简短概述脚本改动。已核对规则和日志条目，仅修改文档，未运行 Play Mode。

- 在 `GameScene` 中加入关前选卡。镜头复位后打开 `SeedChooserUI`，从五种现有植物中选 1 至 5 张。确认后由 `CardListUI` 按选入顺序排列战斗卡槽，播放准备提示后才开始产光和出怪。同步 `SCRIPT_GUIDE.md`。
- Unity 编译通过。通过 Game 视图及 Play Mode 核对空阵容、重复选择、五张上限、移除补位、单张和三张阵容、开场时序、种植扣费、占用拒绝、冷却恢复、阳光不足和重复收集只入账一次。调整了候选按钮禁用时的键盘焦点交接，最终焦点调整尚未复测。未执行独立构建。

- 修复 `GameScene` 的失败动画。失败图开局保持隐藏，房屋上的 `HouseEntry` 统一接收普通、路障、铁桶奶僵和奶粉的进屋触发，`GameManager` 每局只启动一次 `FailUI_show`。将房屋触发框右缘从世界 X = −5.37 收到 −6.85，按五行草坪最左点和最宽行走帧留出距离，等僵尸完全走出草坪再触发。同步 `SCRIPT_GUIDE.md`。
- Unity 编译通过，`GameScene` Play Mode 的 51 项检查通过。实测五行的现用僵尸预制体和断臂奶僵在身体还有部分留在草坪时不触发，完整离场后播放放大动画并停在末帧。复验重复触发、倒地和非僵尸碰撞、种植、占用格、冷却、阳光不足和重复收集。核对了游戏视图，运行期间 Console 无错误或警告，未执行独立构建。

- 修复豌豆射手和奶鼠在僵尸进草坪前启动攻击的问题。`Plant.cs` 从所在行最右种植格的碰撞轮廓读取草坪右缘，仅将碰撞框中心已进入草坪的同路前方敌人交给 `Peashooter.cs` 和 `Nairat.cs`。奶鼠的投掷、蹲下和逃跑共用这项判定。同步脚本说明及数值记录。
- Unity 编译通过，`GameScene` Play Mode 的 26 项检查通过。覆盖 X = 10 的出怪点、五行草坪边界、碰撞框部分探入和邻路、入场后的发射和投掷、投射物命中扣血、奶鼠蹲下和逃跑、种植扣费、占用格拒绝、冷却恢复、阳光不足和重复收集。运行期间 Console 无错误或警告，未执行独立构建。

- 在 `AGENTS.md` 补充植物和僵尸的开发检查清单，覆盖资源导入、动画、受击高亮、预制体和场景引用、卡槽与出怪入口，以及 `GameScene` 的实际验证。
- 核对了清单所用的脚本、材质和场景入口名称。本次仅更新文档，未运行 Play Mode。

- 将用户提供的「奶僵吃脑子！」黑底标语图转为透明背景，输出 `text_brainz_transparent.png`（1377×1142，RGBA）。按像素最亮通道抠除纯黑底，再按 alpha 还原未预乘的绿色，保留原图的荧光边缘和滴落光晕。
- 验证：读回 PNG 检查 alpha 分布，65.67% 像素全透明、边缘无黑边；在棋盘格与白底上合成预览，字形和光晕完整。未涉及脚本、场景和预制体，未进入 Play Mode。

## 2026-11-30

- 修复 `GameManager` 对卡槽 UI 的错误调用。开场镜头复位后播放 `PrepareUI`，提示结束后由 `GameManager` 启动 `SunManager`、`ZombieManager` 和 `CardListUI`。卡槽在面板滑入后解锁，同一局的僵尸波次只启动一次，阳光收集终点跟随面板上的数字位置。保存 `GameScene` 中已有的五张卡槽绑定和开场布局，并更新 `SCRIPT_GUIDE.md`。
- 验证通过 Unity 编译和 `GameScene` Play Mode 的 27 项检查，覆盖准备提示与卡槽解锁顺序、UI 点击、选卡切换和取消、种植扣费、占用拒绝、冷却恢复、阳光不足、下落阳光与重复收集、三波共 35 只僵尸及重复启动拦截。玩法运行无报错。Console 仍记录已有的 `UnityEditor.Graphs.Edge.WakeUp` 编辑器异常。未执行独立构建。

- 将奶康的伤害、出手间隔、投射物速度、步枪弹和飞镖寿命集中到 `Naikang.cs` 顶部。步枪弹和 `NaikangShot.cs` 直接使用对应常量，沿用当时实际配置，包括步枪 65 点伤害、15 世界单位/秒和飞镖 10 点伤害。同步脚本说明和数值记录。
- 验证：Unity 编译成功，`GameScene` Play Mode 的 44 项检查通过，运行期间零报错。逐项实测五种武器各两次命中的伤害和出手间隔、步枪弹和飞镖的位移速度、霰弹基准速度与弹丸实际速度，复验种植和阳光流程。未执行独立构建。

- 将 `GameScene` 中 `SpawnPointList` 的五个子节点移到草坪右侧世界 X = 10，世界 Y 对准各行格心。`ZombieManager` 生成时按两类预制体的脚底支点校正高度，让普通、路障、铁桶奶僵和 Naifen 与同路植物共用一条地面基准线。同步更新 `SCRIPT_GUIDE.md`。
- 验证通过 Unity 编译和 `GameScene` Play Mode。开局实际出怪并向左入场，逐项检查五路四种僵尸的 20 种组合、空配置、出生画面边界及碰撞框所在行。僵尸行走帧的脚底相对地面基准最大偏差约 0.031 个世界单位。五种植物均通过选卡与世界点击种下，并复验占用格、扣费、冷却与恢复、阳光不足、同颗阳光仅入账一次和界面数字更新。Console 仅保留变更前的 `UnityEditor.Graphs.Edge.WakeUp` 异常。未执行独立构建。

- 修复奶康待机帧两侧肩臂截边，沿用原双手姿势、其他动画帧和图集引用。`Naikang.cs` 将索敌限制在草坪，以同路最近的前方敌人为优先。贴脸距离 0 和距离 1 用长棍，同路前方空出后向草坪内最近的敌人甩镖。同路尚未入场的敌人不会阻塞选靶。`NaikangShot.cs` 允许飞镖在草坪平面内回转命中同路身后目标，同步脚本说明和数值记录。
- 验证：Unity 编译通过。在 `GameScene` Play Mode 通过 28 项检查，实测贴脸长棍 50 点伤害、回转飞镖 25 点伤害、同路敌人进出草坪边界时的优先级、换靶中止蓄力、种植和阳光流程，运行期间零报错。游戏相机复核待机和攻击画面，逐像素核对手势区域与其他图集帧一致。未执行独立构建。

- 补全并注释 [ZombieManager](Assets/Scripts/Manager/ZombieManager.cs)：`spawnPointList` 和 `zombiePrefabList` 使用数组，`Awake()` 注册实例后开始出怪，`SpawnZombie()` 按 5、10、20 只分三波生成，波内每 3 秒一只、波间停 10 秒，`SpawnARandomZombie()` 随机取出生点和僵尸模板后实例化。数组为空、出生点或预制体为空槽时跳过，`SpawnZombie()` 只在生成阶段开波，消除 `spawnState` 未读取的警告。修复 `zombiePrefabList.Length()` 导致的 CS1061 编译错误，并给波次状态、字段和全部函数补中文注释。同步 [脚本说明](SCRIPT_GUIDE.md)。
- 验证：Unity 编译通过，`ZombieManager.cs` 无错误或警告。组件尚未挂到 `GameScene`，未进入 Play Mode，未验证实际出怪数量与间隔。

- 以用户提供的短管枪立绘统一奶康的头脸、发型、眼镜、体型和脚底支点。待机和手持预览直接使用原待机图里的双手姿势，各武器保留原本的持握、出手和收势。将 `naikang.prefab` 的预览精灵及现用的 11 段动画改为引用 [统一姿势图集](Assets/Images/Plants/naikang/Weapons/naikang_unified_poses.png) 内的 21 张姿势，同步脚本说明。
- 验证：核对 48 个精灵关键帧的时间、原动作曲线和武器锚点，比较手部图层与原姿势。逐帧查看图集，并在 `GameScene` 游戏相机下对比待机和五种武器状态。Play Mode 的 53 项检查通过，覆盖统一图集引用、六种状态切换、攻击、种植和阳光流程，运行期间零报错。未执行独立构建。

- 奶粉受击时复用奶僵的高亮强度和 0.25 秒淡出。更新 `Assets/Scripts/Zombies/Naifen.cs`，给 `Assets/Prefabs/naifen.prefab` 的九层精灵应用共用材质，并同步脚本说明。
- 验证：Unity 编译通过。在 `GameScene` Play Mode 通过 21 项检查，包括实际豌豆命中、相机画面加亮、重复受击、断手和倒地时的淡出，以及种植、占用拒绝、冷却、阳光不足和阳光只入账一次。Console 仍有变更前的 `UnityEditor.Graphs.Edge.WakeUp` 异常，本次玩法验证未出现新报错。未执行独立构建。

- 奶康步枪状态改为参考图中的深紫银边短步枪。用用户提供的立绘作为举稳帧，补绘抬枪和收枪共用的过渡帧，新增 `Assets/Images/Plants/naikang/Weapons/naikang_rifle_poses.png`。在 `naikang_aim.anim` 和 `naikang_aim_breath.anim` 替换两张姿势图，沿用原关键帧时间，并在 `naikang.prefab` 校准步枪枪口。
- 验证：核对两段瞄准动画仍为 0.30 秒，原关键帧时序一致。对比 35 个文件的校验值，确认场景、相关脚本、待机、其他武器动画及步枪弹预制体一致。在 `GameScene` Play Mode 通过 54 项检查，实测抬枪、收枪、枪口出弹、同路 30 点伤害及 2 秒射击间隔，同时复验其他武器、种植和阳光流程。运行期间零报错。未执行独立构建。

- 奶康按真实草坪格距优先选同路最近敌人。同路第 1 格挥红金长棍，第 2–3 格发短管霰弹，第 4–6 格使用原步枪，第 7–8 格发金白穿透激光。同路清空时，水平悬浮的飞镖随甩腕飞向最近的异路目标。更新 `Naikang.cs`、`GlassesRifleBullet.cs`、`naikang.prefab` 和控制器，新增 `NaikangShot.cs`、18 张角色关键姿势、8 段动画及两张武器图集。待机和原步枪动画继续使用原素材。同步脚本说明及数值记录。
- 验证：Unity 编译成功。在 `GameScene` Play Mode 通过 50 项检查，覆盖距离 0–8、同路优先、0 格与超界、各武器命中和间隔、霰弹越界回收、激光穿透及护甲、飞镖追踪移动目标与出手前中断、特效回收。用游戏相机核对 8 个关键画面，并复验扣费、占用格、卡牌冷却、阳光不足和阳光仅入账一次。较早一次运行在检查结束后遇到 Editor 自动重编译，并出现卡牌和奶僵的运行态报错。最后一轮临时暂停自动刷新，运行期间零报错，退出后恢复刷新。未执行独立构建。

- 将 `Assets/Scripts/Plants/Nairat.cs` 的逃跑触发范围收窄为奶鼠同路前方。前向射线命中重叠的 `Naifen` 时，按角色根节点位置排除身后的目标，前方被普通僵尸遮挡的 `Naifen` 仍能触发逃跑。同步更新脚本说明及数值记录。
- 验证：Unity 编译成功。在隔离副本的 `GameScene` Play Mode 实测身后分离、身后碰撞框盖住射线起点、邻路均不触发，前方重叠、前方被遮挡均触发。复验投掷蓄力中断、向左逃跑、离格和出界回收，以及种植扣费、占用拒绝、冷却、阳光不足与阳光只入账一次。编辑器启动记录一条 Search 索引异常，玩法无报错。未执行独立构建。

- 直接使用用户提供的向日葵立绘制作 `Assets/Images/Plants/SunFlower` 中实际播放的 18 张待机图，并同步活跃预制体的向日葵彩卡、灰卡。每帧使用 276×280 贴图和 240 PPU，保留原角色世界尺寸、摆动节奏、精灵 GUID 及动画引用。通过当前 Unity 会话重新打开磁盘上的五栏 `GameScene`，替换编辑器内仍显示的旧六栏场景。
- 验证：逐帧核对新贴图有透明边界且脚底对齐。在当前 Unity 会话确认五个卡槽、五栏底图和全部 18 张新图的引用。进入该会话的 Play Mode，实测向日葵种植扣除 50 阳光并进入冷却，在草坪渲染中确认使用用户提供的立绘。未执行独立构建。

- 更新 `CardTemplate.prefab`，使用与草坪立绘一致的新向日葵彩色和灰色卡图，调整亮图、灰图和冷却遮罩，使它们共用卡槽尺寸。同步旧版横向卡面的向日葵配色。`GameScene` 移除重复的向日葵卡槽，剩余五张卡按木框分隔线靠左等距排列，使用保留原框边的五栏底图。阳光数字允许指针穿透，避免覆盖首栏的可点击区域。同步 `SCRIPT_GUIDE.md` 与 `GAME_BALANCE.md`。
- 验证：核对五个卡槽的顺序、位置、间距和精灵引用，按场景尺寸预览卡框，确认两侧边框、阳光区域和五个卡槽边界完整。在隔离项目的 `GameScene` Play Mode 检查卡面与遮罩对齐，实测向日葵种植扣费、占用格拒绝、冷却及恢复、阳光不足、重复收集只入账一次，以及向日葵产光。静态核对阳光数字不接收射线，项目脚本文件的校验值一致。未执行独立构建。

- 奶鼠种下后会检测同路两侧的 `Naifen`。发现目标时中止投掷，依次缩身、转身、蹬地并加速左跑。离格后允许重种，精灵完全越过游戏相机左边缘时销毁。`nairat.prefab` 使用新的八帧逃跑图集，保留参考图的竖起圆耳、绿眼高光、微笑和金黄色笔触。同步更新脚本说明与数值记录。
- 验证：Unity 6.6 编译成功，在隔离副本的 `GameScene` Play Mode 实测待机、蓄力和蹲下切入逃跑，同路遮挡仍能触发，邻路和已倒地目标不触发。逐帧查看八张草坪渲染，确认跑动方向、离格重种和尾巴出画后销毁。也验证了普通敌人仍可触发投掷和蹲下、空格扣费、占用拒绝、冷却、阳光不足和阳光重复点击只入账一次。编辑器记录了一条 Search 索引异常，玩法无报错。未执行独立构建。

- 优化向日葵在用的 18 张待机贴图及彩色、灰色卡面图案。沿用原帧的轮廓、眯眼鼓腮表情和叶片摆动，以暖棕描边、哑光金橙层次和橄榄绿叶片统一手绘质感。产光沿用原动画和贴图引用。
- 验证：逐张核对 20 张 PNG 的尺寸和透明通道，卡面变化仅在向日葵图案内。校验项目脚本、向日葵动画与控制器、预制体及场景的文件内容一致。未完成本轮 Play Mode 和独立构建。

- 将 `Assets/Scripts` 的 18 个脚本按植物、僵尸、发射物、种植、拾取物、特效和管理器归档。通过 Unity 移动其中 16 个脚本，更新 `SCRIPT_GUIDE.md` 的目录说明和两份文档的脚本链接。
- 验证：18 个脚本的内容、`.meta` 和 GUID 一致，场景、预制体及动画文件的校验值一致。Unity 重新编译完成，Console 仍显示移动前已有的 `UnityEditor.Graphs.Edge.WakeUp` 异常。`GameScene` Play Mode 核对了组件引用、选卡和取消、空格种植扣费、占用格拒绝、冷却及恢复、阳光不足和重复收集只入账一次。未执行独立构建。

- 将 `Assets/Images/Zombies/naifen/naifen_parts.png` 重绘为与奶僵接近的手绘 2D 风格，使用深色描边、哑光蜜桃粉和分块阴影。保留梨形身材、奶油色肚皮、绿眼和皱眉撇嘴表情，沿用五个切片、各部件支点及原有动画和玩法引用。
- 验证：核对透明区和五个切片均无裁断。在 `GameScene` 的 Play Mode 观察新贴图与其他僵尸同屏、疾走换帧、奶蛋种植扣费与冷却，以及奶蛋消失后继续疾走。Console 记录了 `UnityEditor.Graphs.Edge.WakeUp` 的空引用。未单独复验断手、倒地、阳光不足、重复收集或独立构建。

- 新增 [植物与僵尸数值](GAME_BALANCE.md)，记录 5 种植物、主场景的 4 种僵尸与 1 个旧版僵尸预制体的生命、费用、冷却、伤害、护甲、移速和关键时序。
- 验证：逐项核对已保存的 `GameScene`、预制体、脚本和动画，并检查新增文档的相对链接。本次仅修改文档，未运行 Unity Play Mode 或独立构建。

- 新增 `Assets/Prefabs/naifen.prefab` 和 `Assets/Scripts/Naifen.cs`。角色使用现有 `Zombie` 标签和 `Enemy` 层，按每秒 0.95 个世界单位向左疾走，遇到身前植物时停下抬拳下砸，打中时扣 30 点生命。初始生命为 100，低于半血时后侧拳头从腕部掉落一次，剩下的拳头继续捶击。疾走、出拳、断手与倒地共用同一张脸。新增分层图集和 Animator，接入豌豆、步枪弹和奶酪伤害，更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译成功。用 `GameScene` Play Mode 的临时预制体实例验证向左疾走、接触后停下蓄力、动画事件扣血、目标离开后恢复移动和忽略身后植物。实测豌豆和步枪弹打到恰好 50 点时不断手，奶酪命中降到 20 点后断手，后续受伤不重复掉落，剩下一拳仍扣 30 点。检查倒地、对象及掉落拳头回收、固定面部精灵，以及空格种植扣费、占用格拒绝、冷却、阳光不足和重复点击阳光只入账一次。未执行独立构建。

- 新增 `naijiang_cone.prefab` 和 `naijiang_bucket.prefab`，并在 `GameScene` 各放置一只。沿用普通奶僵的 100 点本体生命、走路和啃食动画。路障护甲为 370 点，铁桶为 1100 点。`Naijiang.cs` 优先扣护甲，溢出的伤害由本体承受。`NaijiangHeadwear.cs` 按身体帧对齐头盔，切换轻损、重损图，护甲归零时播放一次翻落效果。图集位于 `Assets/Images/Zombies/naijiang/naijiang_headwear.png`，同步更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译成功，退出 `GameScene` Play Mode 后 Console 无错误或警告。实测两种变体各一次实际豌豆碰撞，用 20 点伤害逐次检查路障第 7、13、19 次和铁桶第 19、37、55 次的状态，确认破甲溢出伤害、断手和倒地。渲染检查两种变体各 6 帧走路和 6 帧啃食，实测啃食过程中切换破损、翻落、落地和自动清理。经卡牌点击和世界点击入口复验空格种植、占用格拒绝、冷却、阳光不足、取消选卡及重复点击阳光只入账一次并刷新文本。未执行独立构建。

## 2026-11-29

- 回退本轮的路障/铁桶奶僵试验：删除 `ZombieHeadwear.cs`、`naijiang_cone.prefab`、`naijiang_bucket.prefab` 与 5 张头戴物贴图，`Naijiang.cs` 恢复为直接扣本体血量，`SCRIPT_GUIDE.md` 同步撤回对应条目。撤销原因：头戴物与奶僵头部贴合效果不达标。

- 补全 Naikang 与 Nairat 的基础攻击。`GlassesRifleBullet.cs` 加入命中判定：首次碰到带 `Zombie` 标签的目标时从接触点生成命中特效，对挂载 `Naijiang` 的目标扣 30 点生命并销毁，未命中的子弹 2 秒后回收；`NairatCheese.cs` 落地时用 `Physics2D.OverlapCircleAll` 对落点 0.55 个世界单位内的僵尸各扣 30 点生命。给 `GlassesRifleBullet.prefab` 补上 `BoxCollider2D`（0.34×0.30）并关联 `hitEffectPrefab`，同步更新 `SCRIPT_GUIDE.md`。
- 新增 [GlassesRifleImpact.prefab](Assets/Prefabs/GlassesRifleImpact.prefab) 作为步枪弹专用命中特效，素材全部自绘：`RifleImpactFlash/Spark/Shard/Smoke.png` 四张贴图和对应的 `Sprites/Default` 材质。根系统 Flash 播放星形枪口焰，子物体 `Sparks` 用拉伸渲染画出火星、`Shards` 让黄铜弹壳受重力翻滚、`Smoke` 补一小团短促烟雾；`Game` 排序层顺序 83–86，0.16–0.55 秒后由 `Stop Action = Destroy` 自动清理。
- 验证：Unity 编译通过，Console 无错误或警告。在 `GameScene` 的 Play Mode 直接调用 `Cell.AddPlant()` 种下 Naikang 和 Nairat，用冻结的奶僵实测：步枪弹每发扣 30 点，4 发把 100 点生命的奶僵打到倒地销毁；奶酪每颗扣 30 点，同一颗奶酪可同时命中相邻两只奶僵（均从 100 降到 70）。用 `Time.timeScale = 0` + `ParticleSystem.Simulate()` + `Camera.Render()` 到 RenderTexture 的方式逐帧检查特效：0.02 秒为星芒与火星、0.08 秒爆闪并把弹壳抛出、0.14 秒后星芒消失只剩弹壳、火星和烟雾，全部压在僵尸立绘之上。未通过卡牌选种流程复验，未执行独立构建。

- 豌豆射手加入同路检测，只有本行前方有僵尸时才发射。`Peashooter.cs` 新增 `enemyLayers` 碰撞层，`EnableUpdate()` 逐帧累计 `shootTimer`，达到 `shootDuration` 后从格子中心沿本行前方发射二维射线，命中敌人才生成 `PeaBullet` 并清零计时，空路时保留计时以便僵尸进入后立刻开火。`Peashooter.prefab` 的 `enemyLayers` 配置为 `Enemy`（8），并更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译通过，Console 无错误或警告。在 `GameScene` 的 Play Mode 用预制体实例和冻结的奶僵实测：同路前方有目标时立即发射，按约 2 秒间隔命中并把奶僵生命从 100 打到 20；目标移到身后 3 秒、邻路 3 秒、再次移到身后 3.5 秒期间均无豌豆生成且射线为空，移回同路前方后立刻恢复发射并继续扣血；目标消失后空路连续 30 秒以上无豌豆生成，`shootTimer` 从 29.80 持续累加到 33.56。种植入口沿用 `Cell.AddPlant()` 直接下种，未通过卡牌选种流程复验，未执行独立构建。

- 通过 Graphics、Tags and Layers、Physics 2D 与玩法预制体配置草坪层级。植物和僵尸按 Y 坐标遮挡，多精灵植物使用 `Sorting Group`。发射物和命中特效在角色前，阳光在前景，卡牌使用屏幕叠加 Canvas。僵尸、植物、发射物、阳光和种植格配置独立的 Layer，更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译通过。在 `GameScene` 的 Play Mode 实测调换物体 Y 坐标后遮挡反转，以及发射物和阳光的绘制优先级。检查 45 个种植格、僵尸 Layer、同路查询、Naikang 发射、奶鼠投掷、空格种植、占用格拒绝、冷却、阳光不足、阳光优先且只入账一次、僵尸开始啃食及豌豆单次扣除 20 点生命。Console 无错误或警告，未执行独立构建。保留编辑器中待保存的场景改动。

- 奶僵的血量首次低于 50% 时，从袖口掉下一只手，落到当前草坪行后两秒消失。更新 `Naijiang.cs`、`naijiang.prefab` 和 `SCRIPT_GUIDE.md`，新增手部精灵 `naijiang_dropped_hand.png`。
- 验证：Unity 编译通过。在 `GameScene` 的 Play Mode 种下豌豆射手并用实际命中的豌豆验证 60% 时无掉落、40% 时掉落、后续命中无重复。另测了恰好 50%、啃食中断手和直接倒地。逐帧确认手落地后停在草坪上约两秒并清除，实际渲染中可见。空格种植、占用格拒绝、扣费、冷却、阳光不足、同颗阳光只入账一次及文本更新均通过。最终 Console 无错误或警告，未执行独立构建。

- 给 `PeaBullet` 加入命中爆裂。`PeaHitBurst` 在接触点播放金白闪光、扩散光圈、金色碎片和火星，并自动销毁。豌豆首次命中时触发一次，沿用对奶僵的 20 点伤害。更新 `PeaBullet.prefab` 和 `SCRIPT_GUIDE.md`，新增特效预制体、材质与图集。
- 验证：Unity 编译完成。在 `GameScene` 的 Play Mode 种下豌豆射手，实测子弹穿过非僵尸触发器、撞到双碰撞体奶僵时只扣 20 点并播放一次特效、邻行奶僵不受影响。核对了实际渲染、碎片扩散和自动清理，空格种植、占用格拒绝、冷却、阳光不足及重复收集只入账一次均通过。最终 Console 无错误或警告，未执行独立构建。

- 普通僵尸和奶僵接触植物时，按僵尸碰撞框中心与种植格中心的横向位置决定是否开始啃食。边界在格心左侧 0.05 个世界单位，保留正面接触时机。离开正在啃食的植物或植物被销毁后继续行走。修改 `Plant.cs`、`Zombie.cs`、`Naijiang.cs` 并更新 `SCRIPT_GUIDE.md`。
- 验证通过 Unity 编译和 `GameScene` Play Mode。两类僵尸与五种植物的 30 个组合覆盖正面接触、格心附近下种、走过后下种，以及无关植物离开与目标离开。实测奶僵咬掉植物后恢复行走。空格种植扣费、占用格拒绝、冷却、阳光不足和同一颗阳光仅入账一次并更新文本均通过。最终运行的 Console 无错误或警告。未执行独立构建。

- 在 `Plant.cs` 和 `Naijiang.cs` 接入受击高亮。新增 `HitFlash.cs` 和 `Assets/Materials/SpriteHitFlash` 材质及着色器，应用到奶僵和五种植物的预制体。沿用当前扣血时机，按原版的亮度比例加亮当前动画帧，0.25 秒内线性淡出，奶僵比植物更亮。
- 验证：Unity 编译成功，新增着色器无编译诊断。在 `GameScene` 的 Play Mode 通过实际豌豆碰撞和啃食验证奶僵、奶鼠两层精灵的高亮、再次中弹重亮、淡出回零和零伤害无高亮。通过卡牌与世界点击入口检查空格种植、占用格拒绝、冷却及阳光不足。用浮点渲染目标比较当前精灵的原材质、峰值和半强度，确认亮度逐步下降、透明度一致、回零时像素一致。重复收阳光与倒地销毁未完成本轮复验，未执行独立构建。

- `Assets/Scripts/Naijiang.cs` 在奶僵进入倒地状态时安排整个对象在 2 秒游戏时间后销毁，并更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译成功。在 `GameScene` 的 Play Mode 通过豌豆命中回调验证致命伤害后完整播放倒地动画、继续受击不延长销毁时间、约 2 秒后整个对象消失，以及非致命伤害后仍存活。首次进入 Play Mode 时卡牌因管理器未初始化报空引用，重新进入后 Console 无错误或警告，空格种植、已占用格拒绝、卡牌冷却、阳光不足和阳光重复点击只入账一次并更新文本均通过。未执行独立构建。

- 按确认的奶蛙豌豆射手侧脸重绘，参考 Naikang、奶蛋和奶鼠的暖金高光、手绘笔触和橄榄绿描边。替换 `Assets/Images/Plants/Peashooter` 的 13 帧待机精灵和 `Assets/Images/Card` 中 GameScene 在用的两张彩色、灰色卡面。沿用 12 帧每秒的循环，固定叶底位置，并将 `Assets/Prefabs/Peashooter.prefab` 的发射点对齐新喷口。
- Unity 重新导入后核对 15 个精灵 GUID、13 帧循环和场景引用。在 `GameScene` 的 Play Mode 检查了彩卡、灰卡、手持、取消、种植扣除 100 阳光、占用格拒绝、7.5 秒冷却、阳光不足及阳光重复点击只入账一次。播放了全部 13 帧，三颗豌豆均在新喷口高度发出，间隔约 2 秒。退出 Play Mode 后 Console 无错误或警告，主场景磁盘内容一致。未执行独立构建。

- 将 `Assets/Prefabs/PeaBullet.prefab` 的飞行精灵换成 `Assets/Images/Effect/PeaBulletYellow.png` 中的黄色圆形角色。使用透明背景和圆形网格裁边，保留原子弹 0.4 个世界单位的显示高度。
- 验证：在 `GameScene` 的 Play Mode 种下豌豆射手，约 2 秒后从原发射点发出新精灵，宽高均为 0.4 个世界单位，以每秒 6 个世界单位向右飞行。占用格拒绝、冷却、阳光不足及重复收集只入账一次均通过。退出 Play Mode 后 Console 无错误或警告。未执行独立构建。

- 从磁盘上已保存的 `GameScene.unity` 恢复编辑器中误删的 `Canvas`，找回顶部卡牌栏、六个原卡槽和阳光数字引用。保留编辑器里其他待保存的场景编辑。
- 验证：在 `GameScene` 的 Play Mode 核对六个按钮的绑定，并通过按钮事件和世界点击处理验证选卡、取消、切换、种植扣费、占用格拒绝、冷却、阳光不足及阳光重复收集只入账一次。退出 Play Mode 后确认卡牌栏仍在，Console 无错误或警告。未重写场景文件，未执行独立构建。

- 将 `Assets/Scripts/Naijiang.cs` 的啃食布尔标记改为 `Move`、`Eat`、`Die` 枚举状态机。沿用 Animator 的倒地阈值，倒地后停止移动，碰撞和后续生命比例更新都不会恢复行走。同步更新 `SCRIPT_GUIDE.md`。
- 验证：Unity 编译完成，Console 无错误或警告。在 `GameScene` 的 Play Mode 用预制体临时实例和 Physics2D 步进检查了行走、忽略非植物碰撞、接触植物后啃食、离开后恢复、断手动画、倒地临界值、行走或啃食时倒地及末帧停留。空格种植、占用格拒绝、冷却、阳光不足、阳光只入账一次和点数文本更新均通过。未执行独立构建。

- 重画 `Assets/Images/Zombies/naijiang` 下完整和断手两套攻击图，每套 6 帧。按参考图画成眯眼、张嘴大笑，完整状态双手交替抬落，断手状态保留另一只手的抬落动作。校准每帧支点，保持脚底高度一致。
- 验证：逐帧检查表情、动作和透明边界，核对全部 12 帧的精灵 GUID 及切片 ID。现有片段仍按 1 秒循环。在 `GameScene` Play Mode 分别采样两套攻击动画各两轮，均播放 6 帧，结束攻击后切回断手行走。Console 无错误或警告，未执行独立构建。

- 调整 `Assets/Prefabs/naikang.prefab` 的 `Body` 局部 Y 从 `-0.6` 到 `-0.4`，将种下后的脚底抬高 0.30 个世界单位，与同排植物的底部对齐。
- 验证：在 `GameScene` 的 Play Mode 通过选卡和世界点击处理种下 Naikang、向日葵及豌豆射手。Naikang 待机和举枪采样的脚底始终位于格心下方 0.60 个世界单位，与同排两种植物的底部相差不超过 0.025 个单位。占用格、扣费、冷却、阳光不足和重复收集检查通过，Console 无错误或警告。未保存场景，未执行独立构建。

- 让 `Assets/Scripts/Naijiang.cs` 直接继承 `MonoBehaviour`，独立处理向左行走、接触植物后啃食和离开后恢复行走。沿用预制体速度、Animator 参数和受损动画接口。
- 验证：Unity 编译完成，Console 无错误或警告。在 `GameScene` 的 Play Mode 用临时实例验证了非植物重叠时继续移动、遇到植物时停下啃食、离开后恢复、50% 临界值、断手行走与啃食以及倒地停在末帧。普通僵尸脚本、naijiang 预制体、脚本 `.meta`、Animator 控制器和主场景的校验值一致。未执行独立构建。

- 为 `Assets/Scripts/Naijiang.cs` 增加 `SetHealthPercent()`。生命比例限制在 0 到 1，并传给专用 Animator。低血量显示断手动作，倒地保留头部。该接口只更新动画。
- 验证：Unity 编译完成，在隔离预制体和 `GameScene` 的 Play Mode 实例中验证了血量范围限制、50% 临界值、断手行走与啃食、归零倒地及末帧停留。主场景未保存，未执行独立构建。

- 修正 `Assets/Prefabs/naijiang.prefab` 的默认精灵，将普通僵尸立绘的引用换成 `naijiang_walk_01`。
- 验证：强制重新导入后核对精灵 GUID 和切片 ID，在隔离的预制体中确认打开时显示第一帧，采样默认行走动画后显示第二帧。Console 无错误或警告。本次未重新运行 Play Mode。

- 新增 `Assets/Scripts/Naijiang.cs`，继承普通僵尸的行走和啃食，挂载到 `Assets/Prefabs/naijiang.prefab`。在 `Assets/Images/Zombies/naijiang` 切分 30 张精灵，在 `Assets/Animations/naijiang` 制作行走、啃食、断手行走、断手啃食和倒地五段动画及 Animator，沿用 `isAtakking` 和 `HPPercent` 参数。血量只用于动画状态转换。
- 验证：Unity 编译完成。在 `GameScene` 的 Play Mode 中采样 600 次，覆盖全部 30 帧并通过 24 项状态与精灵检查，包括断手阈值、直接倒地和末帧停留。用挂载 `Naijiang.cs` 的临时实例验证了行走、碰到植物停下啃食和离开后恢复。普通僵尸资源及主场景等 9 个原文件的校验值一致。未执行独立构建。

- 按参考图重绘向日葵的眯眼、鼓腮和闭嘴微笑，为草坪精灵配暖橙棕、亮色精灵配金橙色。更新 `Assets/Images/Plants/SunFlower` 的两套共 36 帧精灵，以及 `Assets/Images/Card` 和 `Assets/Images/Cards/DayCards` 的 4 张彩色与灰色卡面。
- 验证：逐帧检查面部对齐，核对 40 张 PNG 的尺寸、颜色模式、透明度和修改范围，确认 `.meta`、动画、预制体和场景引用文件一致。Unity 重新导入后，在 `GameScene` 的 Play Mode 检查了彩卡、灰卡、手持、取消、种植、占用格拒绝、冷却遮罩和阳光不足。运行时采集到待机的全部 18 帧，观察到发光、生成阳光和收集标记。同一颗阳光调用两次收集，期间场景余额有其他变化，未单独确认入账次数。Console 最后无错误或警告。未执行独立构建。

- 为 `Assets/Scripts` 下全部 14 个项目脚本补齐中文注释，覆盖函数、参数、字段、常量、属性、局部变量和枚举值。新增 [游戏脚本说明](SCRIPT_GUIDE.md)，记录脚本分工、调用链和场景配置，并从 `README.md` 链接。将注释和文档维护要求写入 `AGENTS.md`，同时更新项目概况。
- 通过 C# 语法树检查注释覆盖，核对说明文档的 16 个链接。Unity 编译完成，最终 Console 无错误或警告。首次进入 Play Mode 时管理器引用未初始化。重新进入并聚焦 Game 视图后，通过调用场景中的卡牌与世界点击处理方法，验证了选卡、取消与切换、种植扣费、占用格拒绝、阳光不足、冷却与恢复、阳光优先点击、重复收集只入账一次、文本同步和豌豆发射。未执行独立构建。

## 2026-11-28

- 为 `Assets/Scripts` 下全部 14 个项目脚本补充或整理中文注释，说明脚本职责和关键调用时机，纠正植物状态和豌豆移动的旧注释。
- 验证：逐文件比对，注释以外的代码标记一致。Unity 编译通过。首次进入运行模式时管理器引用为空；重新进入后，选卡种植、占用格、卡牌冷却、阳光不足和重复收集检查通过。未执行独立构建。

- 修复僵尸碰撞体遮挡种植格点击的问题。`HandManager.cs` 统一处理世界左键点击，检查点击点的所有 2D 碰撞体，优先收集阳光，然后才尝试种植。更新 `Cell.cs`、`Sun.cs`、`SunManager.cs` 和 `AGENTS.md` 中的旧输入流程。
- 验证：Unity 编译完成，Console 无错误或警告。`GameScene` Play Mode 实点僵尸与阳光重叠的空格，第一次只收阳光，第二次在僵尸所在格成功种植并扣费。另外验证已有植物的格子拒绝重复种植、格外点击、阳光不足、冷却和阳光重复点击只计一次。未执行独立构建。

- 将 `naikang` 的角色脚本改名为 `Assets/Scripts/Naikang.cs`，类名同步改为 `Naikang`。通过 Unity 重命名，保留脚本 GUID。
- 验证：Unity 编译完成，核对预制体挂载和场景注册。`GameScene` Play Mode 验证种植、举枪与收枪、枪口和射击间隔，以及占用、冷却、阳光不足和重复收集。未执行独立构建。

- 为 `naikang` 补画 6 张过渡帧，收录在 `Assets/Images/Plants/naikang/naikangExtraFrames.png`，涵盖松手、抽枪、托枪和平举前的过渡。在 `Assets/Animations` 新增两段 9 帧的举枪动画及 `naikang_extended.overrideController`。原三帧及其时间、0.30 秒片段长度和缩放曲线沿用原版。原预制体继续使用原控制器。
- 验证：原立绘、动画片段、控制器、预制体、脚本、主场景及相关 `.meta` 的 19 份 SHA-256 均一致。临时在 Play Mode 加载加帧版，验证 72 个正反向采样及四种呼吸权重，实际种植后可中途反向、恢复举枪、从原枪口发射，射击间隔约 2 秒。未执行独立构建。

- 将 `naikang` 的待机和举枪姿势改为 `Assets/Animations` 中的 `naikang_idle.anim`、`naikang_aim.anim`、`naikang_aim_breath.anim` 和 `naikang.controller`。`naikang.prefab` 使用原三张立绘与原支点，`GlassesRifleShooter.cs` 按原进度驱动 Animator，保留中途反向、枪口位置及射击间隔。
- 验证：Unity 编译完成，Console 无错误或警告。核对三张立绘、预制体 GUID 和场景引用。735 个动画采样点的姿势与原逻辑一致，纵向缩放最大差值约 0.00000024。`GameScene` Play Mode 验证手持、种植、占用、冷却、阳光不足、重复收集阳光，以及邻路待机、举枪中断后继续、枪口和约 2 秒的射击间隔。未执行独立构建。

- 将 `naikang` 的角色预制体、植物精灵目录、三张姿势贴图和过渡图的五个切片统一为新命名。保留资源 GUID、精灵文件 ID 和场景注册。
- 验证：核对 5 个资源 GUID、3 张贴图的内容校验值和切片 ID。Unity 在 `GameScene` Play Mode 中成功种植 `naikang`，验证待机、举枪、发射、占用格拒绝、冷却、阳光不足以及阳光重复收集只计一次。未执行独立构建。

- 调整 `Assets/Scenes/GameScene.unity` 的 `CellList`。按背景草坪的色块和外缘校准 5 行 9 列种植格，给 45 个格子设置共用边界的多边形触发器，并对齐种植落点。
- 验证：将轮廓叠加到底图检查，Unity 编译完成。在 `GameScene` Play Mode 检查了 45 个格中心和 26,635 个格内、格间及草坪外的碰撞采样点，并验证选卡、取消、切换、两端种植和扣费、占用格拒绝、阳光不足、冷却以及重叠阳光只入账一次、点数文本同步。验证结束时 Console 无错误或警告。未执行独立构建。

## 2026-11-27

- 整理 `Assets/Images/Plants` 下的散落精灵，为 `naikang`、`naiegg`、`nairat` 分别创建植物文件夹，通过 Unity 移动 8 张精灵，保留 GUID 与现有预制体引用。
- 验证：8 个资源的 GUID 均一致，三个预制体的精灵依赖和姿势引用完整；在 `GameScene` Play Mode 分别选卡种植三种植物成功，Console 无错误或警告。未执行独立构建。

- 新增植物 `nairat`，继承 `Plant`；使用待机、蓄力、出手、害怕四张姿势精灵和两层混合，加上弹跳、挤压和旋转缓动。仅局部缩小耳部，脸和其他区域沿用首版原画。奶酪通过 `NairatCheese.cs` 沿抛物线飞向投掷时的同路目标；同路敌人近身时蹲下，离开后恢复。新增角色及奶酪预制体、卡牌双色贴图，并在 `GameScene` 注册第六张卡，100 阳光，7.5 秒冷却。
- 验证：Unity 编译成功；Play Mode 验证选卡/取消/切换、种植扣费、占用拒绝、冷却、阳光不足与重复收集阳光，以及邻路待机、同路投掷、近身蹲下和重新攻击、恢复待机。临时目标测试中轨迹采样与抛物线公式一致，角色格子位置不变。耳部调整后重新导入并确认所有引用完整，Console 无错误或警告。当前暂无正式僵尸生命值系统，未验证伤害或独立构建。

## 2026-11-26

- 将 `GlassesRifleShooter` 改为继承 `Plant`，使用 `EnableUpdate()` 播放原有动作；`Plant.cs` 兼容无 Animator 的植物。新增 `PlantType.GlassesRifle`、预制体立绘子节点及卡牌可用/灰色贴图，在 `GameScene` 注册植物与第五张卡，100 阳光、7.5 秒冷却。
- 验证：Unity 编译完成，在 Play Mode 验证选卡、取消、切换、手持待机、空格种植与扣费、占用拒绝、冷却、阳光不足、重复收集阳光和文本更新；同路前方目标触发举枪和发射，邻路及身后目标保持待机。Console 无错误或警告。未执行独立构建。

- 为 `naikang` 重做持枪精灵，新增斜举过渡帧。两帧复用原待机图的头顶、眼镜和脚部像素，共用原脚底支点；在预制体中校准枪口。`GlassesRifleShooter.cs` 使用可反向播放的举枪进度，举稳后发射，收枪时渐入待机呼吸。
- 验证：待机 PNG 和 `.meta` 修改前后的 SHA-256 一致。Unity 编译完成，在 `GameScene` Play Mode 验证邻路不举枪、举枪途中失去并重获目标、平举后开火和反向收枪；角色位置稳定，连续两发约间隔 2.02 秒，子弹高度与枪口一致。Console 无错误或警告。未执行独立构建。

- 更新 `naikang` 的待机和持枪精灵。待机时背枪、勾拇指、鼓腮微红，以原待机图为底只修正眼神向右。`GlassesRifleShooter.cs` 与预制体使用 `Enemy` 碰撞层检测同路前方，举枪后沿原射击间隔发射，失去目标后收枪。
- 验证：编译后在 `GameScene` Play Mode 放置临时敌人碰撞体，邻路时保持待机，同路前方时切换持枪并产生子弹，移至身后时收枪停火。比对最终待机图与修正前的同尺寸原图，两处眼部以外像素一致。未执行独立构建。

- 新增植物 `naiegg`。按参考图绘制奶黄蛋身、圆绿眼和叶托，在 `GameScene` 加入第四张卡并注册 `naiegg.prefab`，消耗 50 阳光，冷却 7.5 秒。为 `Card.cs` 追加植物类型，配套草坪精灵、可用和灰色卡面，以及 `naiegg_idle.anim` 和控制器。
- 验证：Unity 编译完成。在 `GameScene` 的 Play Mode 调用卡牌按钮和格子处理逻辑，验证手持静止、取消与切换、空格种植扣费、占用拒绝、冷却和阳光不足，以及重复收集阳光只加一次且文本同步。实测蛋身绕固定底点在 ±3° 间循环，周期 3 秒。Console 无错误或警告。未执行独立构建。

## 2026-11-25

- 修复 `Plant.cs` 的手持动画初始化。植物生成时立即关闭 Animator，种下后再开启。
- 验证：在 `GameScene` 的 Play Mode 检查了向日葵手持时保持静止、原槽位取消、占用格拒绝、种植后播放动画以及发光动画事件产生阳光。Unity 编译成功，验证期间 Console 无报错或警告。未执行独立构建。

- 修复 `Card.cs` 和 `HandManager.cs` 的选卡与种植流程。开局按阳光余额显示可用状态，种植成功后才扣费并启动冷却。再点原卡槽可取消，点击其他可用卡槽可切换。同步更新 `AGENTS.md` 的核心流程。
- 在 `GlassesRifleShooter.cs` 中为角色加入放低枪后的循环呼吸动作，抬枪和发射阶段恢复原始比例。
- 验证：Unity 编译成功，Console 无报错或警告。在 `GameScene` 的 Play Mode 验证开局可选、原槽位取消、切换卡槽、右键与 Esc 保留选择、空格种植、占用格拒绝、阳光不足与冷却限制，以及叠在格子上的阳光优先、重复收集只加一次分和点数文本更新。逐阶段检查了角色的待机、抬枪、发射和回到待机。未执行独立构建。

## 2026-11-25

- 更新 `AGENTS.md`，要求每次修改项目后记录变更内容、涉及范围和实际验证结果。
- 验证：核对了日志规则和首条记录。本次仅修改文档，未运行 Unity。
