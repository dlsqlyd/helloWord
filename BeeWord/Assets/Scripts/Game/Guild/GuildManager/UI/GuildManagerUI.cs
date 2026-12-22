#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildManagerUI : GuildManagerUIBase
	{
        public GuildManagerApplyObj ApplyObj;
        public GuildManagerLogObj LogObj;
        public GuildManagerMemberObj MemberObj;
        public CommonBottomPagesObj BottomPageObj;
        private BottomPageTag bottomPageTag;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            ApplyObj.SetBaseUI(this);
            ApplyObj.Init();
            LogObj.SetBaseUI(this);
            LogObj.Init();
            MemberObj.SetBaseUI(this);
            MemberObj.Init();
            BottomPageObj.SetBackCallback(() => { CloseUI(); });
        }

        public override void Refresh()
        {
            RefreshLanguage();
            ApplyObj.Refresh();
            LogObj.Refresh();
            MemberObj.Refresh();
            var defautTag = (BottomPageTag)uiParams[0];
            BottomPageObj.SetAllTag(new BottomPageTag[] { BottomPageTag.GuildManagerApply, BottomPageTag.GuildManagerLog, BottomPageTag.GuildManagerMember }, BottomPageTag.GuildManagerDefault, OnTabClick, defautTag);
        }

        protected void RefreshLanguage()
        {
            ApplyObj.LanguageChange();
            LogObj.LanguageChange();
            MemberObj.LanguageChange();
        }

        private void OnTabClick(BottomPageTag pageTab)
        {
            bottomPageTag = pageTab;
            ApplyObj.gameObject.SetActive(pageTab == BottomPageTag.GuildManagerApply);
            LogObj.gameObject.SetActive(false);
            MemberObj.gameObject.SetActive(pageTab == BottomPageTag.GuildManagerMember);

            if (pageTab == BottomPageTag.GuildManagerApply)
            {
                ApplyObj.RefreshContent();
            }
            else if (pageTab == BottomPageTag.GuildManagerLog)
            {
                // 通过服务器消息驱动打开日志界面
                GuildController.Instance.SendGuildLogs();
            }
            else if (pageTab == BottomPageTag.GuildManagerMember)
            {
                MemberObj.RefreshContent();
            }
        }

        public override void InitEventListener()
        {
            ApplyObj.InitEventListener();
            LogObj.InitEventListener();
            MemberObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
        }

        public override void RemoveEventListener()
        {
            ApplyObj.RemoveEventListener();
            LogObj.RemoveEventListener();
            MemberObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
        }

        private void HandleGuildLogs(IMessage message)
        {
            var data = message as RspGuildLogs;
            if (data.Status != 0) return;
            LogObj.gameObject.SetActive(true);
            LogObj.RefreshContent();
        }
    }
}

#endif  // [disabled]
