using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GemAmuletMainObj : GemAmuletMainObjBase
	{
        public class ScrollData
        {
            public GemType GemType;
            public List<GemAmuletEntity> Datas;
            public ScrollData()
            {
                Datas = new List<GemAmuletEntity>();
            }
        }

        private GemDataHub dataHub => DataCenter.GemData;
        private List<ScrollData> scrollDatas = null;
        private Dictionary<int, long> attrDic;

        private List<int> attrIds = new List<int>() { 12, 22, 32 };

        public override void Init()
        {
            base.Init();
            scrollDatas = new List<ScrollData>();
            attrDic = new Dictionary<int, long>();
            AdaptUI();
        }

        public override void Refresh()
        {
            RefreshTexts();
            CreateScrollDatas();
        }

        public override void RefreshContent()
        {
            RefreshPanel();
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
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText2);
            // e_attrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText11);
        }

        private void CreateScrollDatas()
        {
            scrollDatas.Clear();
            var dic = dataHub.GetGemAmuletDic();
            foreach (var item in dic)
            {
                var entity = item.Value;
                var gemType = entity.GemType;
                var data = scrollDatas.Find(g => g.GemType == gemType);
                if (data == null)
                {
                    var tmpData = new ScrollData();
                    tmpData.GemType = gemType;
                    tmpData.Datas.Add(entity);
                    scrollDatas.Add(tmpData);
                }
                else
                {
                    data.Datas.Add(entity);
                }
            }
            scrollDatas.Sort((a, b) => a.GemType.CompareTo(b.GemType));
        }

        private void RefreshPanel()
        {
            RefreshAttr();
            RefreshScroll();
        }

        private void RefreshAttr()
        {
            attrDic.Clear();
            var dic = dataHub.GetGemAmuletDic();
            foreach (var item in dic ) 
            {
                var entity = item.Value;
                bool isUnLock = entity.IsUnLock;
                int attrId = entity.Cfg.Attribute;
                long attrValue = isUnLock ? entity.GetAttrvalue() : 0;
                if (attrDic.ContainsKey(attrId))
                {
                    attrDic[attrId] += attrValue;
                }
                else
                {
                    attrDic.Add(attrId, attrValue);
                }
            }

            for (int i = 0; i < attrIds.Count; i++)
            {
                int attrId = attrIds[i];
                attrDic.TryGetValue(attrId, out long attrValue);
                var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                var attrLanCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                string strAttrValue = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, false);
                if (i == 0)
                {
                    e_hpNameTxt.text = attrLanCfg.AttribName;
                    e_hpValueTxt.text = strAttrValue;
                }
                else if (i == 1)
                {
                    e_atkNameTxt.text = attrLanCfg.AttribName;
                    e_atkValueTxt.text = strAttrValue;
                }
                else if (i == 2)
                {
                    e_defNameTxt.text = attrLanCfg.AttribName;
                    e_defValueTxt.text = strAttrValue;
                }
            }
        }

        private void RefreshScroll()
        {
            e_scroll.RefillCells(scrollDatas.Count);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GemAmuletMainObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GemAmuletMainObjCell;
            var data = scrollDatas[idx];
            cell.Refresh(data.GemType, data.Datas);
        }

        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        }

        private void HandleRspGemAmuletUnlock(IMessage message)
        {
            var data = message as RspGemAmuletUnlock;
            if (data.Status != 0) return;
            RefreshPanel();

            int amuletId = data.AmuletInfo.Id;
            var entity = dataHub.GetAmuletEntity(amuletId);
            GemController.Instance.OpenGemAmuletDetailUI(entity); // 解锁之后打开详情界面
        }

        private void HandleRspGemAmuletLvUp(IMessage message)
        {
            var data = message as RspGemAmuletLvUp;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        private void HandleRspGemAmuletStageUp(IMessage message)
        {
            var data = message as RspGemAmuletStageUp;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        private void HandleRspGemAmuletWear(IMessage message)
        {
            var data = message as RspGemAmuletWear;
            if (data.Status != 0) return;
            RefreshPanel();
        }
    }
}
