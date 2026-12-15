using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class WorldBossFormationObj : WorldBossFormationObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            int skillId = DataCenter.WorldBossData.AffixId;
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataById(skillId);
            var languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillId);
            e_wordTxt.text = languageCfg?.SkillDescription ?? string.Empty;
            e_wordTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips3);

            //baseUI.SetImageSprite(e_wordIconImg, GameConst.IconSkillPath, skillCfg.SkillIcon);

            var cfg = DataCenter.WorldBossData.GetCurWorldBossCfg();
            RefreshBossSpine(cfg.MonsterId);
        }

        private void RefreshBossSpine(int monsterId)
        {
            GameUtils.RemoveAllChildren(e_bossSpineRtf);
            var monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            baseUI.LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, monsterCfg.Model), (obj) =>
            {
                if (obj == null) return;

                obj = Instantiate(obj, e_bossSpineRtf, false);
                obj.transform.localScale = Vector3.one;
                obj.transform.localPosition = Vector3.zero;
                obj.name = monsterCfg.Model;
            });
        }

    }
}
