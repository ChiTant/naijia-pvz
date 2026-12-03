// 集中登记音乐和音效的 Resources 路径，并指定各场景默认播放的背景音乐。
// 路径相对 Assets/Resources/，不带扩展名，例如 "Audio/Music/bgm4" 对应 Assets/Resources/Audio/Music/bgm4.mp3。
public static class Config
{
    // 开始场景和菜单场景共用的背景音乐。
    public const string MenuMusic = "Audio/Music/bgm4";
    // 战前选卡的背景音乐。
    public const string ChosenMusic = "Audio/Music/bgm3";
    // 草坪战斗的背景音乐。
    public const string BattleMusic = "Audio/Music/pvz苦行山";
    // 胜利音乐。
    public const string WinMusic = "Audio/Sound/winmusic";
    // 失败音乐。
    public const string LoseMusic = "Audio/Sound/losemusic";
    // 随失败音乐一起播放的捧腹大笑语音。
    public const string LoseLaughSound = "Audio/Voice/捧腹大笑(1)";
    // 菜单场景点开始冒险后的短暂音乐。
    public const string StartAdventureMusic = "Audio/Music/菜单开始音乐";

    // 成功种下植物的音效。
    public const string PlantingSound = "Audio/Sound/plant";
    // 拿起铲子的音效。
    public const string ShovelClickSound = "Audio/Sound/seedlift";
    // 铲除植物的音效。
    public const string ShovelRemoveSound = "Audio/Sound/shovel";
    // 点击界面按钮的音效。
    public const string ButtonClickSound = "Audio/Sound/buttonclick";
    // 按 Esc 暂停的音效。
    public const string PauseSound = "Audio/Sound/pause";
    // 开战前准备提示的音效。
    public const string ReadySound = "Audio/Sound/readysetplant";
    // 收集阳光的音效。
    public const string SunCollectSound = "Audio/Sound/points";
    public const string FirstWaveSound = "Audio/Sound/awooga"; // 第一波进场。
    public const string HugeWaveSound = "Audio/Sound/hugewave"; // 两次旗帜波预警。
    public const string FlagWaveSound = "Audio/Sound/siren"; // 旗帜波正式出场。
    public const string FinalWaveSound = "Audio/Sound/finalwave"; // 最终波进场后播放。
    public const string LaneGuardSound = "Audio/Sound/lawnmower"; // 守线黄狗首次触发。
    public const string ZombieBiteSound = "Audio/Sound/chomp"; // 奶僵一次啃食命中。
    public const string ZombieSmashSound = "Audio/Sound/gargantuar_thump"; // 重拳实际砸中植物。
    public const string PeaShotSound = "Audio/Sound/shoot"; // 豌豆实际发射。
    public const string PeaHitSound = "Audio/Sound/splat"; // 豌豆打中没有头盔保护的僵尸。
    public const string PeaArmorSound = "Audio/Sound/tap"; // 豌豆打中仍有耐久的头盔。

    // 种下 Naikang 时随机播放的语音，路径同样相对 Assets/Resources/ 且不带扩展名。
    public static readonly string[] NaikangVoiceSounds =
    {
        "Audio/Voice/letgo", // 语音一。
        "Audio/Voice/nice",  // 语音二。
        "Audio/Voice/面善",  // 语音三。
    };

    // 种下 naiegg 时播放的语音。
    public const string NaieggVoiceSound = "Audio/Voice/安迪";

    // 种下 nairat 时等概率播放的两段语音。
    public static readonly string[] NairatVoiceSounds =
    {
        "Audio/Voice/奶鼠歌",   // 原种植语音。
        "Audio/Voice/奶鼠奶鼠", // 新种植语音。
    };

    // 种下 naiSquash 时播放的语音。
    public const string NaiSquashVoiceSound = "Audio/Voice/嘎嘎滴";

    // 奶象成功种下及每枚汉堡装好时播放的叫声。
    public const string NaielephantVoiceSound = "Audio/Voice/大象叫";

    // 种下植物盲盒时等概率播放的两段语音。
    public static readonly string[] BlindBoxPlantVoiceSounds =
    {
        "Audio/Voice/哈哈哈", // 种植语音一。
        "Audio/Voice/齁啦",   // 种植语音二。
    };

    // 奶僵（普通、路障、铁桶）开始啃食植物时播放的语音，失败结算也会用到。
    public const string ChewingVoiceSound = "Audio/Voice/捧腹大笑大叔";

    // Naikang 用金白长枪发射激光时，按概率随机播放的语音。
    public const string NaikangLaserVoiceSound = "Audio/Voice/手头端把狙";

    // 返回场景名对应的背景音乐路径；空串表示该场景暂不播放背景音乐。
    public static string MusicForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "StartScene":
            case "MenuScene":
                return MenuMusic;
            case "GameScene":
                // 进入草坪后先播选卡音乐，确认阵容后由 GameManager 切到战斗音乐。
                return ChosenMusic;
            default:
                return string.Empty;
        }
    }
}
