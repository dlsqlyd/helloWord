#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class PlayerInfoSkillItemObj : PlayerInfoSkillItemObjBase
	{
        private SkillCfg skillCfg;
        private GlyphsCfg glyphsCfg;
        private int skillGroupId;
        private int index;
        private GlyphsEntity glyphsEntity;
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int skillGroupId,int index, int glyGroupId, object glyphsInfo)
        { 
            //glyphsEntity = null;
            //skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGroupId, 1);
            //baseUI.SetImageSprite(e_skillIconImg, GameConst.IconSkillPath, skillCfg.SkillIcon);
            //e_smashBgGo.SetActive(glyGroupId > 0); 
            //if (glyGroupId > 0)
            //{
            //    glyphsCfg = ConfigCenter.GlyphsCfgColl.GetData(c => c.GlyGroup ==  glyGroupId && c.Qlt == glyphsInfo.Qlt);
            //    baseUI.SetImageSprite(e_smashIconImg, GameConst.IconSkillGlyphPath, glyphsCfg.GlyphsIcon);
            //    glyphsEntity = new GlyphsEntity(glyphsCfg);
            //    glyphsEntity.SetCount(1);
            //    glyphsEntity.SetEquip(true);
            //    glyphsEntity.SetActive(true);
            //    glyphsEntity.SetExtraQlt(glyphsInfo.ExtraQlt);
            //    glyphsEntity.SetLv(glyphsInfo.Lv);
            //}
            //this.index = index;
            //this.skillGroupId = skillGroupId;
        }

        protected override void OnClickBtn()
        {
            RoleInfoController.Instance.OpenPlayerSkillDetailUI(this.skillGroupId,index,glyphsEntity);
        }

    }
}

#endif  // [disabled]
