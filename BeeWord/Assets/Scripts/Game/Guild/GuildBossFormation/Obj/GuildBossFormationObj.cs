#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Spine.Unity;
using System;

namespace Slot.Game
{
	public class GuildBossFormationObj : GuildBossFormationObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int guildBossDmgPart)
        {
            RefreshBossSpine(DataCenter.GuildData.SelfGuild.BossMonsterId, guildBossDmgPart);
        }

        private void RefreshBossSpine(int monsterId, int guildBossDmgPart)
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
                GameUtils.ChangeSpineSkin(obj.GetComponentInChildren<SkeletonGraphic>(), guildBossDmgPart.ToString());
            });
        }
    }
}

#endif  // [disabled]
