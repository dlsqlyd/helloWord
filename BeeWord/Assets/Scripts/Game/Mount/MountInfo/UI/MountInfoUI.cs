using Slot.Data;
using Slot.Config; 
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class MountInfoUI : MountInfoUIBase
	{
		public MountSpineObj MountSpineObj;
        public override void Refresh()
        {
            MountEntity mount = DataCenter.MountData.MountEntity;
            bool isPrew = (bool)this.uiParams[0];
            if(isPrew)
                mount = (MountEntity)this.uiParams[1];
            MountSpineObj.SetData(mount);
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfMountsTitle");
            if (isPrew)
                SetPrew(mount);
            else
                SetNormal(mount);
            e_prewGo.SetActive(isPrew);
            e_normalGo.SetActive(!isPrew);
        }

        private void SetPrew(MountEntity mount)
        {
            e_bgImg.gameObject.SetActive(false);
            SetBigSprite(e_bgImg, "newbgs/ui/common/common_bg_popup_follow.png", (sp) => 
            {
                e_bgImg.sprite = sp;
                e_bgImg.gameObject.SetActive(true);
                e_bgImg.SetNativeSize();
            });
            Dictionary<int, int> attrData = mount.GetAddAttr();
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(mount.Lv);
            for (int i = 0; i < levelCfg.StrengthAttri.Count; i++)
            {
                var attr = levelCfg.StrengthAttri[i];
                if (attrData.TryGetValue(attr.Id, out int val))
                {
                    AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attr.Id);
                    int fVal = val;
                    switch (i)
                    {
                        case 0:
                            e_prewHpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_prewHpValTxt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                        case 1:
                            e_prewAtkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_prewAtkValTxt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                        case 2:
                            e_prewDefTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_prewDefValTxt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                    }
                }
            }
            //竞技场
            {
                e_prewPvpValTxt.text = $"{0}%"; 
                var attrs = mount.GetStarAttr();
                int attrId = attrs[0].Id;
                AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                e_prewPvpTxt.text = languageCfg.AttribName;
                if (attrData.TryGetValue(attrId, out int val))
                {
                    int fVal = val;
                    e_prewPvpValTxt.text = (attributesCfg.AttribType == 1 ? fVal.ToString() : $"{fVal / 10f}%");
                }
            }
        }

        private void SetNormal(MountEntity mount)
        {
            e_bgImg.gameObject.SetActive(false);
            SetBigSprite(e_bgImg, "newbgs/ui/common/common_bg_popup.png", (sp) => 
            {
                e_bgImg.sprite = sp;
                e_bgImg.gameObject.SetActive(true);
                e_bgImg.SetNativeSize();
            });
            e_bgImg.SetNativeSize();
            e_attrTxt.text = ConfigCenter.GetGlobalString("ConfMountsText2");
            e_okTxt.text = ConfigCenter.GetGlobalString("ConfMountsText3");
            SetAttr(mount);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
        }

        private void HandleWearMount(IMessage message)
        {
            RspWearMount rspWear = message as RspWearMount;
            if (rspWear.Status != 0)
                return;
            MountEntity mount = DataCenter.MountData.MountEntity;
            MountSpineObj.SetData(mount);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        private void SetAttr(MountEntity mount)
        {
            Dictionary<int, int> attrData = mount.GetAddAttr();
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(mount.Lv);
            for (int i = 0; i < levelCfg.StrengthAttri.Count; i++)
            {
                var attr = levelCfg.StrengthAttri[i];
                if (attrData.TryGetValue(attr.Id, out int val))
                {
                    AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attr.Id);
                    int fVal = val;
                    switch (i)
                    {
                        case 0:
                            e_hpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_hpValTxt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%";
                            break;
                        case 1:
                            e_atkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_atkValTxt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%";
                            break;
                        case 2:
                            e_defTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                            e_defValTxt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%";
                            break;
                    }
                }
            }
            //竞技场
            {
                e_pvpValTxt.text = $"{0}%";
                var attrs = mount.GetStarAttr();
                int attrId = attrs[0].Id;
                AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                e_pvpTxt.text = languageCfg.AttribName;
                if (attrData.TryGetValue(attrId, out int val))
                {
                    int fVal = val;
                    e_pvpValTxt.text = (attributesCfg.AttribType == 1 ? fVal.ToString() : $"{fVal / 10f}%");
                }
            }
        }

        protected override void OnOkBtn()
        {
            MountEntity mount = DataCenter.MountData.MountEntity;
            MountController.Instance.OpenMountRearingUI(mount);
            CloseUI();
        }
    }
}
