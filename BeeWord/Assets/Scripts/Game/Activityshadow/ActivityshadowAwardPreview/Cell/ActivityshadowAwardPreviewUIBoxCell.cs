using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Spine.Unity;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowAwardPreviewUIBoxCell : ActivityshadowAwardPreviewUIBoxCellBase
	{
		public UIPreRewardsObj rewardScroll;
		public Transform parentRoot;

		public override void Init()
		{
			base.Init();
		}
		public void Refresh(ActivityShadowMapCfg cfg)
		{
			rewardScroll.Init();
			int eventId = cfg.EventPreview[dataIndex];
			var awardCfgL = cfg.RewardPreview[dataIndex];
			var eventCfg = ConfigCenter.ActivityShadowEventCfgColl.GetDataById(eventId);
			bool isMonster = eventCfg.Type == 1;
			bool isShop = eventCfg.Type == 4;
			parentRoot.gameObject.SetActive(!isMonster);
			e_monsterTotalGo.SetActive(isMonster);
			if (isMonster)
			{
				shadowBg.SetActive(false);
				var monsterId = ConfigCenter.ActivityShadowEventMonsterCfgColl.GetDataById(eventId + cfg.Id * 1000).Monster;
				string spineName = ConfigCenter.MonsterCfgColl.GetDataById(monsterId).Model;
				string path = string.Format(GameConst.MonsterUISpinesPath, spineName);
				ShowSpine(path);
			}
			else
			{
				shadowBg.SetActive(eventCfg.Type != 2);
				var icon = ConfigCenter.ActivityShadowEventCfgColl.GetDataById(eventId).Icon;
				string path = string.Format("prefabs/ui_spine/{0}.prefab", icon);
				GameUtils.ClearAllChild(parentRoot);
				ManagerCenter.ResMgr.InstantiateAsync(path, parentRoot, false, (uiObject) =>
				{
					uiObject.transform.localPosition = Vector3.zero;
				});
			}
			var awardDataL = new List<RewardData>();
			foreach (var awardCfgData in awardCfgL)
			{
				awardDataL.Add(new RewardData((RewardType)awardCfgData.Type, awardCfgData.Id, (int)awardCfgData.Count));
			}
			rewardScroll.RefreshRewards(awardDataL,false,false);
		}

		private void ShowSpine(string path)
		{
			GameUtils.ClearAllChild(e_monsterGo.transform);
			baseUI.InstantiateGameObjectAsync(path, (monsterGo) =>
			{   
				if (GameUtils.IsNull(monsterGo))
					return;
				GameUtils.ClearAllChild(e_monsterGo.transform);
				monsterGo.transform.SetParent(e_monsterGo.GetComponent<RectTransform>());
				monsterGo.transform.localPosition = Vector3.zero;
				monsterGo.transform.localScale = new Vector3(1f, 1f, 1f);
				var aniComponent = monsterGo.GetComponentInChildren<SkeletonGraphic>();
				if(!GameUtils.IsNull(aniComponent))
				    GameUtils.SetAnimation(aniComponent, "idle", true);
			});
		}
	}
}
