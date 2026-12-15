using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class TalentPointObj : TalentPointObjBase
	{
        public CommonHeadRObj CommonHeadRObj;
        private TalentDataHub dataHub => DataCenter.TalentData;
        private List<TalentPointEntity> points;
        private bool isOperated; // 是否操作过
        private Dictionary<int, int> pointsDic;
        private int usedPointNum;
        private bool isClickedSaved; // 是否点了保存
        private int curHeroId = 1;

        public override void Init()
        {
            base.Init();
            CommonHeadRObj.SetBaseUI(baseUI);
            CommonHeadRObj.Init();
            e_scroll.baseUI = baseUI;

            pointsDic = new Dictionary<int, int>();
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_scroll.GetComponent<ScrollRect>();
            var rectScroll = e_scroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            RefrehLanguage();
        }

        public override void RefreshContent()
        {
            isClickedSaved = false;
            RefreshPanel();
        }

        private void RefrehLanguage()
        {
            e_pointTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText18);
            e_saveBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText19);
            e_saveTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText21);
            e_resetBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent2);
        }

        private void RefreshPanel()
        {
            isOperated = false;
            RefreshRoleInfo();
            RefreshPointsScroll();
            RefreshTreeInfo();
            RefreshBtn();
        }

        private void RefreshRoleInfo()
        {
            CommonHeadRObj.Refresh(DataCenter.RoleData.CurRole.Logo, DataCenter.RoleData.CurRole.Id, false);
            e_roleNameTxt.text = string.Empty;
        }

        private void RefreshBtn()
        {
            GameUtils.SetGrey(e_saveBtn.transform, !isOperated);
            GameUtils.SetGreyText(e_saveBtnTxt, !isOperated);
        }

        private void RefreshTreeInfo()
        {
            int remainPointNum = dataHub.OwnPointNum - usedPointNum;
            e_treeLeveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText15, dataHub.TreeLevel);
            e_ownPointNumTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText16)} {remainPointNum}/{dataHub.TreeCfg.PointNumSum}";
            e_usedPointNumTxt.text = string.Empty;//$"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText17)} {usedPointNum}";
            e_treeTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText20, dataHub.TreeCfg.PointNum);
        }

        private void RefreshPointsScroll()
        {
            pointsDic.Clear();
            usedPointNum = 0;
            points = dataHub.GetTalentPoints(curHeroId);
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                bool isUnLock = dataHub.TreeLevel >= point.UnLockCondition;
                if (!isUnLock) continue;

                int pointValue = point.PointValue;
                usedPointNum += pointValue;
                pointsDic.Add(point.CfgId, point.PointValue);
            }
            e_scroll.RefillCells(points.Count);
        }

        private void OnOperateCallback(int talentAttrCfgId, int value)
        {
            isOperated = true;
            if (pointsDic.ContainsKey(talentAttrCfgId)) pointsDic[talentAttrCfgId] = value;
            else pointsDic.Add(talentAttrCfgId, value);

            usedPointNum = 0;
            foreach (var point in pointsDic) 
            {
                usedPointNum += point.Value;
            }

            RefreshTreeInfo();
            RefreshBtn();
            e_scroll.RefreshAll();
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as TalentPointObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
            cell.SetCallBack(OnOperateCallback);
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as TalentPointObjCell;
            var point = points[idx];
            pointsDic.TryGetValue(point.CfgId, out int pointValue);
            cell.Refresh(point, pointValue, usedPointNum, isClickedSaved);
        }

        protected override void OnSaveBtn()
        {
            if (!isOperated) return;
            isClickedSaved = true;
            TalentController.Instance.SendSetPointTalent(pointsDic);
        }

        protected override void OnResetBtn()
        {
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText23);
            tipsData.TipsType = CommonTipsType.TalentPointReset;
            tipsData.OkCallBack = () =>
            {
                Dictionary<int, int> dic = new Dictionary<int, int>();
                foreach (var item in pointsDic)
                {
                    dic.Add(item.Key, 0);
                }
                TalentController.Instance.SendSetPointTalent(dic);
            };
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }

        private void HandleRspSetPointTalent(IMessage message)
        {
            var data = message as RspSetPointTalent;
            if (data.Status != 0) return;
            RefreshPanel();
            isClickedSaved = false;
        }

    }
}
