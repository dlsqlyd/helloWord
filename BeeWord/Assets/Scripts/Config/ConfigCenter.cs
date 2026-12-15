/// <summary>
/// 通过配置表自动生成
/// 不要手动修改
/// </summary>

using System;
using System.Collections.Generic;
using DH.Config;

namespace Slot.Config
{
    public static class ConfigCenter
    {
        public static List<ICfgCollectionBase> Configs = new List<ICfgCollectionBase>();

        public static ActGruadsCfgCollection ActGruadsCfgColl;
        public static ActNoviceLoginCfgCollection ActNoviceLoginCfgColl;
        public static ActivityCfgCollection ActivityCfgColl;
        public static ActivityActiveTaskCfgCollection ActivityActiveTaskCfgColl;
        public static ActivityActiveTaskProgressCfgCollection ActivityActiveTaskProgressCfgColl;
        public static ActivityAgencyBattlepassCfgCollection ActivityAgencyBattlepassCfgColl;
        public static ActivityAgencyTaskCfgCollection ActivityAgencyTaskCfgColl;
        public static ActivityCastleFightCfgCollection ActivityCastleFightCfgColl;
        public static ActivityCastleFightRankCfgCollection ActivityCastleFightRankCfgColl;
        public static ActivityFirstChargeCfgCollection ActivityFirstChargeCfgColl;
        public static ActivityFossilSummonCfgCollection ActivityFossilSummonCfgColl;
        public static ActivityGlyphsSummonCfgCollection ActivityGlyphsSummonCfgColl;
        public static ActivityLuckyEggCfgCollection ActivityLuckyEggCfgColl;
        public static ActivityPartnerSummonCfgCollection ActivityPartnerSummonCfgColl;
        public static ActivitySecretStoneSummonCfgCollection ActivitySecretStoneSummonCfgColl;
        public static ActivityShadowEventCfgCollection ActivityShadowEventCfgColl;
        public static ActivityShadowEventBoxCfgCollection ActivityShadowEventBoxCfgColl;
        public static ActivityShadowEventCaveCfgCollection ActivityShadowEventCaveCfgColl;
        public static ActivityShadowEventMonsterCfgCollection ActivityShadowEventMonsterCfgColl;
        public static ActivityShadowEventPvpCfgCollection ActivityShadowEventPvpCfgColl;
        public static ActivityShadowEventRandomCfgCollection ActivityShadowEventRandomCfgColl;
        public static ActivityShadowMapCfgCollection ActivityShadowMapCfgColl;
        public static ActivitySuperRebateCfgCollection ActivitySuperRebateCfgColl;
        public static ActivityTurkeyCfgCollection ActivityTurkeyCfgColl;
        public static ActivityTurkeyMonsterCfgCollection ActivityTurkeyMonsterCfgColl;
        public static ActivityTurkeyRankRewardCfgCollection ActivityTurkeyRankRewardCfgColl;
        public static AppsFlyerCfgCollection AppsFlyerCfgColl;
        public static ArenaMatchCfgCollection ArenaMatchCfgColl;
        public static ArenaRewardAchievementCfgCollection ArenaRewardAchievementCfgColl;
        public static ArenaRewardBattleCfgCollection ArenaRewardBattleCfgColl;
        public static ArenaRewardDayCfgCollection ArenaRewardDayCfgColl;
        public static ArenaRewardSeasonCfgCollection ArenaRewardSeasonCfgColl;
        public static ArenaScoreCfgCollection ArenaScoreCfgColl;
        public static ArenaValueKCfgCollection ArenaValueKCfgColl;
        public static ArenaValueNCfgCollection ArenaValueNCfgColl;
        public static AttributesCfgCollection AttributesCfgColl;
        public static AttributesSpecialCfgCollection AttributesSpecialCfgColl;
        public static BattleBaseMapCfgCollection BattleBaseMapCfgColl;
        public static BattleBaseMatchCfgCollection BattleBaseMatchCfgColl;
        public static BattleBaseRewardCfgCollection BattleBaseRewardCfgColl;
        public static BattleBaseScoreValueKCfgCollection BattleBaseScoreValueKCfgColl;
        public static BattleBaseScoreValueNCfgCollection BattleBaseScoreValueNCfgColl;
        public static BattleCarCfgCollection BattleCarCfgColl;
        public static BattleCoopRobotCfgCollection BattleCoopRobotCfgColl;
        public static BattleEquipCfgCollection BattleEquipCfgColl;
        public static BattlePassCfgCollection BattlePassCfgColl;
        public static BattlePvPRobotCfgCollection BattlePvPRobotCfgColl;
        public static BattlePvPUnitTestCfgCollection BattlePvPUnitTestCfgColl;
        public static BattleRobotAICfgCollection BattleRobotAICfgColl;
        public static BossInvasionCfgCollection BossInvasionCfgColl;
        public static BossInvasionDmgRewardCfgCollection BossInvasionDmgRewardCfgColl;
        public static BossInvasionMonsterCfgCollection BossInvasionMonsterCfgColl;
        public static BossInvasionRankCfgCollection BossInvasionRankCfgColl;
        public static BulletCfgCollection BulletCfgColl;
        public static CellBattleMonsterCfgCollection CellBattleMonsterCfgColl;
        public static CellBattleRankRewardCfgCollection CellBattleRankRewardCfgColl;
        public static CellBattleRewardCfgCollection CellBattleRewardCfgColl;
        public static CellBattleTeamCfgCollection CellBattleTeamCfgColl;
        public static ChapterCfgCollection ChapterCfgColl;
        public static ChapterMonsterCfgCollection ChapterMonsterCfgColl;
        public static ChapterTextCfgCollection ChapterTextCfgColl;
        public static ChoiceChestCfgCollection ChoiceChestCfgColl;
        public static ConstCfgCollection ConstCfgColl;
        public static DailyTaskCfgCollection DailyTaskCfgColl;
        public static DinoSoulCfgCollection DinoSoulCfgColl;
        public static DinoSoulEnhancementCfgCollection DinoSoulEnhancementCfgColl;
        public static DinoSoulRandomAttrCfgCollection DinoSoulRandomAttrCfgColl;
        public static DinoSoulSuitCfgCollection DinoSoulSuitCfgColl;
        public static DropCfgCollection DropCfgColl;
        public static DungeonCfgCollection DungeonCfgColl;
        public static DungeonMonsterCfgCollection DungeonMonsterCfgColl;
        public static EnhancementCfgCollection EnhancementCfgColl;
        public static EquipCfgCollection EquipCfgColl;
        public static EquipAattributesCfgCollection EquipAattributesCfgColl;
        public static EquipEffectCfgCollection EquipEffectCfgColl;
        public static EquipEnhancementCfgCollection EquipEnhancementCfgColl;
        public static EquipFashionlibraryCfgCollection EquipFashionlibraryCfgColl;
        public static EquipResourceCfgCollection EquipResourceCfgColl;
        public static EquipmentCfgCollection EquipmentCfgColl;
        public static EquipmentCompositeCfgCollection EquipmentCompositeCfgColl;
        public static EquipmentFnCfgCollection EquipmentFnCfgColl;
        public static EquipmentRandomAttrCfgCollection EquipmentRandomAttrCfgColl;
        public static EvolveCfgCollection EvolveCfgColl;
        public static EvolveTaskCfgCollection EvolveTaskCfgColl;
        public static ExpressionCfgCollection ExpressionCfgColl;
        public static ForgelevelCfgCollection ForgelevelCfgColl;
        public static FossilCfgCollection FossilCfgColl;
        public static FossilBookCfgCollection FossilBookCfgColl;
        public static FossilSummonCfgCollection FossilSummonCfgColl;
        public static FunctionOpenCfgCollection FunctionOpenCfgColl;
        public static GemCfgCollection GemCfgColl;
        public static GemAmuletCfgCollection GemAmuletCfgColl;
        public static GemSummonCfgCollection GemSummonCfgColl;
        public static GetWaysCfgCollection GetWaysCfgColl;
        public static GlyphsCfgCollection GlyphsCfgColl;
        public static GlyphsContractCfgCollection GlyphsContractCfgColl;
        public static GlyphsSummonCfgCollection GlyphsSummonCfgColl;
        public static GuildBossCfgCollection GuildBossCfgColl;
        public static GuildBossDmgRewardCfgCollection GuildBossDmgRewardCfgColl;
        public static GuildBossGrowCfgCollection GuildBossGrowCfgColl;
        public static GuildBossRankCfgCollection GuildBossRankCfgColl;
        public static GuildDonateProgressCfgCollection GuildDonateProgressCfgColl;
        public static GuildExpCfgCollection GuildExpCfgColl;
        public static GuildFightRankRewardCfgCollection GuildFightRankRewardCfgColl;
        public static GuildFightRewardPointCfgCollection GuildFightRewardPointCfgColl;
        public static GuildIconCfgCollection GuildIconCfgColl;
        public static GuildShopCfgCollection GuildShopCfgColl;
        public static HeadIconCfgCollection HeadIconCfgColl;
        public static HeroCfgCollection HeroCfgColl;
        public static HeroMergeCfgCollection HeroMergeCfgColl;
        public static HuntBookCfgCollection HuntBookCfgColl;
        public static HuntGachaCfgCollection HuntGachaCfgColl;
        public static HuntProductsCfgCollection HuntProductsCfgColl;
        public static HuntStatueCfgCollection HuntStatueCfgColl;
        public static ItemCfgCollection ItemCfgColl;
        public static MailCfgCollection MailCfgColl;
        public static MainChapterCfgCollection MainChapterCfgColl;
        public static MainCooperateCfgCollection MainCooperateCfgColl;
        public static MainCooperateRewardCfgCollection MainCooperateRewardCfgColl;
        public static MainWaveCfgCollection MainWaveCfgColl;
        public static MainWaveRewardCfgCollection MainWaveRewardCfgColl;
        public static MonsterCfgCollection MonsterCfgColl;
        public static MountsCfgCollection MountsCfgColl;
        public static MountsGradeCfgCollection MountsGradeCfgColl;
        public static MountsLevelCfgCollection MountsLevelCfgColl;
        public static NormalShopCfgCollection NormalShopCfgColl;
        public static PackageCfgCollection PackageCfgColl;
        public static PartnerCfgCollection PartnerCfgColl;
        public static PartnerBookCfgCollection PartnerBookCfgColl;
        public static PartnerCollectionCfgCollection PartnerCollectionCfgColl;
        public static PartnerStarRaiseCfgCollection PartnerStarRaiseCfgColl;
        public static PartnerSummonCfgCollection PartnerSummonCfgColl;
        public static PartnerTalentCfgCollection PartnerTalentCfgColl;
        public static PartnerTranscendCfgCollection PartnerTranscendCfgColl;
        public static PartnerUpgradeCfgCollection PartnerUpgradeCfgColl;
        public static PlayerAdvanceCfgCollection PlayerAdvanceCfgColl;
        public static PlayerLevelCfgCollection PlayerLevelCfgColl;
        public static PuckBreedCfgCollection PuckBreedCfgColl;
        public static RandomChestCfgCollection RandomChestCfgColl;
        public static RechargeCfgCollection RechargeCfgColl;
        public static ReputationShopCfgCollection ReputationShopCfgColl;
        public static RichTextTagCfgCollection RichTextTagCfgColl;
        public static RuinBossCfgCollection RuinBossCfgColl;
        public static RuinBossMonsterCfgCollection RuinBossMonsterCfgColl;
        public static SeasonCfgCollection SeasonCfgColl;
        public static SeasonBattleBaseCupCfgCollection SeasonBattleBaseCupCfgColl;
        public static SeasonChallengeAchievementCfgCollection SeasonChallengeAchievementCfgColl;
        public static SeasonChallengeRechargeCfgCollection SeasonChallengeRechargeCfgColl;
        public static SeasonChallengeTaskCfgCollection SeasonChallengeTaskCfgColl;
        public static SeasonLikeRewardCfgCollection SeasonLikeRewardCfgColl;
        public static SeasonProgressRewardCfgCollection SeasonProgressRewardCfgColl;
        public static SeasonRankRewardCfgCollection SeasonRankRewardCfgColl;
        public static ServerCodeCfgCollection ServerCodeCfgColl;
        public static ShellCfgCollection ShellCfgColl;
        public static ShopCfgCollection ShopCfgColl;
        public static SkillCfgCollection SkillCfgColl;
        public static SkillAnimationCfgCollection SkillAnimationCfgColl;
        public static SkillContractCfgCollection SkillContractCfgColl;
        public static SkillEffectCfgCollection SkillEffectCfgColl;
        public static SkillGroupCfgCollection SkillGroupCfgColl;
        public static SkillGrowCfgCollection SkillGrowCfgColl;
        public static SkillParamCfgCollection SkillParamCfgColl;
        public static SkillStatusCfgCollection SkillStatusCfgColl;
        public static SkillTrapCfgCollection SkillTrapCfgColl;
        public static SkillTriggerCfgCollection SkillTriggerCfgColl;
        public static SkillWeaponCfgCollection SkillWeaponCfgColl;
        public static SoulGearSkillCfgCollection SoulGearSkillCfgColl;
        public static SubmarineEquipAttributeCfgCollection SubmarineEquipAttributeCfgColl;
        public static SubmarineLevelCfgCollection SubmarineLevelCfgColl;
        public static SummonBoxRewardCfgCollection SummonBoxRewardCfgColl;
        public static SummonGachaCfgCollection SummonGachaCfgColl;
        public static SummonRewardCfgCollection SummonRewardCfgColl;
        public static TalentCfgCollection TalentCfgColl;
        public static TalentAttributesCfgCollection TalentAttributesCfgColl;
        public static TalentTreeCfgCollection TalentTreeCfgColl;
        public static TaskCfgCollection TaskCfgColl;
        public static TaskDailyCfgCollection TaskDailyCfgColl;
        public static TaskDailyProgressCfgCollection TaskDailyProgressCfgColl;
        public static TaskMainCfgCollection TaskMainCfgColl;
        public static TemplateCfgCollection TemplateCfgColl;
        public static TitleMainCfgCollection TitleMainCfgColl;
        public static TitleMasterPathCfgCollection TitleMasterPathCfgColl;
        public static TitleMasterTaskCfgCollection TitleMasterTaskCfgColl;
        public static TopArenaRewardBattleCfgCollection TopArenaRewardBattleCfgColl;
        public static TopArenaRewardDailyCfgCollection TopArenaRewardDailyCfgColl;
        public static TopArenaRewardSeasonCfgCollection TopArenaRewardSeasonCfgColl;
        public static TopArenaValueKCfgCollection TopArenaValueKCfgColl;
        public static TopArenaValueNCfgCollection TopArenaValueNCfgColl;
        public static TowerCfgCollection TowerCfgColl;
        public static TowerFloorCfgCollection TowerFloorCfgColl;
        public static TutorialCfgCollection TutorialCfgColl;
        public static WeaponCfgCollection WeaponCfgColl;
        public static WeaponLevelCfgCollection WeaponLevelCfgColl;
        public static WorkShopCfgCollection WorkShopCfgColl;
        public static WorldBossCfgCollection WorldBossCfgColl;
        public static WorldBossRankRewardCfgCollection WorldBossRankRewardCfgColl;
        public static ArenaScoreLanguageCfgCollection ArenaScoreLanguageCfgColl;
        public static AttributesLanguageCfgCollection AttributesLanguageCfgColl;
        public static AttributesSpecialLanguageCfgCollection AttributesSpecialLanguageCfgColl;
        public static ChapterTextLanguageCfgCollection ChapterTextLanguageCfgColl;
        public static EquipLanguageCfgCollection EquipLanguageCfgColl;
        public static EquipmentLanguageCfgCollection EquipmentLanguageCfgColl;
        public static FunctionOpenLanguageCfgCollection FunctionOpenLanguageCfgColl;
        public static GetWaysLanguageCfgCollection GetWaysLanguageCfgColl;
        public static GlobalLanguageCfgCollection GlobalLanguageCfgColl;
        public static HelpLanguageCfgCollection HelpLanguageCfgColl;
        public static HeroLanguageCfgCollection HeroLanguageCfgColl;
        public static ItemLanguageCfgCollection ItemLanguageCfgColl;
        public static MailLanguageCfgCollection MailLanguageCfgColl;
        public static MonsterLanguageCfgCollection MonsterLanguageCfgColl;
        public static PackageLanguageCfgCollection PackageLanguageCfgColl;
        public static PlayerAdvanceLanguageCfgCollection PlayerAdvanceLanguageCfgColl;
        public static SkillLanguageCfgCollection SkillLanguageCfgColl;
        public static SkillStatusLanguageCfgCollection SkillStatusLanguageCfgColl;
        public static SkillWeaponLanguageCfgCollection SkillWeaponLanguageCfgColl;
        public static TaskMainLanguageCfgCollection TaskMainLanguageCfgColl;
        public static TitleMainLanguageCfgCollection TitleMainLanguageCfgColl;
        public static TitleMasterTaskLanguageCfgCollection TitleMasterTaskLanguageCfgColl;
        public static TutorialLanguageCfgCollection TutorialLanguageCfgColl;
        public static WeaponLanguageCfgCollection WeaponLanguageCfgColl;

        public static void InitConfigs(Action finishCallback)
        {
            ActGruadsCfgColl = new ActGruadsCfgCollection();
            Configs.Add(ActGruadsCfgColl);

            ActNoviceLoginCfgColl = new ActNoviceLoginCfgCollection();
            Configs.Add(ActNoviceLoginCfgColl);

            ActivityCfgColl = new ActivityCfgCollection();
            Configs.Add(ActivityCfgColl);

            ActivityActiveTaskCfgColl = new ActivityActiveTaskCfgCollection();
            Configs.Add(ActivityActiveTaskCfgColl);

            ActivityActiveTaskProgressCfgColl = new ActivityActiveTaskProgressCfgCollection();
            Configs.Add(ActivityActiveTaskProgressCfgColl);

            ActivityAgencyBattlepassCfgColl = new ActivityAgencyBattlepassCfgCollection();
            Configs.Add(ActivityAgencyBattlepassCfgColl);

            ActivityAgencyTaskCfgColl = new ActivityAgencyTaskCfgCollection();
            Configs.Add(ActivityAgencyTaskCfgColl);

            ActivityCastleFightCfgColl = new ActivityCastleFightCfgCollection();
            Configs.Add(ActivityCastleFightCfgColl);

            ActivityCastleFightRankCfgColl = new ActivityCastleFightRankCfgCollection();
            Configs.Add(ActivityCastleFightRankCfgColl);

            ActivityFirstChargeCfgColl = new ActivityFirstChargeCfgCollection();
            Configs.Add(ActivityFirstChargeCfgColl);

            ActivityFossilSummonCfgColl = new ActivityFossilSummonCfgCollection();
            Configs.Add(ActivityFossilSummonCfgColl);

            ActivityGlyphsSummonCfgColl = new ActivityGlyphsSummonCfgCollection();
            Configs.Add(ActivityGlyphsSummonCfgColl);

            ActivityLuckyEggCfgColl = new ActivityLuckyEggCfgCollection();
            Configs.Add(ActivityLuckyEggCfgColl);

            ActivityPartnerSummonCfgColl = new ActivityPartnerSummonCfgCollection();
            Configs.Add(ActivityPartnerSummonCfgColl);

            ActivitySecretStoneSummonCfgColl = new ActivitySecretStoneSummonCfgCollection();
            Configs.Add(ActivitySecretStoneSummonCfgColl);

            ActivityShadowEventCfgColl = new ActivityShadowEventCfgCollection();
            Configs.Add(ActivityShadowEventCfgColl);

            ActivityShadowEventBoxCfgColl = new ActivityShadowEventBoxCfgCollection();
            Configs.Add(ActivityShadowEventBoxCfgColl);

            ActivityShadowEventCaveCfgColl = new ActivityShadowEventCaveCfgCollection();
            Configs.Add(ActivityShadowEventCaveCfgColl);

            ActivityShadowEventMonsterCfgColl = new ActivityShadowEventMonsterCfgCollection();
            Configs.Add(ActivityShadowEventMonsterCfgColl);

            ActivityShadowEventPvpCfgColl = new ActivityShadowEventPvpCfgCollection();
            Configs.Add(ActivityShadowEventPvpCfgColl);

            ActivityShadowEventRandomCfgColl = new ActivityShadowEventRandomCfgCollection();
            Configs.Add(ActivityShadowEventRandomCfgColl);

            ActivityShadowMapCfgColl = new ActivityShadowMapCfgCollection();
            Configs.Add(ActivityShadowMapCfgColl);

            ActivitySuperRebateCfgColl = new ActivitySuperRebateCfgCollection();
            Configs.Add(ActivitySuperRebateCfgColl);

            ActivityTurkeyCfgColl = new ActivityTurkeyCfgCollection();
            Configs.Add(ActivityTurkeyCfgColl);

            ActivityTurkeyMonsterCfgColl = new ActivityTurkeyMonsterCfgCollection();
            Configs.Add(ActivityTurkeyMonsterCfgColl);

            ActivityTurkeyRankRewardCfgColl = new ActivityTurkeyRankRewardCfgCollection();
            Configs.Add(ActivityTurkeyRankRewardCfgColl);

            AppsFlyerCfgColl = new AppsFlyerCfgCollection();
            Configs.Add(AppsFlyerCfgColl);

            ArenaMatchCfgColl = new ArenaMatchCfgCollection();
            Configs.Add(ArenaMatchCfgColl);

            ArenaRewardAchievementCfgColl = new ArenaRewardAchievementCfgCollection();
            Configs.Add(ArenaRewardAchievementCfgColl);

            ArenaRewardBattleCfgColl = new ArenaRewardBattleCfgCollection();
            Configs.Add(ArenaRewardBattleCfgColl);

            ArenaRewardDayCfgColl = new ArenaRewardDayCfgCollection();
            Configs.Add(ArenaRewardDayCfgColl);

            ArenaRewardSeasonCfgColl = new ArenaRewardSeasonCfgCollection();
            Configs.Add(ArenaRewardSeasonCfgColl);

            ArenaScoreCfgColl = new ArenaScoreCfgCollection();
            Configs.Add(ArenaScoreCfgColl);

            ArenaValueKCfgColl = new ArenaValueKCfgCollection();
            Configs.Add(ArenaValueKCfgColl);

            ArenaValueNCfgColl = new ArenaValueNCfgCollection();
            Configs.Add(ArenaValueNCfgColl);

            AttributesCfgColl = new AttributesCfgCollection();
            Configs.Add(AttributesCfgColl);

            AttributesSpecialCfgColl = new AttributesSpecialCfgCollection();
            Configs.Add(AttributesSpecialCfgColl);

            BattleBaseMapCfgColl = new BattleBaseMapCfgCollection();
            Configs.Add(BattleBaseMapCfgColl);

            BattleBaseMatchCfgColl = new BattleBaseMatchCfgCollection();
            Configs.Add(BattleBaseMatchCfgColl);

            BattleBaseRewardCfgColl = new BattleBaseRewardCfgCollection();
            Configs.Add(BattleBaseRewardCfgColl);

            BattleBaseScoreValueKCfgColl = new BattleBaseScoreValueKCfgCollection();
            Configs.Add(BattleBaseScoreValueKCfgColl);

            BattleBaseScoreValueNCfgColl = new BattleBaseScoreValueNCfgCollection();
            Configs.Add(BattleBaseScoreValueNCfgColl);

            BattleCarCfgColl = new BattleCarCfgCollection();
            Configs.Add(BattleCarCfgColl);

            BattleCoopRobotCfgColl = new BattleCoopRobotCfgCollection();
            Configs.Add(BattleCoopRobotCfgColl);

            BattleEquipCfgColl = new BattleEquipCfgCollection();
            Configs.Add(BattleEquipCfgColl);

            BattlePassCfgColl = new BattlePassCfgCollection();
            Configs.Add(BattlePassCfgColl);

            BattlePvPRobotCfgColl = new BattlePvPRobotCfgCollection();
            Configs.Add(BattlePvPRobotCfgColl);

            BattlePvPUnitTestCfgColl = new BattlePvPUnitTestCfgCollection();
            Configs.Add(BattlePvPUnitTestCfgColl);

            BattleRobotAICfgColl = new BattleRobotAICfgCollection();
            Configs.Add(BattleRobotAICfgColl);

            BossInvasionCfgColl = new BossInvasionCfgCollection();
            Configs.Add(BossInvasionCfgColl);

            BossInvasionDmgRewardCfgColl = new BossInvasionDmgRewardCfgCollection();
            Configs.Add(BossInvasionDmgRewardCfgColl);

            BossInvasionMonsterCfgColl = new BossInvasionMonsterCfgCollection();
            Configs.Add(BossInvasionMonsterCfgColl);

            BossInvasionRankCfgColl = new BossInvasionRankCfgCollection();
            Configs.Add(BossInvasionRankCfgColl);

            BulletCfgColl = new BulletCfgCollection();
            Configs.Add(BulletCfgColl);

            CellBattleMonsterCfgColl = new CellBattleMonsterCfgCollection();
            Configs.Add(CellBattleMonsterCfgColl);

            CellBattleRankRewardCfgColl = new CellBattleRankRewardCfgCollection();
            Configs.Add(CellBattleRankRewardCfgColl);

            CellBattleRewardCfgColl = new CellBattleRewardCfgCollection();
            Configs.Add(CellBattleRewardCfgColl);

            CellBattleTeamCfgColl = new CellBattleTeamCfgCollection();
            Configs.Add(CellBattleTeamCfgColl);

            ChapterCfgColl = new ChapterCfgCollection();
            Configs.Add(ChapterCfgColl);

            ChapterMonsterCfgColl = new ChapterMonsterCfgCollection();
            Configs.Add(ChapterMonsterCfgColl);

            ChapterTextCfgColl = new ChapterTextCfgCollection();
            Configs.Add(ChapterTextCfgColl);

            ChoiceChestCfgColl = new ChoiceChestCfgCollection();
            Configs.Add(ChoiceChestCfgColl);

            ConstCfgColl = new ConstCfgCollection();
            Configs.Add(ConstCfgColl);

            DinoSoulCfgColl = new DinoSoulCfgCollection();
            Configs.Add(DinoSoulCfgColl);

            DinoSoulEnhancementCfgColl = new DinoSoulEnhancementCfgCollection();
            Configs.Add(DinoSoulEnhancementCfgColl);

            DinoSoulRandomAttrCfgColl = new DinoSoulRandomAttrCfgCollection();
            Configs.Add(DinoSoulRandomAttrCfgColl);

            DinoSoulSuitCfgColl = new DinoSoulSuitCfgCollection();
            Configs.Add(DinoSoulSuitCfgColl);

            DropCfgColl = new DropCfgCollection();
            Configs.Add(DropCfgColl);

            DungeonCfgColl = new DungeonCfgCollection();
            Configs.Add(DungeonCfgColl);

            DungeonMonsterCfgColl = new DungeonMonsterCfgCollection();
            Configs.Add(DungeonMonsterCfgColl);

            EquipCfgColl = new EquipCfgCollection();
            Configs.Add(EquipCfgColl);

            EquipAattributesCfgColl = new EquipAattributesCfgCollection();
            Configs.Add(EquipAattributesCfgColl);

            EquipEffectCfgColl = new EquipEffectCfgCollection();
            Configs.Add(EquipEffectCfgColl);

            EquipEnhancementCfgColl = new EquipEnhancementCfgCollection();
            Configs.Add(EquipEnhancementCfgColl);

            EquipFashionlibraryCfgColl = new EquipFashionlibraryCfgCollection();
            Configs.Add(EquipFashionlibraryCfgColl);

            EquipResourceCfgColl = new EquipResourceCfgCollection();
            Configs.Add(EquipResourceCfgColl);

            EquipmentCompositeCfgColl = new EquipmentCompositeCfgCollection();
            Configs.Add(EquipmentCompositeCfgColl);

            EquipmentFnCfgColl = new EquipmentFnCfgCollection();
            Configs.Add(EquipmentFnCfgColl);

            EvolveCfgColl = new EvolveCfgCollection();
            Configs.Add(EvolveCfgColl);

            EvolveTaskCfgColl = new EvolveTaskCfgCollection();
            Configs.Add(EvolveTaskCfgColl);

            ExpressionCfgColl = new ExpressionCfgCollection();
            Configs.Add(ExpressionCfgColl);

            ForgelevelCfgColl = new ForgelevelCfgCollection();
            Configs.Add(ForgelevelCfgColl);

            FossilCfgColl = new FossilCfgCollection();
            Configs.Add(FossilCfgColl);

            FossilBookCfgColl = new FossilBookCfgCollection();
            Configs.Add(FossilBookCfgColl);

            FossilSummonCfgColl = new FossilSummonCfgCollection();
            Configs.Add(FossilSummonCfgColl);

            FunctionOpenCfgColl = new FunctionOpenCfgCollection();
            Configs.Add(FunctionOpenCfgColl);

            GemCfgColl = new GemCfgCollection();
            Configs.Add(GemCfgColl);

            GemAmuletCfgColl = new GemAmuletCfgCollection();
            Configs.Add(GemAmuletCfgColl);

            GemSummonCfgColl = new GemSummonCfgCollection();
            Configs.Add(GemSummonCfgColl);

            GetWaysCfgColl = new GetWaysCfgCollection();
            Configs.Add(GetWaysCfgColl);

            GlyphsCfgColl = new GlyphsCfgCollection();
            Configs.Add(GlyphsCfgColl);

            GlyphsContractCfgColl = new GlyphsContractCfgCollection();
            Configs.Add(GlyphsContractCfgColl);

            GlyphsSummonCfgColl = new GlyphsSummonCfgCollection();
            Configs.Add(GlyphsSummonCfgColl);

            GuildBossCfgColl = new GuildBossCfgCollection();
            Configs.Add(GuildBossCfgColl);

            GuildBossDmgRewardCfgColl = new GuildBossDmgRewardCfgCollection();
            Configs.Add(GuildBossDmgRewardCfgColl);

            GuildBossGrowCfgColl = new GuildBossGrowCfgCollection();
            Configs.Add(GuildBossGrowCfgColl);

            GuildBossRankCfgColl = new GuildBossRankCfgCollection();
            Configs.Add(GuildBossRankCfgColl);

            GuildDonateProgressCfgColl = new GuildDonateProgressCfgCollection();
            Configs.Add(GuildDonateProgressCfgColl);

            GuildExpCfgColl = new GuildExpCfgCollection();
            Configs.Add(GuildExpCfgColl);

            GuildFightRankRewardCfgColl = new GuildFightRankRewardCfgCollection();
            Configs.Add(GuildFightRankRewardCfgColl);

            GuildFightRewardPointCfgColl = new GuildFightRewardPointCfgCollection();
            Configs.Add(GuildFightRewardPointCfgColl);

            GuildIconCfgColl = new GuildIconCfgCollection();
            Configs.Add(GuildIconCfgColl);

            GuildShopCfgColl = new GuildShopCfgCollection();
            Configs.Add(GuildShopCfgColl);

            HeadIconCfgColl = new HeadIconCfgCollection();
            Configs.Add(HeadIconCfgColl);

            HeroCfgColl = new HeroCfgCollection();
            Configs.Add(HeroCfgColl);

            HeroMergeCfgColl = new HeroMergeCfgCollection();
            Configs.Add(HeroMergeCfgColl);

            HuntBookCfgColl = new HuntBookCfgCollection();
            Configs.Add(HuntBookCfgColl);

            HuntGachaCfgColl = new HuntGachaCfgCollection();
            Configs.Add(HuntGachaCfgColl);

            HuntProductsCfgColl = new HuntProductsCfgCollection();
            Configs.Add(HuntProductsCfgColl);

            HuntStatueCfgColl = new HuntStatueCfgCollection();
            Configs.Add(HuntStatueCfgColl);

            ItemCfgColl = new ItemCfgCollection();
            Configs.Add(ItemCfgColl);

            MailCfgColl = new MailCfgCollection();
            Configs.Add(MailCfgColl);

            MainChapterCfgColl = new MainChapterCfgCollection();
            Configs.Add(MainChapterCfgColl);

            MainCooperateCfgColl = new MainCooperateCfgCollection();
            Configs.Add(MainCooperateCfgColl);

            MainCooperateRewardCfgColl = new MainCooperateRewardCfgCollection();
            Configs.Add(MainCooperateRewardCfgColl);

            MainWaveCfgColl = new MainWaveCfgCollection();
            Configs.Add(MainWaveCfgColl);

            MainWaveRewardCfgColl = new MainWaveRewardCfgCollection();
            Configs.Add(MainWaveRewardCfgColl);

            MonsterCfgColl = new MonsterCfgCollection();
            Configs.Add(MonsterCfgColl);

            NormalShopCfgColl = new NormalShopCfgCollection();
            Configs.Add(NormalShopCfgColl);

            PackageCfgColl = new PackageCfgCollection();
            Configs.Add(PackageCfgColl);

            PlayerAdvanceCfgColl = new PlayerAdvanceCfgCollection();
            Configs.Add(PlayerAdvanceCfgColl);

            PlayerLevelCfgColl = new PlayerLevelCfgCollection();
            Configs.Add(PlayerLevelCfgColl);

            PuckBreedCfgColl = new PuckBreedCfgCollection();
            Configs.Add(PuckBreedCfgColl);

            RandomChestCfgColl = new RandomChestCfgCollection();
            Configs.Add(RandomChestCfgColl);

            RechargeCfgColl = new RechargeCfgCollection();
            Configs.Add(RechargeCfgColl);

            ReputationShopCfgColl = new ReputationShopCfgCollection();
            Configs.Add(ReputationShopCfgColl);

            RichTextTagCfgColl = new RichTextTagCfgCollection();
            Configs.Add(RichTextTagCfgColl);

            SeasonCfgColl = new SeasonCfgCollection();
            Configs.Add(SeasonCfgColl);

            SeasonBattleBaseCupCfgColl = new SeasonBattleBaseCupCfgCollection();
            Configs.Add(SeasonBattleBaseCupCfgColl);

            SeasonChallengeAchievementCfgColl = new SeasonChallengeAchievementCfgCollection();
            Configs.Add(SeasonChallengeAchievementCfgColl);

            SeasonChallengeRechargeCfgColl = new SeasonChallengeRechargeCfgCollection();
            Configs.Add(SeasonChallengeRechargeCfgColl);

            SeasonChallengeTaskCfgColl = new SeasonChallengeTaskCfgCollection();
            Configs.Add(SeasonChallengeTaskCfgColl);

            SeasonLikeRewardCfgColl = new SeasonLikeRewardCfgCollection();
            Configs.Add(SeasonLikeRewardCfgColl);

            SeasonProgressRewardCfgColl = new SeasonProgressRewardCfgCollection();
            Configs.Add(SeasonProgressRewardCfgColl);

            SeasonRankRewardCfgColl = new SeasonRankRewardCfgCollection();
            Configs.Add(SeasonRankRewardCfgColl);

            ServerCodeCfgColl = new ServerCodeCfgCollection();
            Configs.Add(ServerCodeCfgColl);

            ShellCfgColl = new ShellCfgCollection();
            Configs.Add(ShellCfgColl);

            ShopCfgColl = new ShopCfgCollection();
            Configs.Add(ShopCfgColl);

            SkillCfgColl = new SkillCfgCollection();
            Configs.Add(SkillCfgColl);

            SkillAnimationCfgColl = new SkillAnimationCfgCollection();
            Configs.Add(SkillAnimationCfgColl);

            SkillContractCfgColl = new SkillContractCfgCollection();
            Configs.Add(SkillContractCfgColl);

            SkillEffectCfgColl = new SkillEffectCfgCollection();
            Configs.Add(SkillEffectCfgColl);

            SkillGroupCfgColl = new SkillGroupCfgCollection();
            Configs.Add(SkillGroupCfgColl);

            SkillGrowCfgColl = new SkillGrowCfgCollection();
            Configs.Add(SkillGrowCfgColl);

            SkillParamCfgColl = new SkillParamCfgCollection();
            Configs.Add(SkillParamCfgColl);

            SkillStatusCfgColl = new SkillStatusCfgCollection();
            Configs.Add(SkillStatusCfgColl);

            SkillTrapCfgColl = new SkillTrapCfgCollection();
            Configs.Add(SkillTrapCfgColl);

            SkillTriggerCfgColl = new SkillTriggerCfgCollection();
            Configs.Add(SkillTriggerCfgColl);

            SkillWeaponCfgColl = new SkillWeaponCfgCollection();
            Configs.Add(SkillWeaponCfgColl);

            SoulGearSkillCfgColl = new SoulGearSkillCfgCollection();
            Configs.Add(SoulGearSkillCfgColl);

            SubmarineEquipAttributeCfgColl = new SubmarineEquipAttributeCfgCollection();
            Configs.Add(SubmarineEquipAttributeCfgColl);

            SubmarineLevelCfgColl = new SubmarineLevelCfgCollection();
            Configs.Add(SubmarineLevelCfgColl);

            SummonBoxRewardCfgColl = new SummonBoxRewardCfgCollection();
            Configs.Add(SummonBoxRewardCfgColl);

            SummonGachaCfgColl = new SummonGachaCfgCollection();
            Configs.Add(SummonGachaCfgColl);

            SummonRewardCfgColl = new SummonRewardCfgCollection();
            Configs.Add(SummonRewardCfgColl);

            TalentAttributesCfgColl = new TalentAttributesCfgCollection();
            Configs.Add(TalentAttributesCfgColl);

            TalentTreeCfgColl = new TalentTreeCfgCollection();
            Configs.Add(TalentTreeCfgColl);

            TaskDailyCfgColl = new TaskDailyCfgCollection();
            Configs.Add(TaskDailyCfgColl);

            TaskDailyProgressCfgColl = new TaskDailyProgressCfgCollection();
            Configs.Add(TaskDailyProgressCfgColl);

            TaskMainCfgColl = new TaskMainCfgCollection();
            Configs.Add(TaskMainCfgColl);

            TemplateCfgColl = new TemplateCfgCollection();
            Configs.Add(TemplateCfgColl);

            TitleMainCfgColl = new TitleMainCfgCollection();
            Configs.Add(TitleMainCfgColl);

            TitleMasterPathCfgColl = new TitleMasterPathCfgCollection();
            Configs.Add(TitleMasterPathCfgColl);

            TitleMasterTaskCfgColl = new TitleMasterTaskCfgCollection();
            Configs.Add(TitleMasterTaskCfgColl);

            TowerCfgColl = new TowerCfgCollection();
            Configs.Add(TowerCfgColl);

            TowerFloorCfgColl = new TowerFloorCfgCollection();
            Configs.Add(TowerFloorCfgColl);

            TutorialCfgColl = new TutorialCfgCollection();
            Configs.Add(TutorialCfgColl);

            WeaponCfgColl = new WeaponCfgCollection();
            Configs.Add(WeaponCfgColl);

            WeaponLevelCfgColl = new WeaponLevelCfgCollection();
            Configs.Add(WeaponLevelCfgColl);

            WorkShopCfgColl = new WorkShopCfgCollection();
            Configs.Add(WorkShopCfgColl);

            WorldBossCfgColl = new WorldBossCfgCollection();
            Configs.Add(WorldBossCfgColl);

            WorldBossRankRewardCfgColl = new WorldBossRankRewardCfgCollection();
            Configs.Add(WorldBossRankRewardCfgColl);

            ArenaScoreLanguageCfgColl = new ArenaScoreLanguageCfgCollection();
            Configs.Add(ArenaScoreLanguageCfgColl);

            AttributesLanguageCfgColl = new AttributesLanguageCfgCollection();
            Configs.Add(AttributesLanguageCfgColl);

            AttributesSpecialLanguageCfgColl = new AttributesSpecialLanguageCfgCollection();
            Configs.Add(AttributesSpecialLanguageCfgColl);

            ChapterTextLanguageCfgColl = new ChapterTextLanguageCfgCollection();
            Configs.Add(ChapterTextLanguageCfgColl);

            EquipLanguageCfgColl = new EquipLanguageCfgCollection();
            Configs.Add(EquipLanguageCfgColl);

            EquipmentLanguageCfgColl = new EquipmentLanguageCfgCollection();
            Configs.Add(EquipmentLanguageCfgColl);

            FunctionOpenLanguageCfgColl = new FunctionOpenLanguageCfgCollection();
            Configs.Add(FunctionOpenLanguageCfgColl);

            GetWaysLanguageCfgColl = new GetWaysLanguageCfgCollection();
            Configs.Add(GetWaysLanguageCfgColl);

            GlobalLanguageCfgColl = new GlobalLanguageCfgCollection();
            Configs.Add(GlobalLanguageCfgColl);

            HelpLanguageCfgColl = new HelpLanguageCfgCollection();
            Configs.Add(HelpLanguageCfgColl);

            HeroLanguageCfgColl = new HeroLanguageCfgCollection();
            Configs.Add(HeroLanguageCfgColl);

            ItemLanguageCfgColl = new ItemLanguageCfgCollection();
            Configs.Add(ItemLanguageCfgColl);

            MailLanguageCfgColl = new MailLanguageCfgCollection();
            Configs.Add(MailLanguageCfgColl);

            MonsterLanguageCfgColl = new MonsterLanguageCfgCollection();
            Configs.Add(MonsterLanguageCfgColl);

            PackageLanguageCfgColl = new PackageLanguageCfgCollection();
            Configs.Add(PackageLanguageCfgColl);

            PlayerAdvanceLanguageCfgColl = new PlayerAdvanceLanguageCfgCollection();
            Configs.Add(PlayerAdvanceLanguageCfgColl);

            SkillLanguageCfgColl = new SkillLanguageCfgCollection();
            Configs.Add(SkillLanguageCfgColl);

            SkillStatusLanguageCfgColl = new SkillStatusLanguageCfgCollection();
            Configs.Add(SkillStatusLanguageCfgColl);

            SkillWeaponLanguageCfgColl = new SkillWeaponLanguageCfgCollection();
            Configs.Add(SkillWeaponLanguageCfgColl);

            TaskMainLanguageCfgColl = new TaskMainLanguageCfgCollection();
            Configs.Add(TaskMainLanguageCfgColl);

            TitleMainLanguageCfgColl = new TitleMainLanguageCfgCollection();
            Configs.Add(TitleMainLanguageCfgColl);

            TitleMasterTaskLanguageCfgColl = new TitleMasterTaskLanguageCfgCollection();
            Configs.Add(TitleMasterTaskLanguageCfgColl);

            TutorialLanguageCfgColl = new TutorialLanguageCfgCollection();
            Configs.Add(TutorialLanguageCfgColl);

            WeaponLanguageCfgColl = new WeaponLanguageCfgCollection();
            Configs.Add(WeaponLanguageCfgColl);

            LoadAllConfigTable(finishCallback);
        }

        public static void Clear()
        {
            ActGruadsCfgColl = null;
            ActNoviceLoginCfgColl = null;
            ActivityCfgColl = null;
            ActivityActiveTaskCfgColl = null;
            ActivityActiveTaskProgressCfgColl = null;
            ActivityAgencyBattlepassCfgColl = null;
            ActivityAgencyTaskCfgColl = null;
            ActivityCastleFightCfgColl = null;
            ActivityCastleFightRankCfgColl = null;
            ActivityFirstChargeCfgColl = null;
            ActivityFossilSummonCfgColl = null;
            ActivityGlyphsSummonCfgColl = null;
            ActivityLuckyEggCfgColl = null;
            ActivityPartnerSummonCfgColl = null;
            ActivitySecretStoneSummonCfgColl = null;
            ActivityShadowEventCfgColl = null;
            ActivityShadowEventBoxCfgColl = null;
            ActivityShadowEventCaveCfgColl = null;
            ActivityShadowEventMonsterCfgColl = null;
            ActivityShadowEventPvpCfgColl = null;
            ActivityShadowEventRandomCfgColl = null;
            ActivityShadowMapCfgColl = null;
            ActivitySuperRebateCfgColl = null;
            ActivityTurkeyCfgColl = null;
            ActivityTurkeyMonsterCfgColl = null;
            ActivityTurkeyRankRewardCfgColl = null;
            AppsFlyerCfgColl = null;
            ArenaMatchCfgColl = null;
            ArenaRewardAchievementCfgColl = null;
            ArenaRewardBattleCfgColl = null;
            ArenaRewardDayCfgColl = null;
            ArenaRewardSeasonCfgColl = null;
            ArenaScoreCfgColl = null;
            ArenaValueKCfgColl = null;
            ArenaValueNCfgColl = null;
            AttributesCfgColl = null;
            AttributesSpecialCfgColl = null;
            BattleBaseMapCfgColl = null;
            BattleBaseMatchCfgColl = null;
            BattleBaseRewardCfgColl = null;
            BattleBaseScoreValueKCfgColl = null;
            BattleBaseScoreValueNCfgColl = null;
            BattleCarCfgColl = null;
            BattleCoopRobotCfgColl = null;
            BattleEquipCfgColl = null;
            BattlePassCfgColl = null;
            BattlePvPRobotCfgColl = null;
            BattlePvPUnitTestCfgColl = null;
            BattleRobotAICfgColl = null;
            BossInvasionCfgColl = null;
            BossInvasionDmgRewardCfgColl = null;
            BossInvasionMonsterCfgColl = null;
            BossInvasionRankCfgColl = null;
            BulletCfgColl = null;
            CellBattleMonsterCfgColl = null;
            CellBattleRankRewardCfgColl = null;
            CellBattleRewardCfgColl = null;
            CellBattleTeamCfgColl = null;
            ChapterCfgColl = null;
            ChapterMonsterCfgColl = null;
            ChapterTextCfgColl = null;
            ChoiceChestCfgColl = null;
            ConstCfgColl = null;
            DailyTaskCfgColl = null;
            DinoSoulCfgColl = null;
            DinoSoulEnhancementCfgColl = null;
            DinoSoulRandomAttrCfgColl = null;
            DinoSoulSuitCfgColl = null;
            DropCfgColl = null;
            DungeonCfgColl = null;
            DungeonMonsterCfgColl = null;
            EnhancementCfgColl = null;
            EquipCfgColl = null;
            EquipAattributesCfgColl = null;
            EquipEffectCfgColl = null;
            EquipEnhancementCfgColl = null;
            EquipFashionlibraryCfgColl = null;
            EquipResourceCfgColl = null;
            EquipmentCfgColl = null;
            EquipmentCompositeCfgColl = null;
            EquipmentFnCfgColl = null;
            EquipmentRandomAttrCfgColl = null;
            EvolveCfgColl = null;
            EvolveTaskCfgColl = null;
            ExpressionCfgColl = null;
            ForgelevelCfgColl = null;
            FossilCfgColl = null;
            FossilBookCfgColl = null;
            FossilSummonCfgColl = null;
            FunctionOpenCfgColl = null;
            GemCfgColl = null;
            GemAmuletCfgColl = null;
            GemSummonCfgColl = null;
            GetWaysCfgColl = null;
            GlyphsCfgColl = null;
            GlyphsContractCfgColl = null;
            GlyphsSummonCfgColl = null;
            GuildBossCfgColl = null;
            GuildBossDmgRewardCfgColl = null;
            GuildBossGrowCfgColl = null;
            GuildBossRankCfgColl = null;
            GuildDonateProgressCfgColl = null;
            GuildExpCfgColl = null;
            GuildFightRankRewardCfgColl = null;
            GuildFightRewardPointCfgColl = null;
            GuildIconCfgColl = null;
            GuildShopCfgColl = null;
            HeadIconCfgColl = null;
            HeroCfgColl = null;
            HeroMergeCfgColl = null;
            HuntBookCfgColl = null;
            HuntGachaCfgColl = null;
            HuntProductsCfgColl = null;
            HuntStatueCfgColl = null;
            ItemCfgColl = null;
            MailCfgColl = null;
            MainChapterCfgColl = null;
            MainCooperateCfgColl = null;
            MainCooperateRewardCfgColl = null;
            MainWaveCfgColl = null;
            MainWaveRewardCfgColl = null;
            MonsterCfgColl = null;
            MountsCfgColl = null;
            MountsGradeCfgColl = null;
            MountsLevelCfgColl = null;
            NormalShopCfgColl = null;
            PackageCfgColl = null;
            PartnerCfgColl = null;
            PartnerBookCfgColl = null;
            PartnerCollectionCfgColl = null;
            PartnerStarRaiseCfgColl = null;
            PartnerSummonCfgColl = null;
            PartnerTalentCfgColl = null;
            PartnerTranscendCfgColl = null;
            PartnerUpgradeCfgColl = null;
            PlayerAdvanceCfgColl = null;
            PlayerLevelCfgColl = null;
            PuckBreedCfgColl = null;
            RandomChestCfgColl = null;
            RechargeCfgColl = null;
            ReputationShopCfgColl = null;
            RichTextTagCfgColl = null;
            RuinBossCfgColl = null;
            RuinBossMonsterCfgColl = null;
            SeasonCfgColl = null;
            SeasonBattleBaseCupCfgColl = null;
            SeasonChallengeAchievementCfgColl = null;
            SeasonChallengeRechargeCfgColl = null;
            SeasonChallengeTaskCfgColl = null;
            SeasonLikeRewardCfgColl = null;
            SeasonProgressRewardCfgColl = null;
            SeasonRankRewardCfgColl = null;
            ServerCodeCfgColl = null;
            ShellCfgColl = null;
            ShopCfgColl = null;
            SkillCfgColl = null;
            SkillAnimationCfgColl = null;
            SkillContractCfgColl = null;
            SkillEffectCfgColl = null;
            SkillGroupCfgColl = null;
            SkillGrowCfgColl = null;
            SkillParamCfgColl = null;
            SkillStatusCfgColl = null;
            SkillTrapCfgColl = null;
            SkillTriggerCfgColl = null;
            SkillWeaponCfgColl = null;
            SoulGearSkillCfgColl = null;
            SubmarineEquipAttributeCfgColl = null;
            SubmarineLevelCfgColl = null;
            SummonBoxRewardCfgColl = null;
            SummonGachaCfgColl = null;
            SummonRewardCfgColl = null;
            TalentCfgColl = null;
            TalentAttributesCfgColl = null;
            TalentTreeCfgColl = null;
            TaskCfgColl = null;
            TaskDailyCfgColl = null;
            TaskDailyProgressCfgColl = null;
            TaskMainCfgColl = null;
            TemplateCfgColl = null;
            TitleMainCfgColl = null;
            TitleMasterPathCfgColl = null;
            TitleMasterTaskCfgColl = null;
            TopArenaRewardBattleCfgColl = null;
            TopArenaRewardDailyCfgColl = null;
            TopArenaRewardSeasonCfgColl = null;
            TopArenaValueKCfgColl = null;
            TopArenaValueNCfgColl = null;
            TowerCfgColl = null;
            TowerFloorCfgColl = null;
            TutorialCfgColl = null;
            WeaponCfgColl = null;
            WeaponLevelCfgColl = null;
            WorkShopCfgColl = null;
            WorldBossCfgColl = null;
            WorldBossRankRewardCfgColl = null;
            ArenaScoreLanguageCfgColl = null;
            AttributesLanguageCfgColl = null;
            AttributesSpecialLanguageCfgColl = null;
            ChapterTextLanguageCfgColl = null;
            EquipLanguageCfgColl = null;
            EquipmentLanguageCfgColl = null;
            FunctionOpenLanguageCfgColl = null;
            GetWaysLanguageCfgColl = null;
            GlobalLanguageCfgColl = null;
            HelpLanguageCfgColl = null;
            HeroLanguageCfgColl = null;
            ItemLanguageCfgColl = null;
            MailLanguageCfgColl = null;
            MonsterLanguageCfgColl = null;
            PackageLanguageCfgColl = null;
            PlayerAdvanceLanguageCfgColl = null;
            SkillLanguageCfgColl = null;
            SkillStatusLanguageCfgColl = null;
            SkillWeaponLanguageCfgColl = null;
            TaskMainLanguageCfgColl = null;
            TitleMainLanguageCfgColl = null;
            TitleMasterTaskLanguageCfgColl = null;
            TutorialLanguageCfgColl = null;
            WeaponLanguageCfgColl = null;

            Configs.Clear();
        }

        public static string GetGlobalString(string id, params object[] par)
        {
            if (GlobalLanguageCfgColl == null)
                return id;
            var cfg = GlobalLanguageCfgColl.GetDataById(id);
            if (cfg == null)
                return id;
            string output = cfg.Name;
            if (par == null || par.Length == 0)
            {
                return output;
            }
            else
            {
                return string.Format(output, par);
            }
        }

        #region Wechat load config
        private static void LoadAllConfigTable(Action callback)
        {
#if !UNITY_EDITOR && UNITY_WEBGL
            LoadAllConfigTableAsyncWrap(callback);
#else
            callback?.Invoke();
#endif
        }

        private static void LoadAllConfigTableAsyncWrap(Action callback)
        {
            int cout = 1;
            int asyncCount = Configs.Count;
            foreach (var table in Configs)
            {
                cout++;
                table.LoadAsyncWithCallback(() =>
                {
                    asyncCount--;
                    if(asyncCount == 0)
                        callback?.Invoke();
                });
            }
        }

        #endregion
    }
}
