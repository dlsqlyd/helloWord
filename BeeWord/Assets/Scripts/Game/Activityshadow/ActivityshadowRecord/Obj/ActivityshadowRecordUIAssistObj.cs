using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;

namespace Slot.Game
{
    public class ActivityshadowRecordUIAssistObj : ActivityshadowRecordUIAssistObjBase
    {
        private bool needReq; //是否需要通信拉去数据
        private List<MarkEntity> markEntities;

        public override void Init()
        {
            base.Init();
            needReq = true;
        }

        protected override void OnHelpBtn()
        {
        }


        protected override void OnAssistScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIAssistCell;
            cell.Init();
        }

        protected override void OnAssistScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIAssistCell;
            cell.Refresh(markEntities[idx]);
        }

        public override void RefreshContent()
        {
            if (markEntities == null || markEntities.Count == 0)
            {
                e_noAssistGo.gameObject.SetActive(true);
                e_assistScroll.gameObject.SetActive(false);
            }
            else
            {
                e_noAssistGo.gameObject.SetActive(false);
                e_assistScroll.gameObject.SetActive(true);
                markEntities.Sort((a, b) =>
                {
                    if (a.IsSelf)
                        return -1;
                    if (b.IsSelf)
                        return 1;
                    return (int)(a.Time - b.Time);
                });
                e_assistScroll.RefillCells(markEntities.Count);
            }

            if (needReq)
            {
                ActivityShadowController.Instance.SendAllFlagsShadow(DataCenter.ActivityShadowData.ActId);
            }

            // e_noAssistTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
            // e_assistNumTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips54), DataCenter.ActivityShadowData.AssistNum);
        }

        public override void OnClose()
        {
            needReq = true;
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAllFlagsShadow, HandleAllFlagsShadow);
            GameEvent.ActivityContainer.AddListener(ActivityGameEventType.ShadowFlagDefeated, HandleShadowFlagDefeated);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAllFlagsShadow, HandleAllFlagsShadow);
            GameEvent.ActivityContainer.RemoveListener(ActivityGameEventType.ShadowFlagDefeated, HandleShadowFlagDefeated);
        }

        private void HandleTick()
        {
            var total = e_assistScroll.GetTotalCount();
            for (int i = 0; i < total; i++)
            {
                ((ActivityshadowRecordUIAssistCell)e_assistScroll.GetCellByIndex(i)).RefreshTime();
            }
        }

        private void HandleAllFlagsShadow(IMessage message)
        {
            var data = message as RspAllFlagsShadow;
            if (data.Status == 0)
            {
                needReq = false;
                markEntities ??= new List<MarkEntity>();
                markEntities.Clear();
                bool self = false;
                data.GuildMemberJoinHide?.TryGetValue(DataCenter.RoleData.CurRole.Id, out self); //self表示自己在公会是否已经满足一天了，false为满足一天
                foreach (var item in data.List)
                {
                    if (item.RoleId == DataCenter.RoleData.CurRole.Id ||
                        (!self && data.GuildMemberJoinHide.TryGetValue(item.RoleId, out var value) && !value))
                    {
                        var entity = new MarkEntity(item);
                        entity.SetCd(data.HelpCd);
                        entity.SetRoleInfo(data.AllDigest);
                        markEntities.Add(entity);
                    }
                }

                RefreshContent();
            }
        }

        private void HandleShadowFlagDefeated()
        {
            ActivityShadowController.Instance.SendAllFlagsShadow(DataCenter.ActivityShadowData.ActId);
        }
    }
}