using System;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FirstActHeroPkgObj : FirstActHeroPkgObjBase
	{
		public GameObject[] heroGos;
		public CommonRchargeScoreObj scoreObj;
		private PackageCfg packageCfg;
		public void Refresh(PackageCfg cfg)
		{
			packageCfg = cfg;
			ShowSpine(cfg.Show);
			e_rewardScroll.RefillCells(cfg.Reward.Count);
			e_titleTxt.text = ConfigCenter.PackageLanguageCfgColl.GetDataById(cfg.Id).PayName;
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(cfg.RechargeId);
			e_buyTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
			// e_priceTipsTxt.text = packageCfg.Value + ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips8);
			scoreObj.SetData(rechargeCfg.Id);
			// e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips17);
			e_buyBtn.SetActive(!DataCenter.FirstTopUpData.newGiftData.Draw.ContainsKey(packageCfg.Id));
		}
		
		protected override void OnBuyBtn()
		{
			base.OnBuyBtn();
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
			PayController.Instance.Pay(rechargeCfg.Id);
		}


		protected override void OnRewardScrollInit(BaseCell baseCell)
		{
			base.OnRewardScrollInit(baseCell);
			var rewardCell = baseCell as RewardCell;
			rewardCell.InitShowTipsClickListener();
			rewardCell.SetParentUI(baseUI);
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnRewardScrollRefresh(idx, baseCell);
			var rewardCell = baseCell as RewardCell;
			rewardCell.Refresh(packageCfg.Reward[idx]);
		}

		void ShowSpine(List<int> idL)
		{
			if (idL.Count > 1)
			{
				UIState state = GetComponent<UIState>();
				state.SetState(idL.Count.ToString());
			}
			for (int i = 0; i < idL.Count; i++)
			{
				var parent = heroGos[i].transform;
				GameUtils.ClearAllChild(parent);
				HeroCfg heroCfg = ConfigCenter.HeroCfgColl.GetDataById(idL[i]);
				try
				{
					baseUI.LoadAssetAsync<GameObject>($"prefabs/model/ui_hero/{heroCfg.Model}.prefab",(obj)=>
					{    
						obj = Instantiate(obj,parent,false);
						obj.name = heroCfg.Model;
					});
				}
				catch(Exception e)
				{ 
					RELog.LogError(e.Message);
				} 
			}
			
		}
	}
}
