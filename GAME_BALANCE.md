# 植物与僵尸数值

更新于 2026-12-03。以下数值以已保存的 [GameScene](Assets/Scenes/GameScene.unity) 和项目预制体为准。生命、护甲、伤害和阳光以点计，时间为游戏内秒数，距离为 Unity 世界单位。

## 植物

每行屋前有一只守线黄狗，每局各可触发一次。黄狗首次接敌后以每秒 5.62 个世界单位向右奔跑，使接触到的同路僵尸倒地，包括满护甲的路障和铁桶奶僵，以及满血的 Sigma。[黄狗预制体](Assets/Prefabs/LaneGuardDog.prefab)

| 植物预制体 | 种植费用 | 卡槽冷却 | 初始生命 | 单次效果 | 生效时机 |
| --- | ---: | ---: | ---: | --- | --- |
| [向日葵](Assets/Prefabs/Sunflower.prefab) | 50 | 7.5 秒 | 300 | 生成 1 颗阳光，收集得 25 点 | 首次产出 3–12.5 秒，之后每 23.5–25 秒产出 |
| [豌豆射手](Assets/Prefabs/Peashooter.prefab) | 100 | 7.5 秒 | 300 | 每发 20 点单体伤害 | 连续发射间隔 1.36–1.50 秒，同路前方有已进入草坪的敌人时发射 |
| [奶蛋（naiegg）](Assets/Prefabs/naiegg.prefab) | 50 | 25 秒 | 4000 | 阻挡啃食，受到致命伤害后孵出奶鸡 | 剩余生命低于 2666 时轻度破碎，低于 1333 时重度破损，生命耗尽时释放原格 |
| [奶鸡（Naiji）](Assets/Prefabs/naiji.prefab) | 随奶蛋孵出 | — | 640 | 接触同路前方僵尸时停止移动，每次啄击 100 点 | 向右移速 0.287 世界单位／秒，啄击每 1 秒一次，在本轮第 0.31 秒命中 |
| [Naikang](Assets/Prefabs/naikang.prefab) | 200 | 7.5 秒 | 900 | 同路前方按格距使用长棍、霰弹、步枪或激光，前方空出时甩追踪镖 | 索敌范围为草坪，优先攻击同路前方最近敌人，各武器独立冷却 |
| [奶鼠（nairat）](Assets/Prefabs/nairat.prefab) | 50 | 7.5 秒 | 300 | 落点半径 0.55 内造成 40 点范围伤害 | 同路前方有敌人进入草坪且距离足够时投掷，连续出手约隔 2.86–3.00 秒 |
| [奶象（naielephant）](Assets/Prefabs/naielephant.prefab) | 500 | 50 秒 | 300 | 横占两格，汉堡命中中心及相邻八格的每只僵尸各 1800 点 | 种下后 6.25 秒首发就绪，出手后 34.75 秒装好下一发，右键取消瞄准可保弹 |
| [奶窝瓜（naiSquash）](Assets/Prefabs/naiSquash.prefab) | 50 | 30 秒 | 300 | 一次性跳砸，同路落点一格宽范围内每只僵尸各 1800 点 | 同路前方 1.5 格、身后 0.5 格发现敌人时发怒，蓄力 0.65 秒、跳跃 0.55 秒、压扁消失 0.45 秒 |
| [植物盲盒](Assets/Prefabs/PlantBlindBox.prefab) | 25 | 15 秒 | 100 | 原格等概率生成 6 种植物或 5 种敌方僵尸中的一种，各占 1/11 | 种下 1 秒后破开；提前被铲除或击杀则取消开奖 |

- 主场景有 8 种候选卡，战前最多选 7 张。向日葵使用 `CardSunFlower` 卡槽。冷却从种植成功开始计时。[主场景](Assets/Scenes/GameScene.unity) · [卡牌模板](Assets/Prefabs/CardTemplate.prefab) · [卡牌逻辑](Assets/Scripts/Planting/Card.cs)
- 盲盒的植物结果是向日葵、豌豆射手、奶蛋、Naikang、奶鼠和奶窝瓜。僵尸结果是普通奶僵、路障奶僵、铁桶奶僵、Naifen 和 Sigma。植物落地免额外费用，僵尸从原格所在行开始向房屋进攻。
- 向日葵首轮在约 2.33–11.83 秒触发发光，发光动画在片段的第 0.667 秒生成阳光。阳光向左或右跳 0.3–0.8 个世界单位。[向日葵脚本](Assets/Scripts/Plants/Sunflower.cs) · [发光动画](Assets/Animations/Sunflower_Glowing.anim) · [阳光预制体](Assets/Prefabs/Sun.prefab)
- 豌豆在空路时继续累计发射计时，达到本轮间隔后，遇到目标即可开火。豌豆飞行速度为每秒 5.62 个世界单位，未命中时最多存在 10 秒。[豌豆射手脚本](Assets/Scripts/Plants/Peashooter.cs) · [豌豆脚本](Assets/Scripts/Projectiles/PeaBullet.cs)
- Naikang 以所在列为距离 0，相邻格心中点划分距离。第 0–1 格用长棍，每 0.5 秒打最近目标 90 点。第 2–3 格用短管枪，每 2 秒发出 11 颗霰弹，横向基准速度 13 世界单位/秒，单次齐射对每个命中的同路目标结算 270 点，弹丸在第三格右边界回收。第 4–6 格用步枪，每 2 秒 50 点，子弹速度 15 世界单位/秒，寿命 2.5 秒。第 7–8 格用金白激光，每 3 秒对光束穿过的同路目标各造成 135 点。同路前方空出时向草坪内最近的敌人甩镖，目标可在同路身后或异路。每 0.5 秒发一枚，单体伤害 10 点，巡航速度 13 世界单位/秒，寿命 3 秒。步枪完整举枪 0.30 秒，收枪 0.34 秒。各武器的伤害、最短出手间隔与投射物速度集中在 [Naikang 脚本](Assets/Scripts/Plants/Naikang.cs) 顶部。
- 奶鼠在前方射线命中距离 ≤ 1.5 时蹲下并中断蓄力。已经蹲下时，同路目标需退到 > 1.75 才能恢复攻击。每次蓄力 0.42 秒，出手后等待 2.44–2.58 秒才能开始下次蓄力。奶酪飞行 0.55–1.45 秒，落点固定为出手时目标的碰撞体中心。[奶鼠脚本](Assets/Scripts/Plants/Nairat.cs) · [奶酪脚本](Assets/Scripts/Projectiles/NairatCheese.cs)
- 奶鼠发现同路前方已进入草坪的 Naifen 时优先逃跑，转身历时 0.26 秒，起步后用 0.26 秒加速到每秒 3.6 个世界单位。离开格心 0.75 个世界单位后可在原格重种，整张立绘离开游戏画面左缘后销毁。[奶鼠脚本](Assets/Scripts/Plants/Nairat.cs)

## 僵尸

| 僵尸预制体 | 本体生命 | 初始护甲 | 合计承伤 | 向左移速配置 | 对植物的伤害 | 主场景数量 |
| --- | ---: | ---: | ---: | ---: | --- | ---: |
| [普通奶僵（naijiang）](Assets/Prefabs/naijiang.prefab) | 270 | 0 | 270 | 0.218 | 啃食 100 点／次，每 1 秒一次 | 0 |
| [路障奶僵](Assets/Prefabs/naijiang_cone.prefab) | 270 | 370 | 640 | 0.218 | 啃食 100 点／次，每 1 秒一次 | 0 |
| [铁桶奶僵](Assets/Prefabs/naijiang_bucket.prefab) | 270 | 1100 | 1370 | 0.218 | 啃食 100 点／次，每 1 秒一次 | 0 |
| [Naifen](Assets/Prefabs/naifen.prefab) | 640 | 0 | 640 | 0.95 | 捶击 300 点／次，持续捶击时每 0.78 秒一轮 | 0 |
| [奶僵 Sigma（naijiangSigma）](Assets/Prefabs/naijiangSigma.prefab) | 3000 | 0 | 3000 | 0.186–0.259 | 一击砸毁本路前方植物 | 0 |
| [旧版普通僵尸（Zombie2_1）](Assets/Prefabs/Zombie2_1.prefab) | 未实现 | 未实现 | — | 0.15 | 只有啃食动画 | 0 |

- 移速列记录预制体的 `speed` 值，单位为世界单位／秒。对奶僵及其护甲变体，首次啃食在开始攻击约 1 秒后结算。Naifen 由捶击动画在每轮第 0.40 秒结算伤害。主场景数量只计已放置的实例。[主场景](Assets/Scenes/GameScene.unity) · [奶僵脚本](Assets/Scripts/Zombies/Naijiang.cs) · [Naifen 脚本](Assets/Scripts/Zombies/Naifen.cs) · [捶击动画](Assets/Animations/naifen/naifen_fist_slam.anim)
- Sigma 站立立绘约高 2.60、宽 1.85，身体触发框为 1.28 × 1.26，脚底在行心下约 0.59。下砸在起手后 1.32 秒结算，约 2.08 秒收势；剩余生命低于 2000、1000 时切换受损颜色。半血不召唤小奶僵，倒地 4.22 秒后回收。体型按现有格距折算，移速按原版步态的平均地面位移换算。[Sigma 脚本](Assets/Scripts/Zombies/NaijiangSigma.cs) · [普通巨人数值参考](https://github.com/BobVarioa/pvz1-decompiled/blob/main/Lawn/Zombie.cpp#L342-L354) · [原版速度参考](https://github.com/BobVarioa/pvz1-decompiled/blob/main/Lawn/Zombie.cpp#L6254-L6263)
- 头盔先承伤，破甲当次的溢出伤害扣本体生命。路障剩余护甲降到 245 点及以下进入轻损阶段，降到 122 点及以下进入重损阶段。铁桶对应 732 点和 365 点。护甲归零时头盔脱落。[头盔脚本](Assets/Scripts/Zombies/NaijiangHeadwear.cs)
- 奶僵本体生命首次低于 180 点时掉落一只手，Naifen 低于 320 点时掉落后侧拳头。掉落后沿用表中的单次伤害。本体生命归零时倒地并关闭碰撞，奶僵在 2 秒后移除，Naifen 在 1.45 秒后移除。[奶僵脚本](Assets/Scripts/Zombies/Naijiang.cs) · [Naifen 脚本](Assets/Scripts/Zombies/Naifen.cs)
- 旧版 `Zombie2_1` 是保留的走路和啃食预制体，当前可以被 `Enemy` 层射线检测到。它使用旧版 `Zombie` 组件，预制体根对象为 `Untagged`，现有三种发射物无法对它结算伤害。[旧版预制体](Assets/Prefabs/Zombie2_1.prefab) · [旧版僵尸脚本](Assets/Scripts/Zombies/Zombie.cs)

普通、路障和铁桶奶僵统一采用原版地面步态的典型速度，走过 1.35 世界单位约需 6.2 秒。正常及断手走路状态的动画播放倍率为 0.76，按新移速调整步频。豌豆和黄狗按原版每秒 333 像素和每格 80 像素折算，取项目横向格距约 1.35。[原版植物定义](https://github.com/ruslan831/PlantsVsZombies-decompilation/blob/master/Lawn/Plant.cpp) · [原版行走动画速率](https://github.com/BobVarioa/pvz1-decompiled/blob/main/Lawn/Zombie.cpp#L6254-L6263) · [原版小推车](https://github.com/ruslan831/PlantsVsZombies-decompilation/blob/master/Lawn/LawnMower.cpp)

## 正式波次

| 波次 | 1 | 2 | 3 | 4 | 5 大波 | 6 | 7 | 8 | 9 | 10 最终大波 | 合计 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 全部僵尸 | 1 | 2 | 3 | 5 | 10 | 5 | 6 | 9 | 12 | 17 | 70 |
| Naifen | 0 | 0 | 0 | 0 | 1 | 1 | 1 | 1 | 2 | 3 | 9 |
| Sigma | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 1 | 1 | 3 |

准备完成 18 秒后开始第一波。波间倒计时为 25～31 秒，前一波出场超过 4 秒且剩余总生命（含头盔）达到随机抽取的 50%～65% 阈值时，剩余时间至多 2 秒。第 5、10 波还各有 7.5 秒的预警。剩余名额按加权点数从普通、路障和铁桶奶僵中填补。盲盒开出的僵尸另计。[出怪脚本](Assets/Scripts/Manager/ZombieManager.cs)

## 共用数值

- **开局阳光**　100 点。场景每 10 秒生成 1 颗下落阳光。下落动画为 6 秒，向日葵阳光的跳跃动画为 1 秒。每颗阳光自生成起最多存在 10 秒，点击后在 0.6 秒收集动画结束时入账 25 点。[主场景](Assets/Scenes/GameScene.unity) · [阳光预制体](Assets/Prefabs/Sun.prefab) · [阳光脚本](Assets/Scripts/Pickups/Sun.cs)
- **近战接触**　僵尸和植物的触发框相交时，僵尸碰撞框中心向左越过格心超过 0.05 个世界单位，就无法开始攻击该植物。植物生命耗尽后移除。[植物基类](Assets/Scripts/Plants/Plant.cs)
