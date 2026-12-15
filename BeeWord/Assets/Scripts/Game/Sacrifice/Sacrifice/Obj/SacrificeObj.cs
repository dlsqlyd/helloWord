using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config; 
using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class SacrificeObj : SacrificeObjBase
	{
        private IReadOnlyList<HuntStatueCfg> cfgs;
        public HuntingAttrObj[] huntingAttrObjs;
        public override void Init()
        {
            base.Init();
            cfgs = ConfigCenter.HuntStatueCfgColl.DataItems;
            AdaptUI();
        }
        public override void Refresh()
        {
            string allLv = ConfigCenter.GetGlobalString("ConfMain13", DataCenter.HuntingData.GetStatueAllLv());
            e_allLvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText30") + allLv;
            int enableNum = DataCenter.HuntingData.GetStatueEnableNum();
            e_collNumTxt.text = ConfigCenter.GetGlobalString("ConfHuntText29") + $"({enableNum}/{cfgs.Count})";
            Dictionary<int, int> baseAttri = DataCenter.HuntingData.GetStatueBaseAttri();
            huntingAttrObjs[0].SetData(((int)AttributeType.Hp) * 10, 0);
            huntingAttrObjs[1].SetData(((int)AttributeType.AdDmg) * 10, 0);
            huntingAttrObjs[2].SetData(((int)AttributeType.AtkSpeed) * 10, 0);
            if (baseAttri.Count > 0)
            {
                foreach (int key in baseAttri.Keys)
                {
                    AttributeType type = (AttributeType)(key / 10);
                    int val = baseAttri[key];
                    switch (type)
                    {
                        case AttributeType.Hp:
                            huntingAttrObjs[0].SetData(key, val);
                            break;
                        case AttributeType.AdDmg:
                            huntingAttrObjs[1].SetData(key, val);
                            break;
                        case AttributeType.AtkSpeed:
                            huntingAttrObjs[2].SetData(key, val);
                            break;
                    }
                }
            }
            e_listScroll.RefillCells(cfgs.Count);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_allLvTxt.rectTransform);
        }

        private void AdaptUI()
        {
            var scrollRect = e_listScroll.GetComponent<ScrollRect>();
            var rectScroll = e_listScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        }

        void HandleHuntStatueLvUpReward(IMessage msg)
        {
            RspHuntStatueLvUpReward data = msg as RspHuntStatueLvUpReward;
            if (data?.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void HandleHuntStatueLvUp(IMessage message)
        {
            RspHuntStatueLvUp data = message as RspHuntStatueLvUp;
            if (data.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void HandleHuntStatueUnlock(IMessage message)
        {
            RspHuntStatueUnlock data = message as RspHuntStatueUnlock;
            if (data.Status != 0)
            {
                return;
            }
            Refresh();
        }

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            SacrificeStatueCell statueCell = baseCell as SacrificeStatueCell;
            statueCell.SetParentUI(this.baseUI);
            statueCell.Init();
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
        {
            SacrificeStatueCell statueCell = baseCell as SacrificeStatueCell;
            HuntStatueCfg cfg = cfgs[idx];
            StatueEntity statueEntity = DataCenter.HuntingData.GetStatueEntity(cfg.Id);
            statueCell.SetData(statueEntity);
        }
    }
}
