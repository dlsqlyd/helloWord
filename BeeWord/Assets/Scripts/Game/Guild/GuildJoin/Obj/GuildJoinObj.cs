#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;
namespace Slot.Game
{
    public enum GuildJoinUISubType
    {
        Join, // 加入
        Create, // 创建
    }

    public class GuildJoinObj : GuildJoinObjBase
	{
        private Color color, selectColor;
        private GuildJoinUISubType curTabType;

        public override void Init()
        {
            base.Init();
            e_createObj.SetBaseUI(baseUI);
            e_createObj.Init();
            e_joinObj.SetBaseUI(baseUI);
            e_joinObj.Init();

            ColorUtility.TryParseHtmlString("#b5968b", out color);
            ColorUtility.TryParseHtmlString("#fff6d6", out selectColor);
        }

        public override void Refresh()
        {
            RefreshTexts();
            var sortObjHelper = GetComponent<UISortObjHelper>();
            sortObjHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            var subType = (GuildJoinUISubType)Param1;
            e_createObj.Refresh();
            e_joinObj.Refresh();
            OnChangeTab(subType);
        }

        private void RefreshTexts()
        {
            e_createBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild13);
            e_joinBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild14);
        }

        private void ChangeTab(GuildJoinUISubType tabType)
        {
            if (curTabType == tabType) return;
            OnChangeTab(tabType);
        }

        private void OnChangeTab(GuildJoinUISubType tabType)
        {
            curTabType = tabType;
            if (tabType == GuildJoinUISubType.Create)
            {
                e_createBtnLightGo.SetActive(true);
                e_joinBtnLightGo.SetActive(false);
                e_createObj.gameObject.SetActive(true);
                e_joinObj.gameObject.SetActive(false);
                e_joinBtnTxt.color = color;
                e_createBtnTxt.color = selectColor;
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild2);
                e_createObj.RefreshContent();
            }
            else
            {
                e_createBtnLightGo.SetActive(false);
                e_joinBtnLightGo.SetActive(true);
                e_createObj.gameObject.SetActive(false);
                e_joinObj.gameObject.SetActive(true);
                e_joinBtnTxt.color = selectColor;
                e_createBtnTxt.color = color;
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild15);
                GuildController.Instance.SendGuildRecommend();
            }
        }

        protected override void OnCreateBtn()
        {
            ChangeTab(GuildJoinUISubType.Create);
        }

        protected override void OnJoinBtn()
        {
            ChangeTab(GuildJoinUISubType.Join);
        }

        protected override void OnBackBtn()
        {
            //CloseUI();
        }


        public override void InitEventListener()
        {
            e_createObj.InitEventListener();
            e_joinObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleRspGuildRecommend);
        }

        public override void RemoveEventListener()
        {
            e_createObj.RemoveEventListener();
            e_joinObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleRspGuildRecommend);
        }

        private void HandleRspGuildRecommend(IMessage message)
        {
            var data = message as RspGuildRecommend;
            if (data.Status != 0) return;
            if (curTabType == GuildJoinUISubType.Join)
            {
                e_joinObj.RefreshContent();
            }
        }
    }
}

#endif  // [disabled]
