#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using System;
using SP.Base;

namespace Slot.Game
{
    public class MainTopObj : MainTopObjBase
    {
        public CommonResObj Res1;
        public CommonResObj Res2;
        public CommonHeadRObj HeadObj;

        private long lastPower;

        public override void Init()
        {
            base.Init();
            Res1.SetBaseUI(baseUI);
            Res1.Init();
            Res2.SetBaseUI(baseUI);
            Res2.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
            HeadObj.AddClickListener(OnClickHead);
        }

        public override void Refresh()
        {
            base.Refresh();
            RefreshLeftBtns();
            RefreshRightBtns();
            RefreshLan();
            RefreshContent();
        }

        public override void RefreshContent()
        {
            //有新邮件才打开
            e_mailBtn.gameObject.SetActive(DataCenter.MailData.GetRedPoint());
            Res1.Refresh();
            Res2.Refresh();
            RefreshPower();
            RefreshPlayerInfo();
        }

        public void ShowFunctionNode(bool show)
        {
            e_topRightFunctionBtnsRtf.gameObject.SetActive(show);
        }

        private void RefreshLan()
        {
            e_mailBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips12);
            e_titleBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle1);
        }


        // 左侧功能按钮区域
        private void RefreshLeftBtns()
        {
        }

        // 右侧功能按钮区域
        private void RefreshRightBtns()
        {
        }

        private void RefreshPlayerInfo()
        {
            RefreshHead();
            RefreshLevel();
            RefreshName();
            RefreshTitle();
            RefreshPower();
        }

        private void RefreshLevel()
        {
            e_levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
        }

        private void RefreshName()
        {
            e_nameTxt.text = DataCenter.RoleData.CurRole.Name;
        }

        private void RefreshTitle()
        {
            e_titleTxt.text = GameUtils.GetTitleName(DataCenter.TitleData.CurTitle);
        }

        private void RefreshPower()
        {
            long power = DataCenter.RoleData.Power;
            lastPower = power;
            e_powerTxt.text = GameUtils.Num2Str(power);
        }

        private void RefreshHead()
        {
            HeadObj.Refresh("head_1", true);
        }

        private void OnClickHead()
        {
            // 点击头像
            SettingController.Instance.OpenSettingUI();
        }

        protected override void OnTitleBtn()
        {
            TitleController.Instance.OpenTitleMainUI();
        }

        protected override void OnMailBtn()
        {
            MailController.Instance.OpenMailUI();
        }

        public override void InitEventListener()
        {
            Res1.InitEventListener();
            Res2.InitEventListener();
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.RedPointContainer.AddListener<RedPointData>(RPListenerId.SettingMailBtn, HandleMailRedPoint);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleChangeAvatar);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
        }

        public override void RemoveEventListener()
        {
            Res1.RemoveEventListener();
            Res2.RemoveEventListener();
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.RedPointContainer.RemoveListener<RedPointData>(RPListenerId.SettingMailBtn, HandleMailRedPoint);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleChangeAvatar);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
        }

        private void HandlePlayerUp(int level)
        {
            RefreshLevel();
        }

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;
            long nowPower = DataCenter.RoleData.Power;
            long showPower = nowPower - lastPower;
            RefreshPower();
            if (showPower > 0)
            {
                ManagerCenter.UiMgr.ShowPower(showPower, baseUI);
            }
        }

        private void HandleRspChangeName(IMessage message)
        {
            var data = message as RspChangeName;
            if (data.Status != 0) return;
            RefreshName();
        }

        private void HandleMailRedPoint(RedPointData data)
        {
            e_mailBtn.gameObject.SetActive(DataCenter.MailData.GetRedPoint());
        }

        private void HandleChangeAvatar(IMessage message)
        {
            var data = message as RspChangeAvatar;
            if (data.Status == 0)
            {
                RefreshHead();
            }
        }

        private void HandleWearTitle(IMessage message)
        {
            var data = message as RspWearTitle;
            if (data.Status == 0)
            {
                RefreshTitle();
            }
        }

    }
}



#endif  // [disabled]
