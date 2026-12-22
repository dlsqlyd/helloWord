#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildJoinUIJoinObj : GuildJoinUIJoinObjBase
	{
        public enum SearchType
        {
            All, Single
        }

        private IList<GuildEntity> guilds;
        private string searchInputValue;
        private SearchType searchType;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        private void AdaptUI()
        {
            var scrollRect = e_scroll.GetComponent<ScrollRect>();
            var rectScroll = e_scroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        private void RefreshTexts()
        {
            e_nameInput.placeholder.GetComponent<TextMeshProUGUI>().text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild16);
        }

        public override void RefreshContent()
        {
            searchInputValue = null;
            searchType = SearchType.All;
            RefreshPanel();
        }

        private void RefreshPanel()
        {
            bool inputStrIsNull = string.IsNullOrEmpty(searchInputValue);
            e_cancelBtn.gameObject.SetActive(!inputStrIsNull);
            e_searchBtn.gameObject.SetActive(inputStrIsNull);
            if (searchType == SearchType.All) e_nameInput.SetTextWithoutNotify(string.Empty);

            guilds = searchType == SearchType.All ? DataCenter.GuildData.RecommendGuilds : DataCenter.GuildData.SearchGuilds;
            e_scroll.RefillCells(guilds.Count);
        }

        protected override void OnNameInput(string value)
        {
            searchInputValue = value;
        }

        protected override void OnSearchBtn()
        {
            if (string.IsNullOrEmpty(searchInputValue))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild16));
                return;
            }
            searchType = SearchType.Single;
            GuildController.Instance.SendGuildSearch(searchInputValue);
        }

        protected override void OnCancelBtn()
        {
            searchType = SearchType.All;
            searchInputValue = null;
            e_nameInput.text = string.Empty;
            RefreshPanel();
        }

        protected override void OnRefreshBtn()
        {
            searchType = SearchType.All;
            searchInputValue = null;
            e_nameInput.text = string.Empty;
            GuildController.Instance.SendGuildRecommend();
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildJoinUICell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildJoinUICell;
            var guild = guilds[idx];
            cell.Refresh(guild);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleRspGuildRecommend);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildApply, HandleRspGuildApply);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSearch, HandleRspGuildSearch);
            GameEvent.GuildContainer.AddListener(GuildEventType.Refused, HandleRefused);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleRspGuildRecommend);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildApply, HandleRspGuildApply);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSearch, HandleRspGuildSearch);
            GameEvent.GuildContainer.RemoveListener(GuildEventType.Refused, HandleRefused);
        }

        private void HandleRspGuildRecommend(IMessage message)
        {
            var data = message as RspGuildRecommend;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        private void HandleRspGuildApply(IMessage message)
        {
            var data = message as RspGuildApply;
            if (data.Status != 0) return;
            e_scroll.RefreshAll();
        }

        private void HandleRspGuildSearch(IMessage message)
        {
            var data = message as RspGuildSearch;
            if (data.Status != 0) return;
            if (DataCenter.GuildData.SearchGuilds.Count == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild17));
            }
            RefreshPanel();
        }

        private void HandleRefused()
        {
            if (searchType == SearchType.All)
            {
                // 需要重新刷新一下推荐列表
                GuildController.Instance.SendGuildRecommend();
            }
            else
            {
                if (string.IsNullOrEmpty(searchInputValue))
                {
                    return;
                }

                GuildController.Instance.SendGuildSearch(searchInputValue);
            }
        }
    }
}

#endif  // [disabled]
