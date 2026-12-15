using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUITowerCell : DungeonSelectUITowerCellBase
	{ 
		private int[] towerTypeL = new int[] {};

        public override void Init()
        {
			var bgBtn = e_iconImg.GetComponent<UIClickEvent>();
			bgBtn.AddClickListener(OnBgBtn);
        }

        private void OnBgBtn()
		{
			if(!GameUtils.CheckModuleIsOpen(towerTypeL[dataIndex],true))
				return;
			DungeonController.Instance.OpenTowerUI(dataIndex);
		}

		private void Awake()
		{
			InitEventListener();
		}

		private void OnDestroy()
		{
			RemoveEventListener();
		}

		public override void Refresh()
		{
			base.Refresh();
			var type = towerTypeL[dataIndex];
			List<TowerCfg> cfgL = ConfigCenter.TowerCfgColl.GetDataByType(type);
			bool isOpen = GameUtils.CheckModuleIsOpen(type);
			e_lockGo.SetActive(!isOpen);
			
			var data = DataCenter.DungeonData.GetTowerInfo(type);
			var showLayer = Math.Min(data.MaxLayers + 1, cfgL.Count);
			var monsterIds = cfgL[showLayer - 1].Monster[0];
			GameUtils.ClearAllChild(e_monsterGo.transform);
			//if (isOpen)
			{
				string imgPath = string.Format(GameConst.ImageTowerPath,cfgL[0].Pagebg);
				baseUI.LoadAssetAsync<Sprite>(imgPath,(sprite =>
				{
					e_iconImg.sprite = sprite;
				}));
				SetMonsterSpine(monsterIds[0]);
			}
			// else
			// {
			// 	GameUtils.ClearAllChild(e_monsterGo.transform);
			// }
			// var layerTxt = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower3), showLayer);
			/*e_tipsTxt.text = isOpen ? layerTxt : FunctionOpenController.Instance.GetLockTips(type);*/
			e_titleTxt.text = ConfigCenter.FunctionOpenLanguageCfgColl.GetDataById(type).Name;
			e_redGo.SetActive(isOpen && !data.IsDaySweep);

			var towerType = towerTypeL[dataIndex];
			var layer = Math.Min(data.MaxLayers + 1,cfgL.Count);		
			// string layerNum = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower3),layer);
			// e_floorNumTxt.text = layerNum;
        }
		
        
		void SetMonsterSpine(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			try
			{
				// Debug.LogError("monsterId = " + monsterId + " / Path = " + string.Format(GameConst.MonsterUISpinesPath,cfg.Model));
				baseUI.LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath,cfg.Model),(obj)=>
				{    
					// Debug.LogError("load ok monsterId = " + monsterId + " / Path = " + string.Format(GameConst.MonsterUISpinesPath,cfg.Model));
					GameUtils.ClearAllChild(e_monsterGo.transform);
					obj = Instantiate(obj,e_monsterGo.transform,false);
					obj.name = cfg.Model;
				});
			}
			catch(Exception e)
			{ 
				RELog.LogError(e.Message);
			}
		}
		
		public void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);

		}

		public void RemoveEventListener()
		{		
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);

		}

		void HandleTowerSweep(IMessage message)
		{
			RspSweepTrialTower rsp = message as RspSweepTrialTower;
			if (rsp?.Status != 0)
			{
				return;
			}
			Refresh();
		}
	}
}
