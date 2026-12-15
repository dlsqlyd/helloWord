using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class RoleAttributeDetailsUI : RoleAttributeDetailsUIBase
	{
        public override bool FullScreen => false;

        public UIPreRewardsObj RewardsObj;

        private RectTransform scrollView;
        private List<int> attrIdList;
        private List<RewardData> Rewards;
        private Dictionary<int, long> attrDic;
        private PlayerType playerType;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();

            scrollView = e_scroll.GetComponent<ScrollRect>().viewport;

            attrIdList = new List<int>();
            var cfg = ConfigCenter.AttributesCfgColl.DataItems;
            for (int i = 0; i < cfg.Count; i++)
            {
                var info = cfg[i];
                if (info.PanelDisplay >= 1)
                {
                    attrIdList.Add(info.Id);
                }
            }
        }

        public override void Refresh()
        {
            playerType = (PlayerType)uiParams[0];
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon21);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);

            if (playerType == PlayerType.Reward)
            {
               /* int towerLayer = (int)uiParams[1];
                attrDic = DataCenter.TowerData.GetMonsterAttr(towerLayer);
                var cfg = ConfigCenter.TowerCfgColl.GetDataById(towerLayer);
                if (Rewards == null) Rewards = new List<RewardData>();
                else Rewards.Clear();

                if (cfg != null && cfg.Reward != null)
                {
                    foreach (var item in cfg.Reward)
                    {
                        var data = new RewardData(item.Type, item.Id, item.Count);
                        Rewards.Add(data);
                    }
                }

                e_rewardPanelGo.SetActive(true);
                e_arrowGo.SetActive(false);
                if (Rewards != null)
                    RewardsObj.RefreshRewards(Rewards, false, true);
                scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, 650);
                var rt = e_scroll.transform.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 650);*/
            }
            else
            {
                e_rewardPanelGo.SetActive(false);
                e_arrowGo.SetActive(true);
                scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, 880);
                var rt = e_scroll.transform.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 880);
            }
            e_scroll.RefillCells(attrIdList.Count, 0);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var attrCell = baseCell as RoleAttributeDetailsUICell;
            attrCell.e_btn.AddClickListener(() =>
            {
                int id = attrIdList[attrCell.dataIndex];
                var cfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id);
                CommonPopUIController.Instance.OpenCommonDescribeTips(attrCell.gameObject.GetComponent<RectTransform>(), cfg.AttribName, cfg.AttribDescribe);
            });
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var attrCell = baseCell as RoleAttributeDetailsUICell;
            int id = attrIdList[idx];
            long num = 0;
            if (playerType == PlayerType.Self)
            {
                num = DataCenter.RoleData.GetAttrValueById(id);
            }
            else if (playerType == PlayerType.Others)
            {
                /* var ui = ManagerCenter.UiMgr.GetUI(CommonController.Instance.PlayerInfoUIPath);
                 if (!ui)
                 {
                     RELog.LogError("玩家信息界面未打开");
                     return;
                 }
                 var playerInfoUI = ui as PlayerInfoUI;
                 num = playerInfoUI.entity.GetAttrValueById(id);*/ // TODO:等角色信息界面功能完成再完善
            }
            else if (playerType == PlayerType.Reward)
            {
                if (attrDic != null && attrDic.ContainsKey(id))
                    num = attrDic[id];
            }
            attrCell.Refresh(id, num);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
