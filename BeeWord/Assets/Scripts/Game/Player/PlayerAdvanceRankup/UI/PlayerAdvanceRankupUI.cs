#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Spine.Unity;
using TMPro;
using System;

namespace Slot.Game
{
    public class PlayerAdvanceRankupUI : PlayerAdvanceRankupUIBase
    {
        public UISpineRoleObject CharacterSpine;
        public List<CommonAttrItemObj> attrObjs;
        private PlayerAdvanceDataHub dataHub => DataCenter.PlayerAdvanceData;
        private bool isRankUp; // 升阶：true  进阶：false
        private Action closeCallback;

        public override void Init()
        {
            base.Init();
            foreach (var commonAttrItemObj in attrObjs)
            {
                commonAttrItemObj.SetBaseUI(this);
            }
        }

        public override void InitEventListener()
        {
            DataEvent.GMContainer.AddListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);
        }

        public override void RemoveEventListener()
        {
            DataEvent.GMContainer.RemoveListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);
        }

        public override void Refresh()
        {
            isRankUp = (bool)uiParams[0];
            closeCallback = (Action)uiParams[1];
            e_middleGo.SetActive(!isRankUp);
            // CharacterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(DataCenter.EquipData.GetWearedEquipCfgIds()));
            GameUtils.SetLanImage(this, e_rankUpImg, isRankUp ? "rank_up_1" : "rank_up_2");
            var cfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(dataHub.AdvancedId);
            var previewCfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(dataHub.AdvancedId - 1);
            e_stageTxt.text = ConfigCenter.PlayerAdvanceLanguageCfgColl.GetDataById(dataHub.AdvancedId).ArenaLv;
            e_hangupTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips16, previewCfg.Output,
                cfg.Output - previewCfg.Output);
            foreach (var commonAttrItemObj in attrObjs)
            {
                commonAttrItemObj.gameObject.SetActive(false);
            }
            for (int i = 0; i < cfg.Attribute.Count; i++)
            {
                attrObjs[i].gameObject.SetActive(true);
                attrObjs[i].Refresh(cfg.Attribute[i].Id, cfg.Attribute[i].Count);
            }
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips18);
            e_boostTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips17);
        }

        public override void OnClose()
        {
            closeCallback?.Invoke();
            base.OnClose();
        }

        private void UseLocalSkin(GmSkinEntity data)
        {
            if (data.animation != "")
                CharacterSpine.SetAnimation(0, data.animation, true);
            if (data.skins.Length >= 6)
                CharacterSpine.ChangeSkin(data.skins);

        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
#endif  // [disabled]
