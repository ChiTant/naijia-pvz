# 奶家 PvZ

用 Unity 6 做的《植物大战僵尸》仿制原型，单机、Windows 64 位。

## 下载可游玩版本

不需要装 Unity，也不需要懂 Git：

1. 打开 [Releases](https://github.com/ChiTant/naijia-pvz/releases/latest) 页面
2. 下载 `naijia-pvz-1.0-win64.zip`（约 102 MB）
3. 解压到任意不含中文的路径（例如 `D:\Games\naijia-pvz`），双击 `pvz.exe` 启动
4. 需要 Windows 10/11 64 位，显卡支持 DirectX 11 及以上

注意：

- 必须整包解压后再运行，`pvz.exe` 依赖同目录的 `pvz_Data`、`UnityPlayer.dll`、`MonoBleedingEdge` 等文件，单独拷走 exe 无法启动。
- 未做代码签名，首次运行若被 SmartScreen 拦截，点“更多信息”→“仍要运行”即可。
- 构建包里带 `pvz_BackUpThisFolder_ButDontShipItWithYourGame` 目录，是 Unity 导出的调试符号，玩的时候用不到，可以直接删。

## 操作说明

- 左键点击顶部卡牌选中植物，再点击草坪格子种下
- 右键，或再次点击同一张卡，取消手持
- 左键点击阳光收集，同一颗阳光只能收一次
- 卡面变灰表示冷却中或阳光不足
- 点击铲子后再点格子，可以铲除已有植物
- `Esc` 打开暂停菜单（继续 / 重开 / 返回菜单）

## 已实现内容

- 选卡界面：七格卡栏、候选卡飞入与退回、彩卡与灰卡
- 阳光经济、卡牌冷却、单格与双格格子种植
- 植物：向日葵、豌豆射手、奶象、奶鼠、奶窝瓜、奶康、奶蛋（受致命伤孵出奶鸡）、植物盲盒（随机开出植物或敌人）
- 敌人：普通／路障／铁桶奶僵、奶粉（巨型，半血掉拳）、Sigma（巨型，一拳砸毁同路植物）
- 守线黄狗、十波关卡流程、波间倒计时、大波预警与最终波提示
- 伤害、受击高亮、死亡回收、胜负结算与暂停菜单
- 背景音乐、音效与角色语音（可在选项里调音量）

## 用 Unity 打开工程

- Unity `6000.6.6f1`，URP `17.6.0`，Windows 64 位
- 场景顺序：`StartScene`（启动）→ `MenuScene`（主菜单）→ `GameScene`（关卡）
- DOTween 已随工程放在 `Assets/Plugins/Demigiant`，不需要额外导入
- 运行前用 Unity Hub 直接打开本目录即可，主场景是 `Assets/Scenes/GameScene.unity`

## 相关文档

- [脚本说明](SCRIPT_GUIDE.md)：脚本职责、调用关系与场景配置
- [数值记录](GAME_BALANCE.md)：植物、僵尸与波次数值
- [变更日志](CHANGELOG.md)：逐条改动与验证记录

## 声明

同人学习作品，与原作无关。美术、音频素材版权归原权利人所有，仅供学习交流，请勿商用。
