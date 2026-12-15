using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
    public class FashionUI : FashionUIBase
    {
        public UISpineRoleObject UISpineRoleObject;

        private FashionDataHub dataHub => DataCenter.FashionData;

        private EquipParts curPart;
        private int curSelectIdx; // 当前选择的索引

        private List<EquipResourceCfg> bagList;
        private Dictionary<int, List<EquipResourceCfg>> equipCfgsDic;

        public override void Init()
        {
            base.Init();
            bagList = new List<EquipResourceCfg>();
            equipCfgsDic = new Dictionary<int, List<EquipResourceCfg>>();
            e_1Utog.onValueChanged.AddListener(OnValueChange1);
            e_2Utog.onValueChanged.AddListener(OnValueChange2);
            e_3Utog.onValueChanged.AddListener(OnValueChange3);
            e_4Utog.onValueChanged.AddListener(OnValueChange4);
            e_5Utog.onValueChanged.AddListener(OnValueChange5);
            e_6Utog.onValueChanged.AddListener(OnValueChange6);
            e_7Utog.onValueChanged.AddListener(OnValueChange7);
            e_8Utog.onValueChanged.AddListener(OnValueChange8);

            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_bagScroll.GetComponent<ScrollRect>();
            var rectScroll = e_bagScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            RefreshTexts();
            RefreshAuto();
            RefreshMainCharacter();
            e_1Utog.isOn = true;
            OnValueChange1(true);
        }


        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFashionEquipText1);
            // e_autoSetTipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFashionEquipText3);
            // e_wearBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFashionEquipText5);
            // e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFashionEquipText4);
            // e_wearedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFashionEquipText6);
            //LayoutRebuilder.ForceRebuildLayoutImmediate(e_autoSetTipLayoutRtf);
            e_autoSetTipLayoutRtf.gameObject.SetActive(false); // 不要自动选择栏
        }

        private void SetPartCfgs()
        {
            bagList.Clear();
            bagList.Add(null);

            int part = (int)curPart;
            if (equipCfgsDic.ContainsKey(part))
            {
                var list = equipCfgsDic[part];
                bagList.AddRange(list);
            }
            else
            {
                List<EquipResourceCfg> list = new List<EquipResourceCfg>();
                ConfigCenter.EquipResourceCfgColl.GetDataItems(c => c.EquipPart == part && c.FashionType == (int)EquipFashionType.Normal, list);
                equipCfgsDic.Add(part, list);
                bagList.AddRange(list);
            }
        }

        private void RefreshAuto()
        {
            //bool isAutoReplace = FashionController.Instance.IsAutoReplaceWhenGetNewEquip();
            //e_autoTipGo.SetActive(!isAutoReplace);
        }

        private void RefreshMainCharacter()
        {
            UISpineRoleObject.SetAnimation(0, "idle", true);
            // int mountId = DataCenter.MountData.GetMountId();
            // UISpineRoleObject.ChangeSkin(EquipController.Instance.GetSkinsByEquip(), mountId);
            UISpineRoleObject.SetShadowActive(true);
        }

        private void OnChangeTog(EquipParts part, bool isOn)
        {
            if (!isOn) return;
            curPart = part;
            SetPartCfgs();
            var wearFashionId = dataHub.GetWearFashionId((int)curPart);
            curSelectIdx = bagList.FindIndex(c => c?.Id == wearFashionId);
            if(curSelectIdx < 0) curSelectIdx = 0;
            e_bagScroll.RefillCells(bagList.Count);
            RefreshBottomInfo();
            RefreshMainCharacter();
        }

        private void OnValueChange1(bool isTog)
        {
            OnChangeTog(EquipParts.Weapon, isTog);
        }

        private void OnValueChange2(bool isTog)
        {
            OnChangeTog(EquipParts.Helmet, isTog);
        }

        private void OnValueChange3(bool isTog)
        {
            OnChangeTog(EquipParts.Clothing, isTog);
        }

        private void OnValueChange4(bool isTog)
        {
            // OnChangeTog(EquipParts.Pauldrons, isTog);
        }

        private void OnValueChange5(bool isTog)
        {
            OnChangeTog(EquipParts.Gloves, isTog);
        }

        private void OnValueChange6(bool isTog)
        {
            // OnChangeTog(EquipParts.Belt, isTog);
        }

        private void OnValueChange7(bool isTog)
        {
            OnChangeTog(EquipParts.Pants, isTog);
        }

        private void OnValueChange8(bool isTog)
        {
            OnChangeTog(EquipParts.Shoes, isTog);
        }

        protected override void OnBagScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as FashionUICell;
            cell.Init();
            cell.e_btn.AddClickListener(() =>
            {
                OnClickFashionCell(cell.dataIndex);
                cell.OnClickCallback();
            });
        }

        protected override void OnBagScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as FashionUICell;
            var cfg = bagList[idx];
            bool isSelect = curSelectIdx == idx;
            cell.Refresh(cfg, isSelect);
        }

        private void OnClickFashionCell(int idx)
        {
            if (idx > 0 && curSelectIdx == idx) return;
            curSelectIdx = idx;
            if (idx == 0) // 点击到第一个节点, 显示默认皮肤
            {
                ShowPreViewRole(null);
            }
            else
            {
                var cfg = bagList[idx];
                ShowPreViewRole(cfg);
            }

            RefreshBottomInfo();
            e_bagScroll.RefreshAll();
        }

        private void RefreshBottomInfo()
        {
            if (curSelectIdx == 0)
            {
                int wearFashionId = dataHub.GetWearFashionId((int)curPart);
                e_tipsTxt.gameObject.SetActive(false);
                e_wearedTxt.gameObject.SetActive(wearFashionId == -1);
                e_wearBtn.gameObject.SetActive(wearFashionId != -1);
                return;
            }

            var cfg = bagList[curSelectIdx];
            int fashionId = cfg.Id;
            bool isUnLock = dataHub.IsFashionUnLock(fashionId);
            bool isWear = dataHub.IsFashionWear((int)curPart, fashionId);
            e_wearedTxt.gameObject.SetActive(isWear);
            e_tipsTxt.gameObject.SetActive(!isUnLock);
            e_wearBtn.gameObject.SetActive(isUnLock && !isWear);
        }

        public void ShowPreViewRole(EquipResourceCfg data)
        {
            // string[] skinNames = EquipController.Instance.GetSkinsByEquip(data);
            // int mountId = DataCenter.MountData.GetMountId();
            // UISpineRoleObject.ChangeSkin(skinNames, mountId);
        }


        protected override void OnWearBtn()
        {
            int part = (int)curPart;
            int fashionId = DataCenter.FashionData.GetWearFashionId((int)curPart);
            if (curSelectIdx == 0)
            {
                // 清除所有穿戴
                FashionController.Instance.SendWearDress((int)WearFashionActionType.PutOn, part, -1);
                return;
            }

            EquipResourceCfg cfg = bagList[curSelectIdx];
            int cfgId = cfg.Id;
            if (cfgId == fashionId)
            {
                RELog.Log(" have wear this fashion id = " + cfg.Id);
                return;
            }

            bool isUnLock = DataCenter.FashionData.IsFashionUnLock(cfg.Id);
            if (!isUnLock)
            {
                RELog.LogError(" do not unlock this fashion id = " + cfg.Id);
                return;
            }
            FashionController.Instance.SendWearDress((int)WearFashionActionType.PutOn, part, cfg.Id);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnAutoSetBtn()
        {
            //bool isAuto = FashionController.Instance.IsAutoReplaceWhenGetNewEquip();
            //DataUtils.SetLocalPrivateIntData(FashionController.AutoWearFashion, isAuto ? 1 : 0);
            //RefreshAuto();
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDress, HandleRspWearDress);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
            DataEvent.GMContainer.AddListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDress, HandleRspWearDress);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
            DataEvent.GMContainer.RemoveListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);
        }


        private void UseLocalSkin(GmSkinEntity data)
        {
            if (data.animation != "")
                UISpineRoleObject.SetAnimation(0, data.animation, true);
            if (data.skins.Length >= 7)
                UISpineRoleObject.ChangeSkin(data.skins, data.mountId);
            UISpineRoleObject.SetShadowActive(true);
        }
		


        private void HandleRspWearDress(IMessage msg)
        {
            var data = msg as RspWearDress;
            if (data.Status != 0) return;

            e_bagScroll.RefreshAll();
            RefreshMainCharacter();
            RefreshBottomInfo();
        }

        private void HandleRspDressFirstReward(IMessage msg)
        {
            var data = msg as RspDressFirstReward;
            if (data.Status != 0) return;
            e_bagScroll.RefreshAll();
        }
    }
}
