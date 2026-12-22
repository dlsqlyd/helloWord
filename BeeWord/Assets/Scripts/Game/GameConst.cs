#if false  // [disabled] Config/Proto/Data 已删除，模板工具类整体注解
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
    public static class
        GameConst
    {
        #region icon path 
        public const string IconSkillPath = "ui/icon/skill.spriteatlas[{0}]";
        public const string IconAttributePath = "ui/icon/attribute.spriteatlas[{0}]";
        public const string IconSkillGlyphPath = "ui/icon/glyphs.spriteatlas[{0}]";
        public const string IconItemPath = "ui/icon/item.spriteatlas[{0}]";

        public const string IconDungeonPath = "ui/icon/dungeon.spriteatlas[{0}]";
        public const string IconEquipPath = "ui/icon/equip.spriteatlas[{0}]";
        public const string IconFuncPath = "ui/icon/function.spriteatlas[{0}]";
        public const string IconBuffPath = "ui/icon/buff.spriteatlas[{0}]";
        public const string IconEquipSlotPath = "ui/icon/equip_empty.spriteatlas[{0}]";
        public const string IconHeadMonsterPath = "ui/icon/head_boss.spriteatlas[{0}]";
        public const string IconPetHeadPath = "ui/icon/item.spriteatlas[{0}]";
        public const string IconMountPath = "ui/icon/mounts.spriteatlas[{0}]";
        public const string IconSoulGearPath = "ui/icon/soul_gear.spriteatlas[{0}]";
        public const string IconHuntingPath = "ui/icon/hunting.spriteatlas[{0}]";
        public const string IconAmuletPath = "ui/icon/amulet.spriteatlas[{0}]";

        public const string IconHeadPath = "ui/icon/head.spriteatlas[{0}]";
        public const string IconHeroPath = "ui/icon/hero.spriteatlas[{0}]";
        public const string IconWeaponPath = "ui/icon/weapon.spriteatlas[{0}]";
        public const string IconGuildFlagPath = "ui/icon/guild_flag.spriteatlas[{0}]";
        #endregion

        #region image path

        public const string LanENImagePath = "ui/img/language/en.spriteatlas[{0}]";
        public const string LanJAImagePath = "ui/img/language/ja.spriteatlas[{0}]";
        public const string LanKOImagePath = "ui/img/language/ko.spriteatlas[{0}]";
        public const string LanZHImagePath = "ui/img/language/zh.spriteatlas[{0}]";
        public const string LanTHImagePath = "ui/img/language/th.spriteatlas[{0}]";
        public const string LanPTImagePath = "ui/img/language/pt.spriteatlas[{0}]";
        public const string LanESImagePath = "ui/img/language/es.spriteatlas[{0}]";
        public const string LanCNImagePath = "ui/img/language/cn.spriteatlas[{0}]";



        public const string LanSkillENImagePath = "ui/img/language/skill_en.spriteatlas[{0}]";
        public const string LanSkillJAImagePath = "ui/img/language/skill_ja.spriteatlas[{0}]";
        public const string LanSkillKOImagePath = "ui/img/language/skill_ko.spriteatlas[{0}]";
        public const string LanSkillZHImagePath = "ui/img/language/skill_zh.spriteatlas[{0}]";
        public const string LanSkillTHImagePath = "ui/img/language/skill_th.spriteatlas[{0}]";
        public const string LanSkillPTImagePath = "ui/img/language/skill_pt.spriteatlas[{0}]";
        public const string LanSkillESImagePath = "ui/img/language/skill_es.spriteatlas[{0}]";
        public const string LanSkillCNImagePath = "ui/img/language/skill_cn.spriteatlas[{0}]";


        #endregion

        #region image path 
        public const string ShadowLevelPath = "ui/img/shadow_level.spriteatlas[{0}]";
        public const string ImageBattlePath = "ui/img/battle.spriteatlas[{0}]";
        public const string ImageWorkShopPath = "ui/img/atelier.spriteatlas[{0}]";
        public const string ImageCommonPath = "ui/img/common.spriteatlas[{0}]";
        public const string ImageCommonBigPath = "ui/img/common_big.spriteatlas[{0}]";
        public const string ImageShopPath = "ui/img/shop.spriteatlas[{0}]";
        public const string ImageLoginPath = "ui/img/login.spriteatlas[{0}]";
        public const string ImageGemPath = "ui/img/gem.spriteatlas[{0}]";
        public const string ImagePartnerPath = "ui/img/follow.spriteatlas[{0}]";
        public const string ImageReputationPath = "ui/img/reputation.spriteatlas[{0}]";
        public const string ImageTowerPath = "ui/img/tower.spriteatlas[{0}]";
        public const string ImageEquipPath = "ui/img/equip.spriteatlas[{0}]";
        public const string ImageMountsPath = "ui/img/mounts.spriteatlas[{0}]";
        public const string ImageSoulGearPath = "ui/img/soul_gear.spriteatlas[{0}]";
        public const string ImageHunting = "ui/img/hunting.spriteatlas[{0}]";
        public const string ImageHatch = "ui/img/hatch.spriteatlas[{0}]";
        public const string ImageTitle = "ui/img/title.spriteatlas[{0}]";
        public const string ImageTopArena = "ui/img/top_arena.spriteatlas[{0}]";


        public const string ImageCommonQualityPath = "ui/img/common_quality.spriteatlas[{0}]";
        public const string ImageMainPath = "ui/img/main.spriteatlas[{0}]";
        public const string ImageSkillPath = "ui/img/skill.spriteatlas[{0}]";
        public const string ImageNumberPath = "ui/img/number.spriteatlas[{0}]";
        public const string ImageArenaPath = "ui/img/arena.spriteatlas[{0}]";
        public const string ImageActivityCircusPath = "ui/img/activity_circus.spriteatlas[{0}]";
        public const string ImageActivityNewPlayerPath = "ui/img/activity_gift_newplayer.spriteatlas[{0}]";
        public const string ImageGuildPath = "ui/img/guild.spriteatlas[{0}]";
        public const string ImageAdventurePath = "ui/img/adventure.spriteatlas[{0}]";
        public const string ImageProfessionPath = "ui/icon/profession.spriteatlas[{0}]";

        #endregion

        #region spine path

        public const string MonsterUISpinesPath = "prefabs/model/ui_monster/{0}.prefab"; // 怪物ui spine路径
        public const string MonsterSceneSpinesPath = "prefabs/model/monster/{0}.prefab"; // 怪物场景 spine路径
        public const string BulletSceneSpinePath = "prefabs/model/bullet/{0}.prefab"; // 英雄场景 spine路径
        public const string PartnerUISpinesPath = "prefabs/model/ui_partner/{0}.prefab"; // 随从ui spine路径


        // new
        public const string RoleUISpinesPath = "prefabs/model/ui_hero/{0}.prefab"; // 角色ui spine路径

        #endregion  
        
        #region effect

        public const string UIBattleSelectRelationEffectPath = "prefabs/new_ui_effect/ui_battle_select_releation_effect.prefab"; // 战斗选取技能特效
        
        #endregion

        #region shop

        #endregion

        #region color

        public const string WhiteGolor = "#FFFFFF"; // 白色 
        public const string Red1Color = "#f93b3b"; // 红色1
        public const string GroilColor = "#e8d087";
        public const string Green1Golor = "#49B777"; // 绿色1
        public const string Green2Golor = "#8BE446"; // 绿色2
        public const string Green3Golor = "#49b777"; // 绿色3
        public const string Grey3Golor = "#9a9a9a"; // 灰色3
        public const string Grey8Golor = "#bcbcbc"; // 灰色8
        public const string PurpleColor = "#D879D5"; // 紫色
        public const string OrangeColor = "#F0BB49"; // 橙色
        #endregion

        #region bg path

        public const string LevelBgSpriteName = "bgs/adventure/{0}.png"; // 关卡大地图
        public const string LevelBattleBgSpriteName = "bgs/level_battle/{0}.png";
        public const string CommonSpriteName = "newbgs/common/{0}.png"; // common大图

        #endregion

        #region sound path

        // public const string UiGetReward = "sound/sfx/ui/ui_getreward.wav";
        // public const string UiHeroDraw = "sound/sfx/ui/ui_hero_draw.wav";
        // public const string UiSummon = "sound/sfx/ui/ui_summon.wav";
        // public const string UiHeroLevelup = "sound/sfx/ui/ui_hero_levelup.wav";
        // public const string UiRuneEquip = "sound/sfx/ui/ui_rune_equip.wav";
        // public const string UiPosition = "sound/sfx/ui/ui_position.wav";
        // public const string UiLune = "sound/sfx/ui/ui_lune.wav";
        // public const string UiHeroRising = "sound/sfx/ui/ui_hero_rising.wav";
        // public const string UiPlayerLevelup = "sound/sfx/ui/ui_player_levelup.wav";
        // public const string UiBattleFail = "sound/sfx/ui/ui_battle_fail.wav";
        // public const string UiBattleSuccess = "sound/sfx/ui/ui_battle_success.wav";
        // public const string UiFunctionOpen = "sound/sfx/ui/ui_player_levelup.wav";
        // public const string ElvesGet = "sound/sfx/ui/ui_hero_draw.wav";

        // public const string ArtifactLvUp = "sound/sfx/ui/ui_hero_levelup.wav"; //【神器】神器升级
        // public const string ArtifactRefresh = "sound/sfx/ui/ui_enter.wav"; //【神器】神器刷新
        // public const string ArtifactUpgrade = "sound/sfx/ui/ui_hero_levelup.wav"; //【神器】神器升阶
        // public const string PetInfoOpen = "sound/sfx/ui/ui_enter.wav"; //【精灵】精灵详情界面打开
        // public const string StoneSummon = "sound/sfx/ui/ui_secretstone_summon.wav"; //【秘石】秘石炼造
        // public const string StoneUpgrade = "sound/sfx/ui/ui_hero_rising.wav"; //【秘石】秘石合成、升星
        // public const string StoneSlot = "sound/sfx/ui/ui_trap_drop.wav"; //【秘石】秘石镶嵌
        // public const string GemFind = "sound/sfx/ui/ui_gemmining1.wav"; //【寻宝】挖宝动作（挖到物品）
        // public const string GemNotFind = "sound/sfx/ui/ui_gemmining2.wav"; //【寻宝】挖宝动作（未挖到物品）
        // public const string GemReward = "sound/sfx/ui/ui_hero_draw.wav"; //【寻宝】奖励弹窗弹出
        // public const string GemTaskRefresh = "sound/sfx/ui/ui_gemmining_refresh.wav"; //【寻宝】悬赏任务刷新
        // public const string GemToolUpGrade = "sound/sfx/ui/ui_hero_levelup.wav"; //【寻宝】工具激活、升级、突破、洗炼
        // public const string InvasionMonsterShow = "sound/sfx/ui/ui_invasionboss_enter.wav"; //【恶魔入侵】boss入场音效（进入副本界面播放）

        #endregion

        #region 装备

        public static readonly Dictionary<EquipSlotType, string> EquipSlotNameMap = new Dictionary<EquipSlotType, string>()
        {
            { EquipSlotType.weapon , GlobalLanguageId.ConfEquipPosition1 },
            { EquipSlotType.helmet , GlobalLanguageId.ConfEquipPosition2 },
            { EquipSlotType.clothing , GlobalLanguageId.ConfEquipPosition3 },
            { EquipSlotType.pauldrons , GlobalLanguageId.ConfEquipPosition4 },
            { EquipSlotType.gloves , GlobalLanguageId.ConfEquipPosition5 },
            { EquipSlotType.belt , GlobalLanguageId.ConfEquipPosition6 },
            { EquipSlotType.pants , GlobalLanguageId.ConfEquipPosition7 },
            { EquipSlotType.shoe , GlobalLanguageId.ConfEquipPosition8 },
            // { EquipSlotType.necklace , GlobalLanguageId.ConfEquipPosition9 },
            // { EquipSlotType.ring , GlobalLanguageId.ConfEquipPosition10 },
        };

        public static readonly Dictionary<EquipType, string> EquipTypeNameMap = new Dictionary<EquipType, string>()
        {
            // { EquipType.PlateArmor , GlobalLanguageId.ConfEquipType1 },
            // { EquipType.Sword , GlobalLanguageId.ConfEquipType2 },
            // { EquipType.Shield , GlobalLanguageId.ConfEquipType3 },
            // { EquipType.Axe , GlobalLanguageId.ConfEquipType4 },
            // { EquipType.Knife , GlobalLanguageId.ConfEquipType5 },
            // { EquipType.Watch , GlobalLanguageId.ConfEquipType6 },
            // { EquipType.Weight , GlobalLanguageId.ConfEquipType7 },
            // { EquipType.Accessory , GlobalLanguageId.ConfEquipType8 },
        };

        public static readonly Dictionary<EquipSubType, string> EquipSubTypeNameMap = new Dictionary<EquipSubType, string>()
        {
            // { EquipSubType.Watch , GlobalLanguageId.ConfEquipType6 },
            // { EquipSubType.Weight , GlobalLanguageId.ConfEquipType7 },
        };

        public static readonly Dictionary<ProfessionType, string> ProfessionNameMap = new Dictionary<ProfessionType, string>()
        {
            { ProfessionType.Warrior , "ConfCharterType1" },
        };

        private static readonly List<string> EquipEffectLineColor = new List<string>()
        {
                                                                                    //无双        起源
            "","#a8e380","#88c0ff","#e28aff","#ffab78","#ffeb8e","#ff5e5e","#ffa4b7", "#c880ff", "#E05A37",
        };
        private static readonly List<string> EquipEffectOutLineColor = new List<string>()
        {
            "","#a4e336","#259bf6","#d05ce5","#e37f25","#e8c41b","#bc3523","#ff5579", "#c880ff", "#E05A37",
        };

        // typ a ,b ,c, d
        public static string GetEquipResName(string typ, int quality)
        {
            quality = quality > (int)EquipQulity.Origin ? (int)EquipQulity.Origin : quality;
            return $"equip_{typ}{quality}";
        }

        public static string GetEquipEffectLineColor(int quality)
        {
            //蓝色描边：88c0ff 蓝色外放光：259bf6

            int count = EquipEffectLineColor.Count;
            if (quality >= count) quality = count;

            return EquipEffectLineColor[quality - 1];
        }

        public static string GetEquipEffectOutLineColor(int quality)
        {
            //蓝色描边：88c0ff 蓝色外放光：259bf6
            int count = EquipEffectOutLineColor.Count;
            if (quality >= count) quality = count;
            return EquipEffectOutLineColor[quality - 1];
        }

        #endregion

        // public static string[] QualityColors =
        // {
        //     "#d0d0d0",
        //     "#35c083",
        //     "#35a1fc",
        //     "#c258dd",
        //     "#e28224",
        //     "#f9da2e",
        //     "#e23114",
        //     "#ff5f7d",
        //     "#d5e7d1", //青色（幻彩的备用色）, 有的复杂文本（如富文本）没办法单独对名字字体做渐变色
        //     "#ff7f8c", //淡红色（起源的备用色）, 有的复杂文本（如富文本）没办法单独对名字字体做渐变色
        //     "#ff7f8c", // 起源1星
        //     "#ff7f8c", // 起源2星
        //     "#ff7f8c", // 起源3星
        // };
        
        public static string[] QualityColors =
        {
            "#c9c0a6", // 普通
            "#a2ce70", // 优质
            "#70b2e9", // 精英
            "#c787ea", // 史诗
            "#eba43f", // 传说
            "#f37e5b", // 神话
            "#f26dc3", // 超凡
            "#ecda74", // 天赐
            "#5bd7bf", // 无双
            "#feb2be", // 永恒
        };

        public static Dictionary<int, string> BagTypeNameMap = new Dictionary<int, string>()
        {
            // {0, GlobalLanguageId.ConfItem1},
            // {1, GlobalLanguageId.ConfItem2},
            // {2, GlobalLanguageId.ConfItem3},
            // {3, GlobalLanguageId.ConfItem4},
            // {4, GlobalLanguageId.ConfItem5},
        };
    }
}

#endif  // [disabled]
