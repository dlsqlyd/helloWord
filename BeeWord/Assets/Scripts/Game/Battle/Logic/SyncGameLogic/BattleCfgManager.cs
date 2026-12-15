
using Slot.Config;
#if SERVERMODE
using DH.Config;
#endif

namespace BGame.Battle
{
    public class BattleCfgManager
    {
        public static AttributesCfgCollection AttributeColl;
        public static SkillCfgCollection SkillColl;
        public static SkillEffectCfgCollection SkillEffectColl;
        public static ConstCfgCollection ConstColl;
        public static SkillStatusCfgCollection SkillStatusColl;
        public static SkillTriggerCfgCollection SkillTriggerColl;
        public static BulletCfgCollection BulletColl;
        public static HeroCfgCollection HeroColl;
        public static HeroMergeCfgCollection HeroMergeColl;
        public static MonsterCfgCollection MonsterColl;
        public static TemplateCfgCollection TemplateColl;
        public static SkillTrapCfgCollection SkillTrapColl;
        public static SkillGrowCfgCollection SkillGrowColl;
        public static MainChapterCfgCollection MainChapterColl;
        public static SkillAnimationCfgCollection SkillAnimationColl;
        public static SkillContractCfgCollection SkillContractColl;
        public static SkillWeaponCfgCollection SkillWeaponColl;
        public static WeaponCfgCollection WeaponColl;
        public static WorldBossCfgCollection WorldBossColl;
        public static GuildBossCfgCollection GuildBossColl;
        public static TowerFloorCfgCollection TowerFloorColl;

        public static void InitConfigs()
        {
#if SERVERMODE
            var loader = new ConfigLoader();
            DataTableManager.SetLoadAdapter(loader);
            DataTableManager.SetUseBson(false);

            AttributeColl = new AttributesCfgCollection();
            AttributeColl.Load();

            SkillColl = new SkillCfgCollection();
            SkillColl.Load();

            SkillEffectColl = new SkillEffectCfgCollection();
            SkillEffectColl.Load();

            ConstColl = new ConstCfgCollection();
            ConstColl.Load();

            SkillStatusColl = new SkillStatusCfgCollection();
            SkillStatusColl.Load();

            SkillTriggerColl = new SkillTriggerCfgCollection();
            SkillTriggerColl.Load();

            BulletColl = new BulletCfgCollection();
            BulletColl.Load();

            HeroColl = new HeroCfgCollection();
            HeroColl.Load();

            HeroMergeColl = new HeroMergeCfgCollection();
            HeroMergeColl.Load();

            MonsterColl = new MonsterCfgCollection();
            MonsterColl.Load();

            TemplateColl = new TemplateCfgCollection();
            TemplateColl.Load();

            SkillTrapColl = new SkillTrapCfgCollection();
            SkillTrapColl.Load();

            SkillGrowColl = new SkillGrowCfgCollection();
            SkillGrowColl.Load();

            MainChapterColl = new MainChapterCfgCollection();
            MainChapterColl.Load();
            SkillAnimationColl = new SkillAnimationCfgCollection();
            SkillAnimationColl.Load();

            SkillContractColl = new SkillContractCfgCollection();
            SkillContractColl.Load();

            SkillWeaponColl = new SkillWeaponCfgCollection();
            SkillWeaponColl.Load();

            WeaponColl = new WeaponCfgCollection();
            WeaponColl.Load();

            WorldBossColl = new WorldBossCfgCollection();
            WorldBossColl.Load();

            GuildBossColl = new GuildBossCfgCollection();
            GuildBossColl.Load();

            TowerFloorColl = new TowerFloorCfgCollection();
            TowerFloorColl.Load();
            
            
#else
            AttributeColl = ConfigCenter.AttributesCfgColl;
            SkillColl = ConfigCenter.SkillCfgColl;
            SkillEffectColl = ConfigCenter.SkillEffectCfgColl;
            ConstColl = ConfigCenter.ConstCfgColl;
            SkillStatusColl = ConfigCenter.SkillStatusCfgColl;
            SkillTriggerColl = ConfigCenter.SkillTriggerCfgColl;

            BulletColl = ConfigCenter.BulletCfgColl;
            HeroColl = ConfigCenter.HeroCfgColl;
            HeroMergeColl = ConfigCenter.HeroMergeCfgColl;
            MonsterColl = ConfigCenter.MonsterCfgColl;
            TemplateColl = ConfigCenter.TemplateCfgColl;
            SkillTrapColl = ConfigCenter.SkillTrapCfgColl;
            SkillGrowColl = ConfigCenter.SkillGrowCfgColl;
            MainChapterColl = ConfigCenter.MainChapterCfgColl;
            SkillAnimationColl = ConfigCenter.SkillAnimationCfgColl;
            SkillContractColl = ConfigCenter.SkillContractCfgColl;
            SkillWeaponColl = ConfigCenter.SkillWeaponCfgColl;
            WeaponColl = ConfigCenter.WeaponCfgColl;
            WorldBossColl = ConfigCenter.WorldBossCfgColl;
            GuildBossColl = ConfigCenter.GuildBossCfgColl;
            TowerFloorColl = ConfigCenter.TowerFloorCfgColl;
#endif
        } 
    }
}
